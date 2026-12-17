"""Trace the six stored validation sites and verify the prior mutation evidence."""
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
    names = ("stored", "provider", "commit", "count", "transport", "final")
    trace = {}
    for row, original in zip(sample["rows"], expected, strict=True):
        require(all(row[k] == original[k] for k in ("lane", "order", "position")), "Read order drift")
        pos = row["position"] - 1
        access = "first" if row["order"].index(row["order"][pos]) == pos else "repeat"
        counts = row["counts"]
        require(len(original["counts"]) == 12 and all(counts[k] == v for k, v in original["counts"].items()),
                "Prior counter drift")
        keys = list(original["counts"]) + ["Input", "Origin", "Container", "Install", "CacheCheck"]
        last = dict.fromkeys(keys, 0)
        intervals = {}
        for site, name in enumerate(names, 1):
            for boundary in ("Enter", "Exit"):
                prefix = f"{boundary}{site}__"
                require(counts[prefix + "visits"] == 1, "Site count drift")
                require(counts[prefix + "QueryTypedContainer_ValidateStored"] == site - int(boundary == "Enter"),
                        "Site order drift")
                current = {k: counts[prefix + k] for k in keys}
                delta = {k: current[k] - last[k] for k in keys}
                require(min(delta.values()) >= 0, "Negative delta")
                if boundary == "Exit":
                    delta["tail"] = counts[prefix + "Tail"]
                    require(delta["tail"] == 123, "Unexpected final ownership order")
                intervals[("before-" if boundary == "Enter" else "") + name] = delta
                last = current
        intervals["after-final"] = {k: counts[k] - last[k] for k in keys}
        require(min(intervals["after-final"].values()) >= 0, "Final counter drift")
        require(trace.setdefault(access, intervals) == intervals, "Variation within access class")
    require(len(trace) == 2, "Access class missing")
    subprocess.run([sys.executable, "-B", str(root.parent / "price-guard-experiment/issuer-review/verify.py")],
                   check=True, timeout=30)
    result = dict(core=plan["core"], assemblies=dlls, runtime=sample["runtime"], calls=len(expected),
                  traces=trace)
    recorded = root / "results.json"
    if recorded.exists():
        require(read(recorded)["traces"] == trace, "Boundary drift")
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(result, stream, indent=2)
            stream.write("\n")
    print("Both processes matched all 32 accesses and all six sites.")
