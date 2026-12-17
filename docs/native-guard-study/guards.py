"""Trace stored guard expansion and probe each ownership boundary in scratch builds."""
import argparse
import io
import json
from pathlib import Path
import re
import runpy
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
PROFILE = HERE.parent / "native-read-latency/profile.py"
L = runpy.run_path(str(PROFILE))
P, BASE, REV = L["P"], L["BASE"], L["REV"]
check, digest = L["check"], L["digest"]
SITES = ("shape", "pre-install", "post-install", "count", "transport", "final")

# Single-threaded consumer. The first seven slots hold totals, ordinal and trigger.
# Each site then has its own live, stored, container and reader counters.
PROBE = """
internal static class GuardTrace
{
    internal static readonly int[] Data = new int[31];
    internal static int Site, Target;
    internal static System.Action? Interrupt;
    internal static bool Withdrawn;
    internal static void Reset(int target, System.Action? interrupt)
    {
        System.Array.Clear(Data);
        Site = 0;
        Target = target;
        Interrupt = interrupt;
        Withdrawn = false;
    }
    internal static void Enter(int site)
    {
        if (site == 1 && Site == -6) Reset(0, null);
        if (site != 1 - Site || (Site < 0 && Data[5] != 9))
            throw new System.InvalidOperationException("Unexpected guard order");
        Site = site;
        Data[5] = 0;
    }
    internal static void Count(int kind)
    {
        Data[kind]++;
        if (Site > 0 && Data[4] == Site) Data[7 + (Site - 1) * 4 + kind]++;
    }
    internal static bool Answer(bool answer)
    {
        if (!answer) throw new System.InvalidOperationException("Underlying ownership failed");
        if (Site <= 0) return answer;
        int ordinal = ++Data[5];
        if ((Site - 1) * 9 + ordinal == Target)
        {
            Data[6]++;
            if (Interrupt is null) Withdrawn = true;
            else Interrupt();
        }
        return !Withdrawn;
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
    row = f"//                      | Charles Korthout | {version:<5} | 17-12-2026     | " + "Trace guarded callbacks in a temporary diagnostic build.".ljust(88) + " |"
    s = s[:hist.end()] + "\n" + row + s[hist.end():]
    path.write_text(s + extra, encoding="utf-8")




def runtime(core, work, payload):
    prefix = "src/Bosak.XPath.Runtime/"
    archive = subprocess.check_output(["git", "-C", str(core.resolve()), "archive", "--format=zip", REV, prefix])
    with zipfile.ZipFile(io.BytesIO(archive)) as files:
        files.extractall(work)
    src = work / prefix
    edit(src, "QueryNodeFacts", [
        ("private void CheckLive()\n    {", "private void CheckLive()\n    { GuardTrace.Count(0);"),
        ("private void CheckStored()\n    {", "private void CheckStored()\n    { GuardTrace.Count(1);"),
        ("reader.ValidateStored(group.Governing,group.Cells);", "GuardTrace.Enter(1);reader.ValidateStored(group.Governing,group.Cells);"),
        ("if(installed.Count!=", "GuardTrace.Enter(4);if(installed.Count!="),
        ("if(sequence is null)result=installed.GetTransport", "GuardTrace.Enter(5);if(sequence is null)result=installed.GetTransport"),
        ("installed.Check();CheckStored();return result;", "GuardTrace.Enter(6);installed.Check();CheckStored();return result;")
    ], PROBE)
    edit(src, "QueryTypedScalarCache", [
        ("        CheckProvider();\n", "        GuardTrace.Enter(2);CheckProvider();\n"),
        ("\n        result.Check();return result;", "\n        GuardTrace.Enter(3);result.Check();return result;")
    ])
    edit(src, "QueryTypedContainer", [
        ("private void Check()\n    {", "private void Check()\n    { GuardTrace.Count(3);"),
        ("{Check();if(!_issuer.OwnsContainer(_value,_originalInput,_snapshot.Input,_origin))",
         "{GuardTrace.Count(2);Check();if(!GuardTrace.Answer(_issuer.OwnsContainer(_value,_originalInput,_snapshot.Input,_origin)))"),
        ("CheckContainer();OwnType(governing);", "GuardTrace.Data[4]++;CheckContainer();OwnType(governing);"),
        ("ValidatePayload(cell.Value);CheckContainer();\n        }\n        CheckContainer();",
         "ValidatePayload(cell.Value);CheckContainer();\n        }\n        CheckContainer();GuardTrace.Site = -GuardTrace.Site;")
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
    text = text.replace(hist, hist + "\n" + hist.replace("0.1 ", "0.2 ").replace("Creation", "Guarding"))
    text = text.replace("    private static int Main", """    private static int[] data = [];
    private static Action<int,Action?> reset = null!;
    private static CancellationToken token;
    private static int Main""")
    text = text.replace("string schemaHash =", """var runtime = System.Reflection.Assembly.Load("Bosak.XPath.Runtime");
            Check(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(runtime.Location))) == args[4], "Runtime");
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Static;
            var trace = runtime.GetType("Bosak.XPath.Runtime.Vm.GuardTrace")!;
            data = (int[])trace.GetField("Data", flags)!.GetValue(null)!;
            reset = trace.GetMethod("Reset", flags)!.CreateDelegate<Action<int,Action?>>();
            string schemaHash =""")
    text = text.replace("doc.ReadRootScalar()", "doc.ReadRootScalar(token)").replace(
        "doc.ReadScalar(0)", "doc.ReadScalar(0, token)").replace("doc.ReadElement(path)", "doc.ReadElement(path, token)")
    text = text[:text.index("            Observation Measure")] + """
            D OpenOwner() => assess(session, input.Xml).Value ?? throw new InvalidOperationException(input.Id);
            void Control(D owner)
            {
                reset(0, null);
                Check(read(owner, input.Path).IntegerValue == input.Expected, "Control read");
            }
            foreach (bool repeat in new[] { false, true })
            foreach (string kind in new[] { "clean", "withdraw", "cancel", "dispose" })
            foreach (int target in kind == "clean" ? new[] { 0 } :
                kind == "withdraw" ? Enumerable.Range(1, 54) : Enumerable.Range(1, 6).Select(i => i * 9))
            {
                using var owner = OpenOwner();
                if (repeat) Control(owner);
                using var source = new CancellationTokenSource();
                token = source.Token;
                reset(target, kind == "cancel" ? source.Cancel : kind == "dispose" ? owner.Dispose : null);
                string outcome = "ok";
                try
                {
                    var value = read(owner, input.Path);
                    Check(value.IntegerValue == input.Expected, "Wrong integer");
                }
                catch (ArgumentException e) when (kind == "withdraw" && e.Message == "Unissued typed container.")
                { outcome = "withdraw"; }
                catch (OperationCanceledException) when (kind == "cancel" && source.IsCancellationRequested)
                { outcome = "cancel"; }
                catch (ObjectDisposedException) when (kind == "dispose")
                { outcome = "dispose"; }
                finally { token = default; }
                Check(outcome == (target == 0 ? "ok" : kind), "Unexpected delivery " + kind + target);
                var counts = (int[])data.Clone();
                reset(0, null);
                if (target != 0)
                {
                    using var fresh = OpenOwner();
                    Control(fresh);
                }
                rows.Add(new { input.Id, repeat, target, outcome, counts });
            }
        }
