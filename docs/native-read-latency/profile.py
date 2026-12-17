"""Sample successful native reads in a temporary instrumented Runtime."""
import argparse
import io
import json
import os
from pathlib import Path
import re
import runpy
import shutil
from statistics import median
import subprocess
import tempfile
import zipfile

REV = "6a44484fca7c04e5835dcb6bb30a3abd691fc587"

HERE = Path(__file__).resolve().parent
P = runpy.run_path(str(HERE.parent / "ownership-scans/replay.py"))
check, digest = P["check"], P["digest"]
BASE = "322348aba2eccf76d3c3a2c588e9e9ba8e30396f"
LABELS = (("provider-before", "lease", "provider-after"),
          ("session", "session-member", "snapshot-member"),
          ("source-before", "association", "source-after"))
COUNTS = ("operation", "lease", "snapshot", "provider-active", "environment", "source", "live", "membership")
PROBE = """
internal static class LeaseTrace
{
    internal static readonly long[] Data = new long[13];
    internal static readonly int Mode = int.Parse(System.Environment.GetEnvironmentVariable("TRACE_MODE")!);
    internal static readonly int Offset = int.Parse(System.Environment.GetEnvironmentVariable("TRACE_OFFSET")!);
    internal static bool Sample(int mode) => ++Data[mode] % 127 == Offset && mode == Mode;
    internal static long Start(bool sample)
    {
        if (!sample) return 0;
        Data[6]++;
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        Mark(ref start, 7);
        return start;
    }
    internal static void Mark(ref long start, int index)
    {
        long end = System.Diagnostics.Stopwatch.GetTimestamp();
        Data[index] += end - start;
        start = end;
    }
}
"""


def edit(folder, name, changes, extra=""):
    path = folder / "Vm" / (name + ".cs")
    s = path.read_text(encoding="utf-8")
    for old, new in changes:
        if s.count(old) != 1:
            raise ValueError(f"{name}: ambiguous {old}")
        s = s.replace(old, new)
    hist = list(re.finditer(r"// +\| Charles Korthout +\| 0\.(\d+) +\|.*", s))[-1]
    version = "0." + str(int(hist[1]) + 1)
    row = f"//                      | Charles Korthout | {version:<5} | 17-12-2026     | " + "Sample lease checks in a temporary diagnostic build.".ljust(88) + " |"
    s = s[:hist.end()] + "\n" + row + s[hist.end():]
    path.write_text(s + extra, encoding="utf-8")



def segment(mode, calls):
    lines = [f"bool sample = LeaseTrace.Sample({mode});", "long start = LeaseTrace.Start(sample);"]
    for i, call in enumerate(calls):
        lines.extend([call, f"if (sample) LeaseTrace.Mark(ref start, {8+i});"])
    return "\n        ".join(lines)


