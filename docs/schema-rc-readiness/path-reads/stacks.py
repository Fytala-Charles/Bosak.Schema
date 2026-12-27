"""Summarize inclusive managed thread-time stacks in the diagnostic Read helper."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import hashlib
import json
import math
from pathlib import Path

METHODS = ("QuerySourceSession.Run", "QueryNodeFactsReader.Atomize",
           "QueryTypedContainerReader.ValidateStored", "System.Threading.Monitor.Enter_Slowpath")


def summarize(path):
    raw = path.read_bytes()
    data = json.loads(raw.decode("utf-8-sig"))
    frames = [f["name"].split("(")[0] for f in data["shared"]["frames"]]
    totals = dict.fromkeys(METHODS, 0.0)
    total = 0.0
    for profile in data["profiles"]:
        if profile["type"] != "evented" or profile["unit"] != "milliseconds":
            raise ValueError("Expected evented millisecond profiles")
        stack = []
        last = profile["startValue"]
        for event in profile["events"]:
            now = event["at"]
            dt = now - last
            last = now
            if dt < 0 or not math.isfinite(dt):
                raise ValueError("Invalid event time")
            if dt and any(f.startswith("Memory!Program") and "g__Read|" in f for f in stack):
                total += dt
                for name in METHODS:
                    if any(f.endswith(name) for f in stack):
                        totals[name] += dt
            index = event["frame"]
            if not 0 <= index < len(frames):
                raise ValueError("Invalid frame")
            if event["type"] == "O":
                stack.append(frames[index])
            elif event["type"] != "C" or not stack or stack.pop() != frames[index]:
                raise ValueError("Mismatched event")
        if stack:
            raise ValueError("Incomplete stack")
    if total <= 0:
        raise ValueError("Missing Read helper")
    return dict(sha256=hashlib.sha256(raw).hexdigest(), readMs=total, inclusiveMs=totals,
                percent={k: round(100 * v / total, 2) for k, v in totals.items()})


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    result = {lane: summarize(args.folder / (lane + ".speedscope.json")) for lane in ("scalar", "node")}
    with args.output.open("x", encoding="utf-8") as file:
        json.dump(result, file, indent=2)
        file.write("\n")
    for lane, row in result.items():
        print(lane, row["percent"])