""" + text[text.index("        return new { preflight, rows };"):]
    program.write_text(text)
    subprocess.run(["dotnet", "build", "Shared.csproj", "-c", "Release", "--no-restore", "-v:q"],
                   cwd=consumer, check=True, timeout=180)
    shutil.copyfile(consumer / "bin/Release/net10.0/Shared.dll", folder / "Shared.dll")
    binary = runtime(core, work, folder)
    shutil.copyfile(binary, folder / binary.name)
    rows = []
    for lane in P["LANES"]:
        print(lane, flush=True)
        output = subprocess.check_output(["dotnet", str(folder / "Shared.dll"), str(P["BASE"]), lane,
                    "normal", builds["source"], digest(binary)], cwd=folder, timeout=300)
        rows.append(json.loads(output))
    return dict(schema=BASE, core=REV, files=P["inputs"](), script=digest(Path(__file__), True),
                helper=digest(PROFILE, True), binaries={p.name: digest(p) for p in folder.glob("*.dll")}, runs=rows)


def verify(result):
    check(result["files"] == P["inputs"]() and result["script"] == digest(Path(__file__), True)
          and result["helper"] == digest(PROFILE, True) and result["schema"] == BASE and result["core"] == REV,
          "Input drift")
    for name, value in P["PIN"]["signedReplay"]["binaries"].items():
        if name.startswith("Bosak.") and name not in ("Bosak.XPath.Runtime.dll", "Bosak.Schema.dll"):
            check(result["binaries"][name] == value, name)
    check([r["lane"] for r in result["runs"]] == list(P["LANES"]), "Lane drift")
    clean = {False: set(), True: set()}
    for run in result["runs"]:
        check(run["schemaHash"] == result["binaries"]["Bosak.Schema.dll"] and
              run["results"]["preflight"] == P["EXPECTED"], "Preflight")
        rows = run["results"]["rows"]
        expected = [(case, repeat, kind, target) for case in ("root", "item") for repeat in (False, True)
                    for kind, targets in (("ok", [0]), ("withdraw", range(1, 55)),
                                          ("cancel", range(9, 55, 9)), ("dispose", range(9, 55, 9)))
                    for target in targets]
        check([(r["Id"], r["repeat"], r["outcome"], r["target"]) for r in rows] == expected, "Cases")
        for r in rows:
            t, n = r["counts"], r["target"]
            check(len(t) == 31 and t[6] == int(n != 0), "Trigger")
            if n:
                check((t[4], t[5]) == ((n - 1) // 9 + 1, (n - 1) % 9 + 1), "Boundary")
            else:
                clean[r["repeat"]].add(tuple(t))
    for repeat, totals in clean.items():
        check(len(totals) == 1, "Inconsistent successful trace")
        t = totals.pop()
        print("repeat" if repeat else "initial", t[:7], t[7:])
        check(t[4:7] == (6, 9, 0) and t[0] == (70527 if repeat else 99577), "Prior profile")
        check(t[7:] == (11340, 162, 9, 18) * 6, "Stored expansion")
    print("8 controls, 432 withdrawals, 48 cancellations, 48 disposals and 528 fresh-owner recoveries")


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
