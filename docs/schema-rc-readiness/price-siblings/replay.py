"""Compare price reads across sibling counts with a separate counter build."""
import argparse
from statistics import median
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import tempfile

root = Path(__file__).resolve().parent
parser = argparse.ArgumentParser()
parser.add_argument("core", type=Path)
parser.add_argument("--cache", type=Path)
parser.add_argument("--output", type=Path)
args = parser.parse_args()


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def read(path):
    return json.loads(path.read_bytes())


plan_file = root.parent / "price-beta12/plan.json"
require(sha(plan_file.read_bytes().replace(b"\r\n", b"\n")) ==
        "e3e569fc67dd67a224adc1fab1163cd1f91f15d3bfa374bdc58a51455bd4b62a", "Plan drift")
plan = read(plan_file)
receipt = read(root.parent / "BETA12-PUBLICATION.json")
example = subprocess.check_output(["git", "-C", str(args.core.resolve()), "show",
                                   plan["core"] + ":integrations/Schema/Example/PriceExample.cs"])
require(sha(example) == plan["sourceSha256"], "Example drift")
with tempfile.TemporaryDirectory() as temp:
    work = Path(temp)
    source = work / "PriceExample.cs"
    source.write_bytes(example)
    cache = args.cache.resolve() if args.cache else work / "cache"
    feed = str(cache) if args.cache else "https://api.nuget.org/v3/index.json"
    subprocess.run(["dotnet", "build", str(root / "SiblingPrice.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/SiblingPrice/release"
    binary = out / "SiblingPrice.dll"
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Signed payload drift")
    sizes = (0, 1, 4, 12)
    lanes = ("scalar", "node")
    phases = ("assessment", "full", "retained")
    expected = {(size, lane, phase) for size in sizes for lane in lanes for phase in phases}

    def verify(sample, counters):
        rows = sample["rows"]
        require(len(rows) == len(expected) and
                {(r["siblings"], r["lane"], r["action"]) for r in rows} == expected, "Inventory drift")
        for r in rows:
            require(r["n"] == (1 if counters else 500 if r["action"] == "assessment" else 3), "Batch drift")
            if counters:
                require(len(r["counts"]) == 12, "Probe inventory drift")
            else:
                require(r["elapsed"] > 0 and r["allocated"] > 0, "Invalid sample")

    samples = []
    for i in range(4):
        path = work / f"signed{i}.json"
        subprocess.run(["dotnet", str(binary), str(plan_file), str(i), str(path)], check=True, timeout=180)
        sample = read(path)
        verify(sample, False)
        samples.append(sample)
        print(f"Signed process {i+1} completed", flush=True)
    subprocess.run([sys.executable, "-B", str(root.parent / "price-profile/count.py"), str(args.core.resolve()),
                    str(binary), str(work / "counted")], check=True, timeout=360)
    counted = read(work / "counted/counts0.json")
    verify(counted, True)
    summary = []
    for lane in lanes:
        for phase in phases:
            baseline = None
            for size in sizes:
                def select(sample):
                    return next(r for r in sample["rows"] if (r["lane"], r["action"], r["siblings"]) ==
                                (lane, phase, size))
                counts = select(counted)["counts"]
                if baseline is None:
                    baseline = counts
                rows = [select(sample) for sample in samples]
                summary.append(dict(lane=lane, phase=phase, siblings=size,
                                    ms=round(median(r["elapsed"]/r["n"] for r in rows), 5),
                                    bytes=round(median(r["allocated"]/r["n"] for r in rows), 2),
                                    changed=[key for key in counts if counts[key] != baseline[key]]))
    result = dict(assemblies=dlls, core=plan["core"], signed=samples, counterBuild=counted, summary=summary)
    recorded = root / "results.json"
    if recorded.exists():
        require(counted["rows"] == read(recorded)["counterBuild"]["rows"], "Counter drift")
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(result, stream, indent=2)
            stream.write("\n")
    for row in summary:
        print(row)