def runtime(core, work, payload):
    prefix = "src/Bosak.XPath.Runtime/"
    archive = subprocess.check_output(["git", "-C", str(core.resolve()), "archive", "--format=zip", REV, prefix])
    with zipfile.ZipFile(io.BytesIO(archive)) as files:
        files.extractall(work)
    src = work / prefix
    edit(src, "QueryNodeFacts", [
        ("private void CheckLive()\n    {", "private void CheckLive()\n    { LeaseTrace.Data[11]++;")
    ])
    edit(src, "QuerySourceSession", [
        ("internal void RequireMember(Snapshot snapshot)\n        {",
         "internal void RequireMember(Snapshot snapshot)\n        { LeaseTrace.Data[12]++;"),
        ("_providerCalls.CheckActive(); _leases.Check(); _providerCalls.CheckActive();",
         segment(0, ["_providerCalls.CheckActive();", "_leases.Check();", "_providerCalls.CheckActive();"])),
        ("CheckSource(cancellation); Schema?.Check(); CheckSource(cancellation);",
         segment(2, ["CheckSource(cancellation);", "Schema?.Check();", "CheckSource(cancellation);"])),
        ("lock (_gate) ObjectDisposedException.ThrowIf(_closing, this);",
         "LeaseTrace.Data[4]++; lock (_gate) ObjectDisposedException.ThrowIf(_closing, this);"),
        ("internal void CheckSource(CancellationToken cancellation)\n        {",
         "internal void CheckSource(CancellationToken cancellation)\n        { LeaseTrace.Data[5]++;")
    ], PROBE)
    edit(src, "QueryProviderOperationScope", [
        ("internal void CheckActive()\n    {", "internal void CheckActive()\n    { LeaseTrace.Data[3]++;")
    ])
    edit(src, "SchemaOperationLeaseSet", [
        ("_checkSession();\n        foreach (var member in _members) member.Check();",
         """bool sample = LeaseTrace.Sample(1);
        long start = LeaseTrace.Start(sample);
        _checkSession();
        if (sample) LeaseTrace.Mark(ref start, 8);
        int index = 9;
        foreach (var member in _members)
        {
            member.Check();
            if (sample) LeaseTrace.Mark(ref start, index++);
        }
        if (sample && index != 11) throw new InvalidOperationException("Expected two members.");""")
    ])
    project = src / "Bosak.XPath.Runtime.csproj"
    text = project.read_text()
    for part in ("Core", "Compiler", "Providers"):
        name = "Bosak.XPath." + part
        original = f'<ProjectReference Include="..\\{name}\\{name}.csproj" />'
        if text.count(original) != 1:
            raise ValueError(name)
        text = text.replace(original, f'<Reference Include="{name}" HintPath="$(Payload)/{name}.dll" />')
    text = text.replace("<ItemGroup>", '<ItemGroup><Reference Include="Bosak.XPath.Parser" HintPath="$(Payload)/Bosak.XPath.Parser.dll" />', 1)
    project.write_text(text, encoding="utf-8")
    subprocess.run(["dotnet", "build", str(project), "-c", "Release", "--output", str(work / "runtime"),
                    "-p:ImportDirectoryBuildProps=false", "-p:ImportDirectoryBuildTargets=false",
                    "-p:Version=1.86.0", "-p:Payload=" + str(payload), "-p:NuGetAudit=false",
                    "--source", str(payload), "-v:q"], check=True, timeout=180)
    return work / "runtime/Bosak.XPath.Runtime.dll"



def run(core, cache, work):
    # Pin both exports to the merge. Only the original tree supplies the measured binary.
    P["build"].__globals__["REV"] = BASE
    builds, _ = P["build"](work, cache)
    check((work / "original" / P["FILE"]).read_bytes() == (work / "modified" / P["FILE"]).read_bytes(),
          "Source drift")
    folder = work / "source"
    consumer = work / "consumer"
    program = consumer / "Program.cs"
    text = program.read_text()
    hist = next(line for line in text.splitlines() if "Creation " in line)
    text = text.replace(hist, hist + "\n" + hist.replace("0.1 ", "0.2 ").replace("Creation", "Sampling"))
    text = text.replace("int Collections, int Value);", "int Collections, int Value, long[] Trace);")
    text = text.replace("    private static int Main", """    private static long[] data = [];
    private static int Main""")
    text = text.replace("string schemaHash =", """var runtime = System.Reflection.Assembly.Load("Bosak.XPath.Runtime");
            Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(runtime.Location))) == args[4], "Runtime");
            var trace = runtime.GetType("Bosak.XPath.Runtime.Vm.LeaseTrace")!;
            data = (long[])trace.GetField("Data", System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Static)!.GetValue(null)!;
            string schemaHash =""")
    text = text.replace("int gc =", "Array.Clear(data); int gc =").replace(
        "(int)result.IntegerValue);", "(int)result.IntegerValue, (long[])data.Clone());")
    program.write_text(text)
    subprocess.run(["dotnet", "build", "Shared.csproj", "-c", "Release", "--no-restore", "-v:q"],
                   cwd=consumer, check=True, timeout=180)
    shutil.copyfile(consumer / "bin/Release/net10.0/Shared.dll", folder / "Shared.dll")
    binary = runtime(core, work, folder)
    shutil.copyfile(binary, folder / binary.name)
    rows = []
    for offset in (7, 71):
        for mode in range(3):
            for lane in P["LANES"]:
                print(offset, mode, lane, flush=True)
                output = subprocess.check_output(["dotnet", str(folder / "Shared.dll"), str(P["BASE"]), lane,
                    "normal" if offset == 7 else "reverse", builds["source"], digest(binary)], cwd=folder,
                    env=dict(os.environ, DOTNET_TieredCompilation="0", TRACE_MODE=str(mode),
                             TRACE_OFFSET=str(offset)), timeout=180)
                rows.append(dict(mode=mode, offset=offset, **json.loads(output)))
    return dict(schema=BASE, core=REV, script=digest(Path(__file__), True), files=P["inputs"](),
                binaries={p.name: digest(p) for p in folder.glob("*.dll")}, runs=rows)


