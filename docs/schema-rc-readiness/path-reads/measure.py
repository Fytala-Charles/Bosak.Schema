"""Run or verify matched typed-read diagnostics with pinned package binaries."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import json
from pathlib import Path
import runpy
import shutil
from statistics import median
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
TOOLS = runpy.run_path(str(BASE / "path-memory/measure.py"))
CASES = [("scalar", 3), ("node", 3), ("scalar", 4), ("node", 4)]


def schedule():
    for i in range(4):
        for lane, steps in CASES[i:] + CASES[:i]:
            yield lane, steps, (-1 if i % 2 else 1)


def check(ok, message):
    if not ok:
        raise ValueError(message)


def summarize(report):
    baseline = json.loads((BASE / "path-latency/results.json").read_bytes())
    check(report["hashes"] == baseline["hashes"]["candidate"], "Candidate drift")
    inputs = {r["steps"]: r["xml"] for r in baseline["runs"] if r["enabled"]}
    rows = report["runs"]
    for row, (lane, steps, direction) in zip(rows, schedule(), strict=True):
        check((row["lane"], row["steps"], row["direction"]) == (lane, steps, direction),
              "Schedule drift")
        check(row["xml"] == inputs[steps] and len(row["samples"]) == 14, "Input drift")
        check(type(row["frequency"]) is int and row["frequency"] > 0, "Invalid clock")
        for start, sample in enumerate(row["samples"]):
            check(sample["values"] == [(start + j * direction) % 14 + 1 for j in range(14)],
                  "Unexpected read order")
            check(sample["cancelled"] is True, "Missing cancellation")
            for key in ("first", "again"):
                ticks = sample[key]
                check(len(ticks) == 14 and all(type(t) is int and t > 0 for t in ticks),
                      "Invalid read timing")
            nil = sample["nilTicks"]
            check(type(nil) is int and (nil > 0 if lane == "node" else nil == 0), "Invalid nil timing")
    for field in ("frequency", "runtime", "serverGc"):
        check(len({r[field] for r in rows}) == 1, "Environment drift")
    ms = 1000 / rows[0]["frequency"]
    for lane, steps in CASES:
        samples = [s for r in rows if (r["lane"], r["steps"]) == (lane, steps) for s in r["samples"]]
        totals = [median(sum(s[k]) for s in samples) * ms for k in ("first", "again")]
        singles = [median(t for s in samples for t in s[k]) * ms for k in ("first", "again")]
        nil_us = median(s["nilTicks"] for s in samples) * ms * 1000 / 1400
        print(lane, steps, len(samples), *(round(v, 3) for v in totals + singles + [nil_us]))


def measure(args, work):
    hashes, plan, host = TOOLS["build"](work, args, HERE / "Client.cs.txt")
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    rows = []
    for lane, steps, direction in schedule():
        TOOLS["verify"](host, "candidate")
        rows.append(json.loads(subprocess.check_output(
            ["dotnet", str(host / "Memory.dll"), str(plan), lane, str(direction), str(steps)],
            cwd=host, timeout=300)))
        print(len(rows), lane, steps, direction, flush=True)
    return dict(hashes=hashes["candidate"], runs=rows)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--control", type=Path)
    parser.add_argument("--candidate", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    if args.save or args.control or args.candidate:
        if not (args.save and args.control and args.candidate) or args.save.exists():
            parser.error("Provide both package folders and a fresh output filename")
        with tempfile.TemporaryDirectory() as tmp:
            report = measure(args, Path(tmp))
        summarize(report)
        with args.save.open("x", encoding="utf-8", newline="\n") as out:
            json.dump(report, out, indent=1)
            out.write("\n")
    else:
        summarize(json.loads((HERE / "results.json").read_bytes()))
