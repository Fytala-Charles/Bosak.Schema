"""Reconcile exclusive first-read stages against the prior field-order receipt."""
import argparse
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
    subprocess.run(["dotnet", "build", str(root.parent / "price-first-read/FirstPrice.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/FirstPrice/release"
    binary = out / "FirstPrice.dll"
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Signed payload drift")
    prior = read(root.parent / "price-first-read/results.json")
    require(dlls == prior["assemblies"] and plan["core"] == prior["core"], "Prior identity drift")
    subprocess.run([sys.executable, "-B", str(root / "count.py"), str(args.core.resolve()),
                    str(binary), str(work / "counted")], check=True, timeout=360)
    sample = read(work / "counted/counts0.json")
    expected = prior["counterBuild"]["rows"]
    require(len(expected) == 32, "Workload drift")
    miss = "Governing ListFlag Atomic Evidence Declared OwnDeclared Actual OwnActual Origin Payload ValidateAtomic ReadReturn Capture PostCapture Group".split()
    stages = ["Lookup", *miss, *("Stored Registration BeforeProvider Provider DeliveryObject Install "
                                 "SelectGroup CommitCheck AfterCommit Count Transport Final").split()]
    breakdown = {}
    observations = []
    for row, original in zip(sample["rows"], expected, strict=True):
        identity = {key: row[key] for key in ("lane", "order", "position")}
        require(all(original[k] == v for k, v in identity.items()), "Read order drift")
        pos = row["position"] - 1
        first = row["order"].index(row["order"][pos]) == pos
        label = "first" if first else "repeat"
        totals = original["counts"]
        counts = row["counts"]
        require(len(totals) == 12 and {k: v for k, v in counts.items() if "__" not in k} == totals,
                "Method count drift")
        require(len(counts) == 12 + len(stages) * 13, "Unexpected snapshot inventory")
        previous = dict.fromkeys(totals, 0)
        intervals = {}
        for stage in stages + ["Remainder"]:
            if stage == "Remainder":
                current = totals
            else:
                visited = first or stage not in miss
                require(counts[stage + "__visits"] == int(visited), "Wrong visit count: " + stage)
                current = {key: counts[stage + "__" + key] for key in totals}
                if not visited:
                    require(not any(current.values()), "Unvisited boundary changed")
                    current = previous
            delta = {key: current[key] - previous[key] for key in totals}
            require(min(delta.values()) >= 0, "Out-of-order snapshot: " + stage)
            intervals[stage] = delta
            previous = current
        require(all(sum(v[k] for v in intervals.values()) == total for k, total in totals.items()),
                "Unreconciled intervals")
        require(breakdown.setdefault(label, intervals) == intervals, "Stage variation across fields or orders")
        observations.append(dict(**identity, access=label))
    key = "QueryNodeFacts_CheckFacts"
    changes = {stage: values[key] - breakdown["repeat"][stage][key]
               for stage, values in breakdown["first"].items()}
    require(sum(changes.values()) == 1245, "Unreconciled first-read cost")
    result = dict(core=plan["core"], assemblies=dlls, runtime=sample["runtime"], observations=observations,
                  intervals=breakdown, checkFactsDifference=changes)
    recorded = root / "detailed.json"
    broad = read(root / "results.json")["intervals"]
    for label, intervals in breakdown.items():
        for stage, counts in broad[label].items():
            parts = (["Evidence", "Declared", "OwnDeclared", "Actual", "OwnActual", "Origin", "Payload",
                      "ValidateAtomic"] if stage == "ValidateAtomic" else [stage])
            require(all(sum(intervals[p][key] for p in parts) == n for key, n in counts.items()),
                    "Original stage drift: " + stage)
    if recorded.exists():
        require(read(recorded)["intervals"] == breakdown, "Stage drift")
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(result, stream, indent=2)
            stream.write("\n")
    print("Both processes matched all 32 reads and all twelve counters.")
    print(changes)
