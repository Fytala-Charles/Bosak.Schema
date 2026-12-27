"""Sample the exact isolated consumer binaries from the two recorded package runs."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import statistics
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
ROOT = BASE.parents[1]
PINS = {
    "control": ("e67dfbc9adb5b1275ea5afd391773042bc541806", "path-cancellation"),
    "candidate": ("cf4fa59230a9b4d6dcee6618a17459ad601c1eca", "four-step-paths"),
}


def verify(folder, name):
    commit, dossier = PINS[name]
    receipt = json.loads(subprocess.check_output(
        ["git", "show", f"{commit}:docs/schema-rc-readiness/{dossier}/package-replay.json"], cwd=ROOT))
    hashes = dict(receipt["dependencies"])
    hashes["Bosak.Schema.dll"] = receipt["dllSha256"]
    for file, digest in hashes.items():
        if hashlib.sha256((folder / file).read_bytes()).hexdigest() != digest:
            raise ValueError(f"{name} binary mismatch: {file}")
    return hashes


def build(work, args, source):
    hashes = {name: verify(getattr(args, name), name) for name in PINS}
    plan = runpy.run_path(str(BASE / "recursive-capacity-review/capacity.py"))["inputs"]()
    path = work / "plan.json"
    path.write_text(json.dumps(plan), encoding="utf-8")
    shutil.copyfile(source, work / "Program.cs")
    for file in hashes["control"]:
        shutil.copyfile(args.control / file, work / file)
    project = work / "Memory.csproj"
    project.write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <OutputType>Exe</OutputType>
  </PropertyGroup>
  <ItemGroup><Reference Include="Bosak.*.dll" /></ItemGroup>
</Project>""", encoding="utf-8")
    subprocess.run(["dotnet", "build", str(project), "-c", "Release", "-v:q",
                    "-p:NuGetAudit=false", "--source", str(work)], cwd=work, check=True, timeout=180)
    host = work / "bin/Release/net10.0"
    return hashes, path, host


def run(work, args):
    hashes, path, host = build(work, args, HERE / "Client.cs.txt")
    modes = [("control", False, 3), ("candidate", False, 3),
             ("candidate", True, 3), ("candidate", True, 4)]
    results = []
    for repeat in range(3):
        for name, enabled, steps in modes[repeat:] + modes[:repeat]:
            for file in hashes[name]:
                shutil.copyfile(getattr(args, name) / file, host / file)
            verify(host, name)
            for lane in (["scalar", "node"] if repeat != 1 else ["node", "scalar"]):
                row = json.loads(subprocess.check_output(
                    ["dotnet", str(host / "Memory.dll"), str(path), lane, str(enabled), str(steps)],
                    cwd=host, timeout=600))
                if (row["lane"], row["enabled"], row["steps"], row["documents"], row["leaves"]) != (
                        lane, enabled, steps, 8, 18 - steps) or row["peak"] <= 0:
                    raise ValueError("Unexpected workload or invalid peak")
                results.append(dict(row, package=name, repeat=repeat + 1))
                print(len(results), name, enabled, steps, lane, row["peak"], flush=True)
    return dict(hashes=hashes, samples=results)


def summarize(report):
    groups = {}
    for row in report["samples"]:
        key = (row["package"], row["enabled"], row["steps"], row["lane"])
        groups.setdefault(key, []).append(row)
    for key, rows in groups.items():
        if len(rows) != 3:
            raise ValueError("Incomplete sample")
        live = [n - r["baseline"] for r in rows for n in r["live"]]
        after = [r["released"][-1] - r["baseline"] for r in rows]
        print(*key, statistics.median(live), min(after), max(after), max(r["peak"] for r in rows))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("control", type=Path)
    parser.add_argument("candidate", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        report = run(Path(tmp), args)
    summarize(report)
    with args.output.open("x", encoding="utf-8", newline="\n") as out:
        json.dump(report, out, indent=2)
        out.write("\n")
