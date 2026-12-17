"""Compute proposed local targets and test an unchanged control."""
import json
import math
from pathlib import Path
from statistics import median
import sys

root = Path(__file__).resolve().parent
consumer = root.parent / "price-consumer"
paths = [consumer / "results.json", consumer / "repeat.json",
         Path(sys.argv[1]) if len(sys.argv) > 1 else root / "control.json"]
records = [json.loads(p.read_bytes()) for p in paths]
reference = records[0]


def measurements(record, lane):
    if any(record[key] != reference[key] for key in ("planSha256", "assemblies")):
        raise ValueError("Different plan or assemblies")
    result = []
    for sample, expected in zip(record["samples"], reference["samples"], strict=True):
        if sample["checks"] != expected["checks"] or sample["runtime"] != expected["runtime"]:
            raise ValueError("Controls or runtime changed")
        row, = [v for v in sample["timings"] if v["lane"] == lane and v["variant"] == "both"]
        if row["count"] != 8 or row["nativeReads"] != 16:
            raise ValueError("Workload changed")
        if not (math.isfinite(row["ms"]) and row["ms"] > 0 and row["allocated"] > 0):
            raise ValueError("Invalid measurement")
        result.append(row)
    if len(result) != 4:
        raise ValueError("Expected four processes")
    return result


def summarize(lane):
    first, repeat, control = [measurements(record, lane) for record in records]
    metrics = {}
    for key in ("ms", "allocated"):
        values = [row[key] for row in first + repeat]
        base = median(values)
        observed = median(row[key] for row in control)
        metrics[key] = dict(reference=round(base, 8), minimum=min(values), maximum=max(values),
                            control=round(observed, 8), changePercent=round(100 * (observed / base - 1), 3))
    time, memory = metrics["ms"], metrics["allocated"]
    targets = {}
    for label, timeFactor, byteFactor in [("time", 85, 101), ("allocation", 105, 95)]:
        ms = round(time["reference"] * timeFactor / 100, 8)
        size = math.floor(memory["reference"] * byteFactor / 100)
        targets[label] = dict(maxMs=ms, maxBytes=size,
                              controlMeetsTarget=time["control"] <= ms and memory["control"] <= size)
    return dict(metrics=metrics, targets=targets)


report = {lane: summarize(lane) for lane in ("scalar", "node")}
print(json.dumps(report, indent=2))
if any(v["controlMeetsTarget"] for route in report.values() for v in route["targets"].values()):
    sys.exit("Unchanged control met a target. Suspend and investigate.")
