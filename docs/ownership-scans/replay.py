"""Run or verify the paired unchanged source and candidate comparison."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
from statistics import median
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
BASE = HERE.parent / "schema-rc-readiness"
REV = "9eb7190d5907de6f2463be30de9146e2d1585d9f"
FILE = Path("src/Bosak.Schema/Assessment/NativeSchemaInput.cs")
SCAN = "cbac550ea9c4f6ef0ef92e612970276054a7d22caebeb735a86aae0ec200bcf3"
ARMS = ("source", "candidate")
ORDER = [ARMS, ARMS[::-1], ARMS[::-1], ARMS]
LANES = ("scalar", "node")
EXPECTED = {"root": "17", "item": "1", "branch": "2", "root-negative": "Invalid", "item-negative": "Invalid"}
PIN = json.loads((BASE / "BETA12-PUBLICATION.json").read_bytes())


def check(ok, label):
    if not ok:
        raise ValueError(label)


def digest(p, text=False):
    data = p.read_bytes()
    return hashlib.sha256(data.replace(b"\r\n", b"\n") if text else data).hexdigest()


def inputs():
    check(digest(ROOT / FILE, True) == SCAN, "Candidate drift")
    return {p.relative_to(ROOT).as_posix(): digest(p, True) for p in
            (HERE / "Program.cs", HERE / "replay.py", ROOT / FILE, BASE / "xslt-beta12/plan.json",
             BASE / "xslt-beta12/CompareXslt.csproj", BASE / "BETA12-PUBLICATION.json")}


def build(work, cache):
    pin = PIN["signedReplay"]["binaries"]
    archive = cache / "bosak.schema/0.56.0-beta.12/bosak.schema.0.56.0-beta.12.nupkg"
    check(digest(archive) == PIN["registryPackageSha256"], "Signed package drift")
    candidate = work / "modified"
    inputs()
    source = work / "original"
    subprocess.run(["git", "archive", "--format=zip", "-o", str(work / "base.zip"), REV,
                    "--", "src", "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                    ".editorconfig"], cwd=ROOT, check=True)
    with zipfile.ZipFile(work / "base.zip") as z:
        z.extractall(source)
    shutil.copytree(source, candidate)
    for tree, origin in ((source, source), (candidate, ROOT)):
        (tree / FILE).write_bytes((origin / FILE).read_bytes().replace(b"\r\n", b"\n"))
    artifacts = {}
    cmd = ["dotnet", "build", "-c", "Release", "-p:MinVerSkip=true", "-v:q"]
    for arm, tree in (("source", source), ("candidate", candidate)):
        subprocess.run([*cmd, "src/Bosak.Schema/Bosak.Schema.csproj"], cwd=tree, check=True, timeout=300)
        artifacts[arm] = tree / "src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll"

    consumer = work / "consumer"
    consumer.mkdir()
    shutil.copyfile(HERE / "Program.cs", consumer / "Program.cs")
    shutil.copyfile(BASE / "xslt-beta12/CompareXslt.csproj", consumer / "Shared.csproj")
    shutil.copyfile(source / "global.json", consumer / "global.json")
    subprocess.run([*cmd, "Shared.csproj", "--source", str(cache), "-p:RestorePackagesPath=" + str(cache)],
                   cwd=consumer, check=True, timeout=240)
    out = consumer / "bin/Release/net10.0"
    hashes = {p.name: digest(p) for p in out.glob("Bosak.*.dll")}
    check(len(hashes) == 10 and all(pin.get(k) == v for k, v in hashes.items()), "Payload drift")
    schema = "Bosak.Schema.dll"
    for arm in ARMS:
        dest = work / arm
        shutil.copytree(out, dest)
        shutil.copyfile(artifacts[arm], dest / schema)
        for f in out.iterdir():
            if f.is_file() and f.name != schema:
                check(digest(f) == digest(dest / f.name), "Dependency drift")
    return {arm: digest(work / arm / schema) for arm in ARMS}, digest(out / "Shared.dll")


def run(cache):
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        hashes, consumer = build(work, cache.resolve())
        rows = []
        for n, order in enumerate(ORDER):
            for lane in LANES if n % 2 == 0 else reversed(LANES):
                print("Block", n + 1, lane, *order, flush=True)
                for arm in order:
                    output = subprocess.check_output(["dotnet", str(work / arm / "Shared.dll"),
                        str(BASE), lane, "reverse" if n % 2 else "normal", hashes[arm]],
                        cwd=work / arm, env=dict(os.environ, DOTNET_TieredCompilation="0"), timeout=180)
                    row = json.loads(output)
                    check(row["results"]["preflight"] == EXPECTED, arm + " preflight")
                    rows.append(dict(block=n, arm=arm, **row))
        return dict(files=inputs(), builds=hashes, consumer=consumer, runs=rows)


def verify(report):
    check(report["files"] == inputs(), "Input drift")
    builds = report["builds"]
    check(set(builds) == set(ARMS) and len(set(builds.values())) == 2, "Identity drift")
    runs = report["runs"]
    planned = [(n, lane, arm) for n, order in enumerate(ORDER)
               for lane in (LANES if n % 2 == 0 else reversed(LANES)) for arm in order]
    check([(r["block"], r["lane"], r["arm"]) for r in runs] == planned, "Order drift")
    check(len({(r["cpu"], r["runtime"], r["frequency"]) for r in runs}) == 1, "Runtime drift")
    data = {}
    for r in runs:
        check(r["schemaHash"] == builds[r["arm"]], "Loaded image drift")
        check(r["results"]["preflight"] == EXPECTED, "Preflight drift")
        rows = r["results"]["rows"]
        check([t["Id"] for t in rows] == (["item", "root"] if r["block"] % 2 else ["root", "item"]),
              "Workload order")
        for t in rows:
            check(len(t["samples"]) == 7, "Missing sample")
            for phase in ("initial", "repeat"):
                points = [s[phase] for s in t["samples"]]
                check(all(x["Value"] == int(EXPECTED[t["Id"]]) and x["Ticks"] > 0 and
                          x["Bytes"] > 0 and x["Collections"] >= 0 for x in points), "Observation drift")
                group = data.setdefault((r["lane"], t["Id"], phase), {a: [] for a in ARMS})
                group[r["arm"]].append((median(x["Ticks"] * 1000 / r["frequency"] for x in points),
                                        median(x["Bytes"] for x in points)))
    for key, group in data.items():
        check(all(y[1] < x[1] for x, y in zip(group["source"], group["candidate"], strict=True)),
              "Allocation regression " + str(key))
        times = {a: [x[0] for x in group[a]] for a in ARMS}
        delta = [100 * (y / x - 1) for x, y in zip(times["source"], times["candidate"], strict=True)]
        print(*key, [round(median(times[a]), 2) for a in ARMS],
              [round(x, 2) for x in (median(delta), min(delta), max(delta))],
              [median(x[1] for x in group[a]) for a in ARMS])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path, help="Run the comparison and create a new report")
    parser.add_argument("--cache", type=Path, help="Local verified beta.12 NuGet cache for a fresh run")
    args = parser.parse_args()
    if args.save and (not args.cache or args.save.exists()):
        parser.error("Use --cache and a new report path with --save")
    if not args.save:
        check(digest(HERE / "results.json", True) in (HERE / "README.md").read_text(encoding="utf-8"),
              "Retained measurement hash drift")
    report = run(args.cache) if args.save else json.loads((HERE / "results.json").read_bytes())
    verify(report)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(report, f, separators=(",", ":"))
            f.write("\n")
