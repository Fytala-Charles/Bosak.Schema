"""Verify the scheduled arrival timeline and score queue-inclusive latency."""
import argparse
from collections import Counter
import hashlib
import json
import math
from pathlib import Path
import runpy
import tempfile

TOOLS = runpy.run_path(str(Path(__file__).with_name("run.py")))
HERE, BASE, ORDER = (TOOLS[key] for key in ("HERE", "BASE", "ORDER"))
ORIGINAL = runpy.run_path(str(BASE / "verify.py"))
check, score = ORIGINAL["check"], ORIGINAL["score"]


PERIOD = 2_500_000  # 250 ms in 100 ns units


def stats(values):
    values.sort()
    n = len(values)
    return {f"p{q}": round(values[(n * q + 99) // 100 - 1] / 10000, 4)
            if q != 99 or n >= 1000 else None for q in (50, 95, 99)}


def verify_run(row, workers, mix):
    check(row["mode"] == "typed" and row["workers"] == workers and row["mask"] == 15, "Wrong placement")
    check(row["names"] == [x + ".xml" for x in ORIGINAL["CLASSES"]], "Input order")
    check(row["probes"] == workers * 2 and 0 < row["peakBytes"] < 1024 ** 3, "Safety or cancellation")
    for p, seconds, name in zip(row["phases"], (120, 900), ("warm", "steady"), strict=True):
        check((p["name"], p["count"], p["seconds"]) == (name, workers, seconds), "Wrong phase")
        check(seconds - .25 <= p["elapsed"] < seconds + 60 and len(p["samples"]) == seconds * 4,
              "Duration or arrivals")
        mem = p["memory"]
        check(len(mem) >= seconds and mem[0][0] < 1000 and mem[-1][0] >= (seconds - 1) * 1000
              and all(0 < ws <= p["peakBytes"] <= row["peakBytes"] and heap > 0 for t, ws, heap in mem)
              and all(0 < b[0] - a[0] <= 2500 for a, b in zip(mem, mem[1:])), "Memory samples")
        hist = [Counter() for _ in range(6)]
        maximum = 0
        last = 0
        available = [0] * workers
        for slot, sample in enumerate(p["samples"]):
            worker, index, tick, done = sample
            check(all(type(n) is int for n in sample) and 0 <= worker < workers, "Invalid worker or ticks")
            check(index == mix[slot % 100], "Request order")
            check(max(slot * PERIOD, last, available[worker]) <= tick < done <= round(p["elapsed"] * 1e7),
                  "Invalid timeline")
            last = tick
            available[worker] = done
            ms = (done - slot * PERIOD) / 10000
            check(ms <= 30000, "Deadline exceeded")
            maximum = max(maximum, ms)
            bucket = math.ceil(ms * 1000) if ms <= 25 else min(35000, 25000 + math.ceil(ms - 25))
            hist[index][str(bucket)] += 1
        check(all(available), "Unused worker")
        check(maximum == p["maximumMs"] and list(map(dict, hist)) == p["hist"], "Histogram drift")
    return row["phases"][1]


def verify(records):
    meta = records["manifest"]
    original = json.loads((BASE / "observations/manifest.json").read_bytes())
    check(not meta["smoke"] and len(records) == 7, "Incomplete experiment")
    for key in ("inputs", "hashes", "mix"):
        check(meta[key] == original[key], "Input or package drift")
    with tempfile.TemporaryDirectory() as tmp:
        path = Path(tmp) / "Client.cs.txt"
        TOOLS["client"](path)
        lf = path.read_bytes().replace(b"\r\n", b"\n")
        check(meta["source"] in {hashlib.sha256(b).hexdigest() for b in (lf, lf.replace(b"\n", b"\r\n"))},
              "Client drift")
    out = {}
    for workers in sorted(set(ORDER)):
        phases = []
        for i, current in enumerate(ORDER):
            if current == workers:
                row = records[f"run-{i}"]
                check(all(row[k] == records["run-0"][k] for k in ("runtime", "os", "serverGc")), "Host drift")
                phases.append(verify_run(row, workers, meta["mix"]))
        data = score(phases, True, True)
        data["byRun"] = [score([p], True, False) for p in phases]
        for index, name in enumerate(ORIGINAL["CLASSES"]):
            times = [(start - slot * PERIOD, done - start) for p in phases
                     for slot, (_, kind, start, done) in enumerate(p["samples"]) if kind == index]
            data["classes"][name]["queueMs"] = stats([q for q, _ in times])
            data["classes"][name]["serviceMs"] = stats([service for _, service in times])
        price = Counter()
        for phase in phases:
            busy = Counter()
            for _, _, begin, end in phase["samples"]:
                busy.update(range(math.ceil(begin / PERIOD), math.ceil(end / PERIOD)))
            for slot, (worker, kind, start, done) in enumerate(phase["samples"]):
                due = slot * PERIOD
                if kind == 0 and done - due > PERIOD:
                    price["over250"] += 1
                    if busy[slot] == workers and start > due:
                        price["allBusyAtArrival"] += 1
                    if done - start > PERIOD:
                        price["serviceOver250"] += 1
        data["latePrices"] = {key: price[key] for key in ("over250", "allBusyAtArrival", "serviceOver250")}
        out[str(workers)] = data
    return out


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", nargs="?", type=Path)
    args = parser.parse_args()
    result = verify(ORIGINAL["load"](args.folder or HERE / "observations"))
    if not args.folder:
        check(result == json.loads((HERE / "summary.json").read_bytes()), "Summary drift")
    print(json.dumps(result, indent=2))
