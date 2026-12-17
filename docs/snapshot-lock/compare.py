"""Compare the pinned monitor and typed lock with identical snapshot checks."""
import argparse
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

HERE = Path(__file__).resolve().parent
G = runpy.run_path(str(HERE.parent / "native-guard-study/guards.py"))
P, REV, BASE = G["P"], G["REV"], G["BASE"]
check, digest = G["check"], G["digest"]
CORE = "Bosak.XPath.Core.dll"
ORDER = [("monitor", "typed"), ("typed", "monitor")] * 3
PROJECT = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <AssemblyName>Bosak.XPath.Core.Tests</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup><Reference Include="Bosak.XPath.Core" HintPath="Bosak.XPath.Core.dll" /></ItemGroup>
</Project>"""


def patch(file, old, new):
    s = file.read_text(encoding="utf-8")
    check(s.count(old) == 1, old)
    last = list(re.finditer(r"// +\| Charles Korthout +\| 0\.(\d+) +\|.*", s))[-1]
    row = f"//                      | Charles Korthout | 0.{int(last[1])+1:<3} | 17-12-2026     | "
    row += "Measure the shared typed lock in a temporary build.".ljust(88) + " |"
    s = s[:last.end()] + "\n" + row + s[last.end():]
    file.write_text(s.replace(old, new), encoding="utf-8")


def build(core, work):
    prefix = "src/Bosak.XPath.Core"
    archive = work / "core.zip"
    subprocess.run(["git", "-C", str(core), "archive", "--format=zip", "-o", str(archive),
                    REV, "--", prefix], check=True)
    hashes = {}
    for arm in ORDER[0]:
        dest = work / arm
        with zipfile.ZipFile(archive) as z:
            z.extractall(dest)
        src = dest / prefix
        if arm == "typed":
            patch(src / "Xdm/QuerySnapshotLifetime.cs", "internal object SyncRoot",
                  "internal System.Threading.Lock SyncRoot")
            patch(src / "Xdm/SchemaEvidenceKernel.cs", "private object _gate => _lifetime.SyncRoot;",
                  "private System.Threading.Lock _gate => _lifetime.SyncRoot;")
        subprocess.run(["dotnet", "build", str(src / "Bosak.XPath.Core.csproj"), "-c", "Release",
                        "--output", str(dest / "out"), "-p:Version=1.86.0", "-p:NuGetAudit=false",
                        "-p:ImportDirectoryBuildProps=false", "-p:ImportDirectoryBuildTargets=false",
                        "--source", str(src), "-v:q"], check=True, timeout=180)
        hashes[arm] = digest(dest / "out" / CORE)
        probe = dest / "probe"
        probe.mkdir()
        shutil.copyfile(dest / "out" / CORE, probe / CORE)
        shutil.copyfile(HERE / "Program.cs", probe / "Program.cs")
        (probe / "Check.csproj").write_text(PROJECT)
        subprocess.run(["dotnet", "build", "Check.csproj", "-c", "Release", "--source", str(probe),
                        "-v:q"], cwd=probe, check=True, timeout=180)
    return hashes


def invoke(folder, dll, *args):
    return json.loads(subprocess.check_output(["dotnet", str(folder / dll), *args], cwd=folder,
                      env=dict(os.environ, DOTNET_TieredCompilation="0"), timeout=180))


def measure(work, cache, hashes):
    micro, reads = [], []
    for block, order in enumerate(ORDER):
        for arm in order:
            obs = invoke(work / arm / "probe/bin/Release/net10.0", "Bosak.XPath.Core.Tests.dll", hashes[arm])
            micro.append(dict(block=block, arm=arm, **obs))
    print("Isolated ns", micro_summary(micro, hashes), flush=True)
    P["build"].__globals__["REV"] = BASE
    schema, consumer = P["build"](work, cache)
    for arm in ORDER[0]:
        folder = work / arm / "reads"
        shutil.copytree(work / "source", folder)
        shutil.copyfile(work / arm / "out" / CORE, folder / CORE)
        check(digest(folder / CORE) == hashes[arm], "Wrong Core")
    for block, order in enumerate(ORDER[:4]):
        print("Read block", block + 1, flush=True)
        for lane in (P["LANES"] if block < 2 else reversed(P["LANES"])):
            for arm in order:
                obs = invoke(work / arm / "reads", "Shared.dll", str(P["BASE"]), lane,
                             "normal" if block in (0, 3) else "reverse", schema["source"])
                reads.append(dict(block=block, arm=arm, **obs))
    return dict(micro=micro, reads=reads, consumer=consumer, schema=schema["source"],
                hashes=hashes, inputs=P["inputs"](), script=digest(Path(__file__), True),
                program=digest(HERE / "Program.cs", True), base=BASE, revision=REV)


def micro_summary(rows, hashes):
    check([(r["block"], r["arm"]) for r in rows] == [(n, a) for n, o in enumerate(ORDER) for a in o], "Order")
    values = {a: [] for a in ORDER[0]}
    for r in rows:
        check(r["hash"] == hashes[r["arm"]] and len(r["samples"]) == 11 and r["iterations"] == 10**6,
              "Micro identity")
        check(all(s["bytes"] == 0 and s["ticks"] > 0 for s in r["samples"]), "Micro samples")
        values[r["arm"]].append(median(s["ticks"] * 1e9 / r["frequency"] / r["iterations"] for s in r["samples"]))
    return summary(values)


def summary(values):
    a, b = values["monitor"], values["typed"]
    changes = [100 * (y / x - 1) for x, y in zip(a, b, strict=True)]
    return [round(v, 3) for v in (median(a), median(b), median(changes), min(changes), max(changes))]


def verify(data):
    check(data["base"] == BASE and data["revision"] == REV and data["inputs"] == P["inputs"]() and
          data["script"] == digest(Path(__file__), True) and data["program"] == digest(HERE / "Program.cs", True)
          and len(set(data["hashes"].values())) == 2, "Identity")
    print("Check ns", micro_summary(data["micro"], data["hashes"]))
    rows = data["reads"]
    check([(r["block"], r["lane"], r["arm"]) for r in rows] ==
          [(n, l, a) for n, o in enumerate(ORDER[:4]) for l in
           (P["LANES"] if n < 2 else reversed(P["LANES"])) for a in o], "Read order")
    groups = {}
    for r in rows:
        check(r["schemaHash"] == data["schema"] and r["results"]["preflight"] == P["EXPECTED"], "Preflight")
        cases = r["results"]["rows"]
        check(sorted(c["Id"] for c in cases) == ["item", "root"], "Cases")
        for c in cases:
            for phase in ("initial", "repeat"):
                points = [s[phase] for s in c["samples"]]
                check(len(points) == 7 and all(p["Value"] == int(P["EXPECTED"][c["Id"]]) and
                      p["Ticks"] > 0 for p in points), "Value")
                key = (r["lane"], c["Id"], phase)
                pair = groups.setdefault(key, {a: [] for a in ORDER[0]})
                pair[r["arm"]].append(median(p["Ticks"] * 1000 / r["frequency"] for p in points))
    for k, v in groups.items():
        print(*k, summary(v))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    parser.add_argument("--core", type=Path)
    parser.add_argument("--cache", type=Path)
    args = parser.parse_args()
    if args.save:
        if not args.core or not args.cache or args.save.exists():
            parser.error("Provide --core, --cache and a new report path")
        with tempfile.TemporaryDirectory() as tmp:
            work = Path(tmp)
            result = measure(work, args.cache.resolve(), build(args.core.resolve(), work))
    else:
        result = json.loads((HERE / "results.json").read_bytes())
    verify(result)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(result, f, separators=(",", ":"))
            f.write("\n")
