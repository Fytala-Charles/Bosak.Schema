"""Verify retained node load observations and score provisional latency and memory targets."""
import argparse
from collections import Counter
import hashlib
import json
import math
from pathlib import Path
import random
import runpy
from statistics import median
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
MIB = 1024 ** 2
CLASSES = ["price-valid", "price-lexical", "price-missingCurrency", "price-child", "depth-3", "depth-4"]


def check(ok, message):
    if not ok:
        raise ValueError(message)


def rank(hist, percentile):
    target = (sum(hist.values()) * percentile + 99) // 100
    for b in sorted(hist):
        target -= hist[b]
        if target <= 0:
            return b / 1000 if b <= 25000 else 25 + b - 25000
    raise ValueError("Missing histogram")


def score(phases, typed, steady, shared=False):
    elapsed = sum(p["elapsed"] for p in phases)
    rows = {}
    misses = []
    for i, label in enumerate(CLASSES):
        if shared and i == 5:
            check(all(not p["hist"][i] for p in phases), "Fourth-index input in shared subset")
            continue
        bins = Counter()
        for p in phases:
            for k, n in p["hist"][i].items():
                check(str(int(k)) == k and 0 <= int(k) <= 35000 and type(n) is int and n > 0,
                      "Invalid latency bin")
                bins[int(k)] += n
        count = sum(bins.values())
        check(count > 0, "Missing input class")
        row = dict(n=count, p50=rank(bins, 50), p95=rank(bins, 95),
                   p99=rank(bins, 99) if count >= 1000 else None)
        if steady and (not typed or i in (0, 4, 5)):
            limits = (10, 25) if not typed else (250, 500) if i == 0 else (1500, 2000)
            for key, limit in zip(("p95", "p99"), limits):
                if row[key] is None or row[key] > limit:
                    misses.append(f"{label} {key}")
        rows[label] = row
    total = sum(v["n"] for v in rows.values())
    peak = max(p["peakBytes"] for p in phases)
    if steady and peak > 512 * MIB:
        misses.append("peak memory")
    return dict(seconds=round(elapsed, 2), requests=total, perSecond=round(total / elapsed, 3),
                peakMiB=round(peak / MIB, 2),
                maxHeapMiB=round(max(m[2] for p in phases for m in p["memory"]) / MIB, 2),
                classes=rows, misses=misses)


def check_mix(phase, mix):
    # Every worker consumes complete cycles plus one prefix of its rotated cycle.
    counts = [sum(h.values()) for h in phase["hist"]]
    total = sum(counts)
    for i, count in enumerate(counts):
        weight = mix.count(i) / len(mix)
        lo = hi = 0
        for worker in range(phase["count"]):
            start = 37 * worker % len(mix)
            delta = 0
            bounds = [0]
            for j in mix[start:] + mix[:start]:
                delta += (j == i) - weight
                bounds.append(delta)
            lo += min(bounds)
            hi += max(bounds)
        check(lo - 1e-5 <= count - total * weight <= hi + 1e-5, "Class balance drift")