def verify(result):
    check(result["files"] == P["inputs"]() and result["script"] == digest(Path(__file__), True)
          and result["schema"] == BASE and result["core"] == REV, "Drift")
    pins = P["PIN"]["signedReplay"]["binaries"]
    for name, value in pins.items():
        if name.startswith("Bosak.") and name not in ("Bosak.XPath.Runtime.dll", "Bosak.Schema.dll"):
            check(result["binaries"][name] == value, name)
    rows = result["runs"]
    check([(r["offset"], r["mode"], r["lane"]) for r in rows] ==
          [(o, m, l) for o in (7, 71) for m in range(3) for l in P["LANES"]], "Run matrix")
    for phase in ("initial", "repeat"):
        counts = set()
        groups = {}
        for r in rows:
            mode = r["mode"]
            check(r["schemaHash"] == result["binaries"]["Bosak.Schema.dll"] and
                  r["results"]["preflight"] == P["EXPECTED"], "Preflight")
            cases = r["results"]["rows"]
            check(sorted(c["Id"] for c in cases) == ["item", "root"], "Cases")
            for c in cases:
                check(len(c["samples"]) == 7, "Missing sample")
                for pair in c["samples"]:
                    sample = pair[phase]
                    t = sample["Trace"]
                    check(sample["Value"] == int(P["EXPECTED"][c["Id"]]), "Value")
                    check(t[6] == (t[mode] - r["offset"]) // 127 + 1 and min(t[6:11]) > 0, "Samples")
                    counts.add(tuple(t[:6] + t[11:]))
                    groups.setdefault((mode, r["offset"]), []).append(
                        [v * 1e9 / r["frequency"] / t[6] for v in t[7:11]])
        check(len(counts) == 1, "Call schedule changed")
        values = counts.pop()
        op, lease, snapshot, active, env, source, live, membership = values
        check(lease == op + 1 and source == snapshot * 2 and membership >= live and
              op >= 3 * live and snapshot >= 4 * live, "Unexpected chain")
        print(phase, dict(zip(COUNTS, values)))
        print("Live chain shares (%)", round(300 * live / op, 2), round(400 * live / snapshot, 2))
        print("Lock entries at three sites", active + env + source * 2)
        for (mode, offset), samples in groups.items():
            print(offset, dict(zip(("empty", *LABELS[mode]), [round(median(v), 1) for v in zip(*samples)])))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    parser.add_argument("--core", type=Path)
    parser.add_argument("--cache", type=Path)
    args = parser.parse_args()
    if args.save:
        if not args.core or not args.cache or args.save.exists():
            parser.error("Provide --core, --cache and a new output file")
        with tempfile.TemporaryDirectory() as tmp:
            result = run(args.core.resolve(), args.cache.resolve(), Path(tmp))
    else:
        result = json.loads((HERE / "results.json").read_bytes())
    verify(result)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(result, f, separators=(",", ":"))
            f.write("\n")
