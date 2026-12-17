"""Compare price reads across field orders with a separate counter build."""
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
    subprocess.run(["dotnet", "build", str(root / "FirstPrice.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/FirstPrice/release"
    binary = out / "FirstPrice.dll"
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Signed payload drift")
    lanes = ("scalar", "node")
    sequences = ("AABB", "BBAA", "ABAB", "BABA")
    expected = {(lane, seq, pos) for lane in lanes for seq in sequences for pos in range(1, 5)}

    def verify(sample, counters):
        rows = sample["rows"]
        require(len(rows) == len(expected) and
                {(r["lane"], r["order"], r["position"]) for r in rows} == expected, "Inventory drift")
        for r in rows:
            if counters:
                require(len(r["counts"]) == 12, "Counter inventory drift")
            else:
                require(r["ms"] > 0 and r["allocated"] > 0, "Invalid measurement")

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
    previous = read(root.parent / "price-siblings/results.json")["counterBuild"]["rows"]
    summary = []
    for lane in lanes:
        prior = {r["action"]: r["counts"] for r in previous if r["siblings"] == 0 and r["lane"] == lane}
        for seq in sequences:
            rows = [r for r in counted["rows"] if r["lane"] == lane and r["order"] == seq]
            for first, phase in [(True, "full"), (False, "retained")]:
                group = [r for r in rows if (seq.index(seq[r["position"]-1]) == r["position"]-1) == first]
                require(len(group) == 2, "Access classification drift")
                for key, value in prior[phase].items():
                    total = sum(r["counts"][key] for r in group)
                    require(total + (prior["assessment"][key] if first else 0) == value,
                            f"Unreconciled {lane} {seq} {phase} {key}")
        for key in "AB":
            for first in (True, False):
                def select(sample):
                    return [r for r in sample["rows"] if r["lane"] == lane and
                            r["order"][r["position"]-1] == key and
                            (r["order"].index(key) == r["position"]-1) == first]
                times = [r for sample in samples for r in select(sample)]
                counts = [r["counts"] for r in select(counted)]
                summary.append(dict(lane=lane, field=key, first=first, n=len(times),
                                    ms=round(median(r["ms"] for r in times), 4),
                                    bytes=median(r["allocated"] for r in times),
                                    checkFacts=[v["QueryNodeFacts_CheckFacts"] for v in counts]))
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
