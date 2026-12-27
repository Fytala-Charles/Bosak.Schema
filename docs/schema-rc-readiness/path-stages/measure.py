"""Time ordered ValidateStored calls in an isolated pinned Runtime build."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import hashlib
import io
import json
from pathlib import Path
import re
import runpy
import shutil
import statistics
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
TOOLS = runpy.run_path(str(BASE / "path-memory/measure.py"))
PIN = "6a44484fca7c04e5835dcb6bb30a3abd691fc587"
SITES = ["shape", "pre-install", "post-install", "count", "transport", "final"]
ORDER = [("scalar", 1), ("node", 1), ("node", -1), ("scalar", -1)]
PROBE = """
internal static class StageClock
{
    internal static readonly long[] Ticks = new long[16 * 29 * 6];
    private static int next, active;

    internal static int Completed() => active == 0 ? next : -1;

    internal static void Enter(int site)
    {
        if (active != 0 || site != next % 6 + 1)
            throw new System.InvalidOperationException("Unexpected validation order");
        active = site;
    }

    internal static void Finish(long start)
    {
        long elapsed = System.Diagnostics.Stopwatch.GetTimestamp() - start;
        if (active == 0) throw new System.InvalidOperationException("Missing validation site");
        Ticks[next++] = elapsed;
        active = 0;
    }
}
"""


def check(ok, message):
    if not ok:
        raise ValueError(message)


def edit(path, changes, extra=""):
    text = path.read_text(encoding="utf-8")
    for before, after in changes:
        check(text.count(before) == 1, f"Source drift in {path.name}: {before}")
        text = text.replace(before, after)
    last = list(re.finditer(r"// +\| Charles Korthout +\| 0\.(\d+) +\|.*", text))[-1]
    version = f"0.{int(last[1]) + 1}"
    note = "Measure ordered stored-value validations in a temporary build."
    row = f"//                      | Charles Korthout | {version:<5} | 27-12-2026     | {note:88} |"
    path.write_text(text[:last.end()] + "\n" + row + text[last.end():] + extra, encoding="utf-8")


def runtime(core, work, payload):
    prefix = "src/Bosak.XPath.Runtime/"
    archive = subprocess.check_output(["git", "-C", str(core.resolve()), "archive", "--format=zip", PIN, prefix])
    with zipfile.ZipFile(io.BytesIO(archive)) as files:
        files.extractall(work)
    src = work / prefix
    edit(src / "Vm/QueryNodeFacts.cs", [
        ("reader.ValidateStored(group.Governing,group.Cells);",
         "StageClock.Enter(1);reader.ValidateStored(group.Governing,group.Cells);"),
        ("if(installed.Count!=", "StageClock.Enter(4);if(installed.Count!="),
        ("if(sequence is null)result=installed.GetTransport",
         "StageClock.Enter(5);if(sequence is null)result=installed.GetTransport"),
        ("installed.Check();CheckStored();return result;",
         "StageClock.Enter(6);installed.Check();CheckStored();return result;")
    ], PROBE)
    edit(src / "Vm/QueryTypedScalarCache.cs", [
        ("        CheckProvider();\n", "        StageClock.Enter(2);CheckProvider();\n"),
        ("\n        result.Check();return result;", "\n        StageClock.Enter(3);result.Check();return result;")
    ])
    edit(src / "Vm/QueryTypedContainer.cs", [
        ("CheckContainer();OwnType(governing);",
         "long started = System.Diagnostics.Stopwatch.GetTimestamp();CheckContainer();OwnType(governing);"),
        ("ValidatePayload(cell.Value);CheckContainer();\n        }\n        CheckContainer();",
         "ValidatePayload(cell.Value);CheckContainer();\n        }\n        CheckContainer();StageClock.Finish(started);")
    ])
    project = src / "Bosak.XPath.Runtime.csproj"
    text = project.read_text()
    for part in ("Core", "Compiler", "Providers"):
        name = "Bosak.XPath." + part
        original = f'<ProjectReference Include="..\\{name}\\{name}.csproj" />'
        check(text.count(original) == 1, name)
        text = text.replace(original, f'<Reference Include="{name}" HintPath="$(Payload)/{name}.dll" />')
    text = text.replace("<ItemGroup>", '<ItemGroup><Reference Include="Bosak.XPath.Parser" HintPath="$(Payload)/Bosak.XPath.Parser.dll" />', 1)
    project.write_text(text, encoding="utf-8")
    subprocess.run(["dotnet", "build", str(project), "-c", "Release", "--output", str(work / "runtime"),
                    "-p:ImportDirectoryBuildProps=false", "-p:ImportDirectoryBuildTargets=false",
                    "-p:Version=1.86.0", "-p:Payload=" + str(payload), "-p:NuGetAudit=false",
                    "--source", str(payload), "-v:q"], check=True, timeout=180)
    return work / "runtime/Bosak.XPath.Runtime.dll"


def run(args, work):
    client = work / "Probe.cs.txt"
    shutil.copyfile(BASE / "path-reads/Client.cs.txt", client)
    edit(client, [
        ("    object Measure(int start)", """    var completed = System.Reflection.Assembly.Load("Bosak.XPath.Runtime")
        .GetType("Bosak.XPath.Runtime.Vm.StageClock")!
        .GetMethod("Completed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
        .CreateDelegate<Func<int>>();
    object Measure(int start)"""),
        ("long begin = Stopwatch.GetTimestamp();\n            var value",
         "int before = completed();\n            long begin = Stopwatch.GetTimestamp();\n            var value"),
        ("Check(value.IntegerValue == i + 1);", "Check(completed() == before + 6 && value.IntegerValue == i + 1);"),
        ("lane, steps, direction, xml, samples,", """lane, steps, direction, xml, samples,
        ticks = (long[])System.Reflection.Assembly.Load("Bosak.XPath.Runtime")
            .GetType("Bosak.XPath.Runtime.Vm.StageClock")!
            .GetField("Ticks", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!
            .GetValue(null)!,""")])
    hashes, plan, host = TOOLS["build"](work, args, client)
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    expected = TOOLS["verify"](host, "candidate")
    dll = runtime(args.core, work, host)
    expected[dll.name] = hashlib.sha256(dll.read_bytes()).hexdigest()
    shutil.copyfile(dll, host / dll.name)
    rows = []
    for lane, direction in ORDER:
        for name, digest in expected.items():
            check(hashlib.sha256((host / name).read_bytes()).hexdigest() == digest, "Host drift")
        row = json.loads(subprocess.check_output(
            ["dotnet", str(host / "Memory.dll"), str(plan), lane, str(direction), "4"],
            cwd=host, timeout=300))
        rows.append(row)
        print(lane, direction, flush=True)
    return dict(core=PIN, sites=SITES, hashes=expected, runs=rows)


def summarize(report):
    baseline = json.loads((BASE / "path-reads/results.json").read_bytes())
    original = baseline["hashes"].copy()
    instrumented = report["hashes"].copy()
    dll = "Bosak.XPath.Runtime.dll"
    digest = instrumented.pop(dll)
    check(re.fullmatch("[0-9a-f]{64}", digest) and digest != original.pop(dll)
          and instrumented == original, "Unexpected assembly change")
    check(report["core"] == PIN and report["sites"] == SITES, "Protocol drift")
    groups = {}
    for row, (lane, direction) in zip(report["runs"], ORDER, strict=True):
        reference = next(r for r in baseline["runs"] if r["lane"] == lane and r["steps"] == 4
                         and r["direction"] == direction)
        for key in ("lane", "steps", "direction", "xml", "runtime", "serverGc"):
            check(row[key] == reference[key], "Workload drift: " + key)
        freq = row["frequency"]
        ticks = row["ticks"]
        check(type(freq) is int and freq > 0, "Invalid clock")
        check(len(ticks) == 16 * 29 * 6 and all(type(t) is int and t > 0 for t in ticks),
              "Incomplete validation inventory")
        for index, (sample, control) in enumerate(zip(row["samples"], reference["samples"], strict=True)):
            check(sample["values"] == control["values"] and sample["cancelled"] is True, "Read drift")
            for offset, kind in enumerate(("first", "again")):
                group = groups.setdefault((lane, kind), [])
                check(len(sample[kind]) == 14, "Missing read")
                for j, elapsed in enumerate(sample[kind]):
                    start = ((index + 2) * 29 + 2 * j + offset) * 6
                    stages = ticks[start:start + 6]
                    check(type(elapsed) is int and elapsed >= sum(stages), "Stage time exceeds read")
                    group.append([t * 1000 / freq for t in stages + [elapsed - sum(stages), elapsed]])
    for key, group in groups.items():
        check(len(group) == 392, "Unexpected group size")
        columns = list(zip(*group))
        fraction = 100 * sum(map(sum, columns[:6])) / sum(columns[-1])
        print(*key, *(round(statistics.median(c), 3) for c in columns), round(fraction, 2))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("core", "control", "candidate", "save"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    if any(vars(args).values()):
        if not all(vars(args).values()) or args.save.exists():
            parser.error("Provide Core, both package folders and a new filename")
        with tempfile.TemporaryDirectory() as tmp:
            report = run(args, Path(tmp))
        summarize(report)
        with args.save.open("x", encoding="utf-8", newline="\n") as out:
            json.dump(report, out, separators=(",", ":"))
            out.write("\n")
    else:
        for name in ("initial.json", "results.json"):
            print(name)
            summarize(json.loads((HERE / name).read_bytes()))
