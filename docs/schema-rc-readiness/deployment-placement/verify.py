"""Reconstruct every latency histogram and report CPU observations by placement."""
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


def stats(samples):
    if not samples:
        return {"n": 0}
    out = {"n": len(samples)}
    for label, series in [
        ("wall", [s[1] for s in samples]),
        ("cpu", [s[2] for s in samples]),
        ("gap", [s[1] - s[2] for s in samples]),
    ]:
        series.sort()
        for pct in (50, 95):
            out[label + str(pct)] = round(series[(pct * len(series) + 99) // 100 - 1] / 10000, 3)
    return out


def verify_run(row, mask, mix):
    check(row["mode"] == "typed" and row["workers"] == 4 and row["mask"] == mask, "Wrong placement")
    check(row["names"] == [x + ".xml" for x in ORIGINAL["CLASSES"]], "Input order")
    check(row["probes"] == 8 and 0 < row["peakBytes"] < 1024 ** 3, "Safety or cancellation")
    for p, seconds, name in zip(row["phases"], (120, 900), ("warm", "steady"), strict=True):
        check((p["name"], p["count"], p["seconds"]) == (name, 4, seconds), "Wrong phase")
        check(seconds <= p["elapsed"] < seconds + 60 and len(p["samples"]) == 4, "Duration or workers")
        mem = p["memory"]
        check(len(mem) >= seconds and mem[0][0] < 1000 and mem[-1][0] >= (seconds - 1) * 1000
              and all(0 < ws <= p["peakBytes"] <= row["peakBytes"] and heap > 0 for t, ws, heap in mem)
              and all(0 < b[0] - a[0] <= 2500 for a, b in zip(mem, mem[1:])), "Memory samples")
        hist = [Counter() for _ in range(6)]
        maximum = 0
        for worker, requests in enumerate(p["samples"]):
            check(len(requests) > 0, "Empty worker")
            for j, (index, wall, cpu, start, end) in enumerate(requests):
                check(index == mix[(worker * 37 + j) % 100], "Request order")
                check(all(type(n) is int for n in (index, wall, cpu, start, end)) and
                      0 <= start < 64 and 0 <= end < 64 and mask & (1 << start) and mask & (1 << end),
                      "Unexpected processor")
                check(0 < wall <= 300000000 and cpu >= 0, "Invalid timing")
                ms = wall / 10000
                maximum = max(maximum, ms)
                bucket = math.ceil(ms * 1000) if ms <= 25 else min(35000, 25000 + math.ceil(ms - 25))
                hist[index][str(bucket)] += 1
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
    for mask, classes in ((15, [1, 1, 0, 0]), (3075, [1, 1, 1, 1])):
        selected = [meta["topology"][str(i)] for i in range(12) if mask & (1 << i)]
        check(len(set(c[0] for c in selected)) == 4 and [c[1] for c in selected] == classes, "Topology drift")
    out = {}
    for mask in sorted(set(ORDER)):
        phases = []
        for i, current in enumerate(ORDER):
            if current == mask:
                row = records[f"run-{i}"]
                check(all(row[k] == records["run-0"][k] for k in ("runtime", "os", "serverGc")), "Host drift")
                phases.append(verify_run(row, mask, meta["mix"]))
        data = score(phases, True, True)
        data["byRun"] = [score([p], True, False) for p in phases]
        data["diagnostics"] = {}
        for index, threshold in ((0, 250), (4, 1500), (5, 1500)):
            values = [s for p in phases for worker in p["samples"] for s in worker if s[0] == index]
            data["diagnostics"][ORIGINAL["CLASSES"][index]] = {
                "all": stats(values),
                "within": stats([s for s in values if s[1] <= threshold * 10000]),
                "over": stats([s for s in values if s[1] > threshold * 10000]),
                "changedEndpoint": sum(s[3] != s[4] for s in values),
            }
        out[str(mask)] = data
    return out


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", nargs="?", type=Path)
    args = parser.parse_args()
    result = verify(ORIGINAL["load"](args.folder or HERE / "observations"))
    if not args.folder:
        check(result == json.loads((HERE / "summary.json").read_bytes()), "Summary drift")
    print(json.dumps(result, indent=2))
