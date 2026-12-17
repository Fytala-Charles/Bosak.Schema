"""Summarize inclusive frame time from dotnet-trace Speedscope exports."""
from collections import Counter
import json
from pathlib import Path
import sys


def summarize(path):
    data = json.loads(path.read_bytes())
    names = [entry["name"] for entry in data["shared"]["frames"]]
    totals = Counter()
    for profile in data["profiles"]:
        if profile["unit"] != "milliseconds":
            raise ValueError("Expected milliseconds")
        stack = []
        previous = 0
        for event in profile["events"]:
            now = event["at"]
            if stack and stack[-1] == "CPU_TIME" and now > previous:
                totals["cpuMarked"] += now - previous
                for name in ("Monitor.Enter_Slowpath", "QueryNodeFactsReader.CheckFacts",
                             "QueryTypedContainerReader.Check", "QueryNodeFactsReader.CheckLive"):
                    if any(name + "(" in frame for frame in stack):
                        totals[name] += now - previous
            previous = now
            if event["type"] == "O":
                stack.append(names[event["frame"]])
            elif stack.pop() != names[event["frame"]]:
                raise ValueError("Unbalanced stack")
        if stack:
            raise ValueError("Incomplete stack")
    return {key: round(value, 3) for key, value in totals.items()}


if __name__ == "__main__":
    for filename in sys.argv[1:]:
        print(Path(filename).name, summarize(Path(filename)))