def verify(records):
    package = json.loads((BASE / "four-step-paths/package-replay.json").read_bytes())
    meta = records["manifest"]
    check(meta["smoke"] is False, "Smoke run cannot qualify")
    check(meta["hashes"] == dict(package["dependencies"], **{"Bosak.Schema.dll": package["dllSha256"]}),
          "Assembly drift")
    source = (HERE / "Load.cs.txt").read_bytes().replace(b"\r\n", b"\n")
    check(meta["source"] in {hashlib.sha256(data).hexdigest()
                            for data in (source, source.replace(b"\n", b"\r\n"))}, "Source drift")
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp) / "inputs"
        runpy.run_path(str(BASE / "deployment-profile/fixtures.py"))["generate"](folder)
        inputs = json.loads((folder / "manifest.json").read_bytes())
    check(inputs["sha256"] == meta["inputs"], "Input drift")
    mix = [i for i, row in enumerate(inputs["cases"]) for _ in range(row["percent"])]
    random.Random(349).shuffle(mix)
    check(mix == meta["mix"], "Mix drift")
    expected = {"manifest"}
    runtime = records["cold-1-0"]
    probes = 0

    def process(mode, workers, index):
        nonlocal probes
        name = f"{mode}-{workers}-{index}"
        expected.add(name)
        row = records[name]
        check((row["mode"], row["workers"], row["mask"]) == (mode, workers, 15), "Process drift")
        check(row["names"] == [s + ".xml" for s in CLASSES], "Class drift")
        check(all(row[k] == runtime[k] for k in ("runtime", "os", "serverGc")), "Host drift")
        check(0 < row["peakBytes"] < 1024 * MIB, "Safety stop")
        check(row["probes"] == workers * (1 if mode == "cold" else 2), "Missing token probes")
        probes += row["probes"]
        plan = [] if mode == "cold" else (
            [("burst", 8, 300), ("soak", 4, 7200)] if mode == "burst"
            else [("warm", workers, 120), ("steady", workers, 900)])
        for p, spec in zip(row["phases"], plan, strict=True):
            check((p["name"], p["count"], p["seconds"]) == spec, "Phase drift")
            check(p["seconds"] <= p["elapsed"] < p["seconds"] + 60, "Duration drift")
            check(len(p["hist"]) == 6 and 0 < p["maximumMs"] <= 30000, "Invalid request data")
            check_mix(p, mix)
            samples = p["memory"]
            check(len(samples) >= p["seconds"] and samples[0][0] < 1000 and
                  samples[-1][0] >= (p["seconds"] - 1) * 1000, "Incomplete memory samples")
            check(all(0 <= t and 0 < ws <= p["peakBytes"] <= row["peakBytes"] and heap > 0
                      for t, ws, heap in samples), "Memory drift")
            check(all(0 < b[0] - a[0] < 2500 for a, b in zip(samples, samples[1:])), "Unordered memory")
        return row

    cold = [process("cold", 1, i) for i in range(10)]
    check(all(0 < r[k] < 30000 for r in cold for k in ("startupMs", "compileMs", "coldMs")),
          "Invalid cold measurement")
    result = dict(cold={k: round(median(r[k] for r in cold), 3)
                        for k in ("startupMs", "compileMs", "coldMs")}, steady={})
    for mode in ("typed", "validation"):
        for workers in (1, 2, 4):
            rows = [process(mode, workers, i) for i in range(10) if f"{mode}-{workers}-{i}" in records]
            check(len(rows) >= 3, "Missing steady run")
            check(all(f"{mode}-{workers}-{i}" in records for i in range(len(rows))), "Run gap")
            stat = score([r["phases"][1] for r in rows], mode == "typed", True)
            stat["runs"] = len(rows)
            result["steady"][f"{mode}-{workers}"] = stat
    burst, soak = process("burst", 8, 0)["phases"]
    check(set(records) == expected, "Unexpected process")
    result["burst"] = score([burst], True, False)
    result["soak"] = score([soak], True, False)
    first, last = [median(ws for t, ws, heap in soak["memory"] if start <= t < start + 900000)
                   for start in (0, 6300000)]
    result["workingSetMiB"] = dict(first=round(first / MIB, 3), last=round(last / MIB, 3),
                                   growth=round((last - first) / MIB, 3))
    result["probes"] = probes
    result["localPass"] = (not any(s["misses"] for s in result["steady"].values())
                           and last - first <= 32 * MIB and soak["peakBytes"] <= 512 * MIB)
    return result


def shared(records, baseline):
    check(set(records) == {"manifest", *(f"shared-{i}" for i in range(4))}, "Shared run inventory")
    check(records["manifest"]["hashes"] == baseline["manifest"]["hashes"], "Shared binary drift")
    mix = [i for i, count in enumerate((60, 2, 2, 1, 25)) for _ in range(count)]
    random.Random(349).shuffle(mix)
    check(mix == records["manifest"]["mix"], "Shared mix drift")
    groups = {"default": [], "enabled": []}
    for i, enabled in enumerate((False, True, True, False)):
        row = records[f"shared-{i}"]
        check(row["enabled"] is enabled and row["probes"] == 4, "Shared control drift")
        for field in ("mask", "runtime", "serverGc", "workers", "names", "mode", "os"):
            check(row[field] == baseline["typed-2-0"][field], "Shared workload drift")
        for phase, name, seconds in zip(row["phases"], ("warm", "steady"), (120, 900), strict=True):
            check(phase["name"] == name and phase["count"] == 2 and phase["seconds"] == seconds
                  and seconds <= phase["elapsed"] < seconds + 60 and len(phase["memory"]) >= seconds
                  and 0 < phase["peakBytes"] <= row["peakBytes"] < 1024 * MIB, "Shared phase drift")
            check_mix(phase, mix)
        groups["enabled" if enabled else "default"].append(row["phases"][1])
    return {key: score(phases, True, True, True) for key, phases in groups.items()}


def load(folder):
    return {p.stem: json.loads(p.read_bytes()) for p in sorted(folder.glob("*.json"))}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", nargs="?", type=Path)
    args = parser.parse_args()
    folder = args.folder or HERE / "observations"
    records = load(folder)
    summary = verify(records)
    summary["shared"] = shared(load(folder / "shared"), records)
    if not args.folder:
        check(summary == json.loads((HERE / "summary.json").read_bytes()), "Retained summary drift")
    print(json.dumps(summary, indent=2))
