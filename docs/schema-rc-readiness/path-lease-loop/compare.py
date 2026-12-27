"""Compare ordered two-member dispatch against the original loop in temporary builds."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import hashlib
import io
import json
import os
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
DLL = "Bosak.XPath.Runtime.dll"
ARMS = ("loop", "direct")
CLIENT = """
    const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic |
        System.Reflection.BindingFlags.Instance;
    var leaseType = System.Reflection.Assembly.Load("Bosak.XPath.Runtime")
        .GetType("Bosak.XPath.Runtime.Vm.SchemaOperationLeaseSet")!;
    var memberType = leaseType.GetNestedType("Member", System.Reflection.BindingFlags.NonPublic)!;
    var memberCtor = memberType.GetConstructors(flags | System.Reflection.BindingFlags.Public).Single();
    var leaseCtor = leaseType.GetConstructors(flags).Single();
    int cases = 0;
    foreach (int count in new[] { 0, 1, 2, 3 })
    foreach (int stopAt in Enumerable.Range(-3, count + 4))
    {
        // -3 closed, -2 cancelled, -1 clean, 0 session throws, 1..count member throws.
        var calls = new List<int>();
        using var source = new CancellationTokenSource();
        if (stopAt == -2) source.Cancel();
        void Visit(int id)
        {
            calls.Add(id);
            if (id == stopAt) throw new InvalidOperationException("probe");
        }
        var members = Array.CreateInstance(memberType, count);
        for (int i = 0; i < count; i++)
        {
            int id = i + 1;
            members.SetValue(memberCtor.Invoke([source, (Action)(() => Visit(id)),
                (Func<IDisposable>)(() => throw new InvalidOperationException("Unexpected admission"))]), i);
        }
        object instance = leaseCtor.Invoke([members, stopAt == -3 ? null : Array.Empty<IDisposable>(),
            (Action)(() => Visit(0)), source.Token]);
        var invoke = leaseType.GetMethod("Check", flags)!.CreateDelegate<Action>(instance);
        int outcome = -1;
        try { invoke(); }
        catch (ObjectDisposedException) { outcome = -3; }
        catch (OperationCanceledException ex) when (ex.CancellationToken == source.Token) { outcome = -2; }
        catch (InvalidOperationException ex) when (ex.Message == "probe") { outcome = calls.Last(); }
        Check(outcome == stopAt);
        Check(calls.SequenceEqual(Enumerable.Range(0, stopAt < -1 ? 0 : stopAt == -1 ? count + 1 : stopAt + 1)));
        cases++;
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
    note = "Compare ordered lease callbacks in an isolated diagnostic build."
    row = f"//                      | Charles Korthout | {version:<5} | 27-12-2026     | {note:88} |"
    path.write_text(text[:last.end()] + "\n" + row + text[last.end():] + extra, encoding="utf-8")


def runtime(core, work, payload, arm):
    prefix = "src/Bosak.XPath.Runtime/"
    archive = subprocess.check_output(["git", "-C", str(core.resolve()), "archive", "--format=zip", PIN, prefix])
    with zipfile.ZipFile(io.BytesIO(archive)) as files:
        files.extractall(work)
    src = work / prefix
    if arm == "direct":
        edit(src / "Vm/SchemaOperationLeaseSet.cs", [
            ("foreach (var member in _members) member.Check();", """if (_members.Length == 2)
        {
            _members[0].Check();
            _members[1].Check();
        }
        else
        {
            foreach (var member in _members) member.Check();
        }""")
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


def schedule(swap):
    for index in range(4):
        for tiered in ([1, 0] if index % 2 == 0 else [0, 1]):
            for lane in (["scalar", "node"] if index < 2 else ["node", "scalar"]):
                reverse = (int(swap) + index + tiered + (lane == "node")) % 2
                yield index, tiered, lane, 1 if index < 2 else -1, ARMS[::-1] if reverse else ARMS


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(args, work):
    client = work / "Probe.cs.txt"
    shutil.copyfile(BASE / "path-reads/Client.cs.txt", client)
    edit(client, [("    var plan =", CLIENT + "    var plan ="),
                  ("lane, steps, direction, xml, samples,", "cases, lane, steps, direction, xml, samples,")])
    hashes, plan, host = TOOLS["build"](work, args, client)
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    expected = TOOLS["verify"](host, "candidate")
    binaries = {arm: runtime(args.core, work / arm, host, arm) for arm in ARMS}
    identity = {arm: digest(path) for arm, path in binaries.items()}
    rows = []
    for index, tiered, lane, direction, order in schedule(args.swap):
        for arm in order:
            shutil.copyfile(binaries[arm], host / DLL)
            for name, value in expected.items():
                check(digest(host / name) == (identity[arm] if name == DLL else value), "Binary drift")
            row = json.loads(subprocess.check_output(
                ["dotnet", str(host / "Memory.dll"), str(plan), lane, str(direction), "4"],
                cwd=host, timeout=300, env=dict(os.environ, DOTNET_TieredCompilation=str(tiered))))
            check(row["cases"] == 22 and len(row["samples"]) == 14, "Missing control")
            row.update(arm=arm, tiered=tiered, pair=index)
            rows.append(row)
            print(len(rows), arm, tiered, lane, flush=True)
    return dict(swap=args.swap, core=PIN, baseline=expected, runtimeHashes=identity, runs=rows)


def summarize(report):
    baseline = json.loads((BASE / "path-reads/results.json").read_bytes())
    check(report["core"] == PIN and report["baseline"] == baseline["hashes"], "Source or package drift")
    hashes = report["runtimeHashes"]
    check(set(hashes) == set(ARMS) and len(set(hashes.values())) == 2 and
          all(re.fullmatch("[0-9a-f]{64}", v) for v in hashes.values()), "Runtime identity drift")
    groups = {}
    rows = report["runs"]
    check(len(rows) == 32, "Incomplete pairs")
    for n, (index, tiered, lane, direction, order) in enumerate(schedule(report.get('swap', False))):
        ref = next(r for r in baseline["runs"] if r["lane"] == lane and r["direction"] == direction
                   and r["steps"] == 4)
        scores = {}
        for arm, row in zip(order, rows[2*n:2*n+2], strict=True):
            check((row["arm"], row["tiered"], row["pair"], row["cases"]) == (arm, tiered, index, 22),
                  "Order or callback drift")
            for key in ("lane", "steps", "direction", "xml", "runtime", "serverGc"):
                check(row[key] == ref[key], "Workload drift: " + key)
            check(type(row["frequency"]) is int and row["frequency"] > 0, "Invalid clock")
            for sample, control in zip(row["samples"], ref["samples"], strict=True):
                check(sample["values"] == control["values"] and sample["cancelled"] is True, "Read drift")
                for key in ("first", "again"):
                    check(len(sample[key]) == 14 and all(type(t) is int and t > 0 for t in sample[key]),
                          "Timing drift")
            scores[arm] = {key: statistics.median(sum(s[key]) for s in row["samples"]) * 1000 / row["frequency"]
                           for key in ("first", "again")}
        for key in ("first", "again"):
            change = (scores["direct"][key] / scores["loop"][key] - 1) * 100
            groups.setdefault((tiered, lane, key), []).append(change)
    for key, changes in groups.items():
        print(*key, *(round(f(changes), 2) for f in (statistics.median, min, max)))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("core", "control", "candidate", "save"):
        parser.add_argument("--" + name, type=Path)
    parser.add_argument("--swap", action="store_true")
    args = parser.parse_args()
    if any(vars(args).values()):
        if not (args.core and args.control and args.candidate and args.save) or args.save.exists():
            parser.error("Provide Core, both package folders and a new filename")
        with tempfile.TemporaryDirectory() as tmp:
            report = run(args, Path(tmp))
        summarize(report)
        with args.save.open("x", encoding="utf-8", newline="\n") as out:
            json.dump(report, out, separators=(",", ":"))
            out.write("\n")
    else:
        for name, swap in (("results.json", False), ("repeat.json", True)):
            report = json.loads((HERE / name).read_bytes())
            check(report.get("swap", False) is swap, "Wrong execution order")
            print(name)
            summarize(report)
