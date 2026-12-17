"""Audit timestamp coverage and derive per-call intervals before aggregation."""
import json
from pathlib import Path
from statistics import median
import sys


def require(ok, message):
    if not ok:
        raise ValueError(message)


def analyze(data):
    base = Path(__file__).resolve().parent.parent
    stages = list(json.loads((base / "price-stages/detailed.json").read_bytes())["intervals"]["first"])
    miss = stages[1:stages.index("Stored")]
    groups = {"read": stages[1:stages.index("ReadReturn")+1],
              "atomicValidation": stages[stages.index("Evidence"):stages.index("ValidateAtomic")+1],
              "storedAndDelivery": stages[stages.index("Stored"):],
              "missOnly": miss}
    expected = {(lane, seq, pos) for lane in ("scalar", "node")
                for seq in ("AABB", "BBAA", "ABAB", "BABA") for pos in range(1, 5)}
    results = {}
    require(len(data["pairs"]) == 4, "Pair inventory")
    for i, pair in enumerate(data["pairs"]):
        sequence = None
        for variant, sample in pair.items():
            rows = sample["rows"]
            identities = [(r["lane"], r["order"], r["position"]) for r in rows]
            require(set(identities) == expected and len(rows) == 32, "Workload drift")
            require(sequence is None or identities == sequence, "Unmatched order")
            sequence = identities
            require(sample["frequency"] > 0 and sample["runtime"] == pair["control"]["runtime"], "Clock or runtime")
            for r in rows:
                pos = r["position"] - 1
                first = r["order"].index(r["order"][pos]) == pos
                stamps = r["stamps"]
                start, end = r["start"], r["end"]
                require(end > start and r["allocated"] > 0, "Empty measurement")
                values = {"total": end-start}
                if variant == "timed":
                    require(set(stamps) == set(stages[:-1]), "Missing boundary")
                    last = start
                    for stage in stages:
                        stamp = end if stage == "Remainder" else stamps[stage]
                        if stage in miss and not first:
                            require(stamp == 0, "Unexpected miss")
                            stamp = last
                        require(last <= stamp <= end, "Out-of-order boundary " + stage)
                        values[stage] = stamp-last
                        last = stamp
                    require(sum(values[k] for k in stages) == end-start, "Interval mismatch")
                    for name, keys in groups.items():
                        values[name] = sum(values[k] for k in keys)
                else:
                    require(not stamps, "Instrumented control")
                ms = {k: v*1000/sample["frequency"] for k, v in values.items()}
                results.setdefault((variant, first, r["lane"], i), []).append(ms)

    def select(variant, first, lanes, pairs):
        return [r for lane in lanes for i in pairs for r in results[variant, first, lane, i]]

    overhead, times = {}, {}
    for first, label in [(True, "first"), (False, "repeat")]:
        for lane in ("both", "scalar", "node"):
            key = lane + "-" + label
            lanes = ("scalar", "node") if lane == "both" else (lane,)
            changes = []
            for i in range(4):
                plain, timed = [median(r["total"] for r in select(v, first, lanes, [i]))
                                for v in ("control", "timed")]
                changes.append(round(100*(timed/plain-1), 4))
            overhead[key] = dict(pairedPercent=changes, medianPercent=round(median(changes), 4))
            rows = select("timed", first, lanes, range(4))
            times[key] = {k: round(median(r[k] for r in rows), 6) for k in rows[0]}
            times[key]["control"] = round(median(r["total"] for r in select("control", first, lanes, range(4))), 6)
    return dict(overhead=overhead, medianMs=times)


if __name__ == "__main__":
    data = json.loads(Path(sys.argv[1]).read_bytes())
    summary = analyze(data)
    require(summary == data["summary"], "Summary drift")
    print(json.dumps(summary, indent=2))
