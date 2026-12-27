"""Check process-wide monitor contention during the same measured read batches."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
TOOLS = runpy.run_path(str(HERE.parent / "path-memory/measure.py"))


def run(args, work):
    text = (HERE / "Client.cs.txt").read_text(encoding="utf-8")
    marker = "//                      | Charles Korthout | 0.1"
    end = text.index("\n", text.index(marker))
    text = (text[:end] + "\n//                      | Charles Korthout | 0.2   | 27-12-2026     | "
            + "Observe process-wide monitor contention in a temporary build.".ljust(88) + " |" + text[end:])
    for before, after in [
        ("    var samples =", "    long initial = Monitor.LockContentionCount;\n    var samples ="),
        ("    Console.WriteLine", "    long final = Monitor.LockContentionCount;\n    Console.WriteLine"),
        ("lane, steps, direction, xml, samples,", "initial, final, lane, steps, direction, xml, samples,")
    ]:
        if text.count(before) != 1:
            raise ValueError("Client drift")
        text = text.replace(before, after)
    source = work / "Counter.cs.txt"
    source.write_text(text, encoding="utf-8")
    hashes, plan, host = TOOLS["build"](work, args, source)
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    rows = []
    for lane, direction in (("scalar", 1), ("node", 1), ("node", -1), ("scalar", -1)):
        TOOLS["verify"](host, "candidate")
        row = json.loads(subprocess.check_output(
            ["dotnet", str(host / "Memory.dll"), str(plan), lane, str(direction), "4"],
            cwd=host, timeout=300))
        if (row["lane"], row["steps"], row["direction"]) != (lane, 4, direction) or not (
                0 <= row["initial"] <= row["final"] and len(row["samples"]) == 14 and
                all(s["cancelled"] for s in row["samples"])):
            raise ValueError("Counter workload drift")
        rows.append({k: row[k] for k in ("lane", "direction", "initial", "final", "runtime")})
        print(rows[-1], flush=True)
    return dict(clientSha256=hashlib.sha256(source.read_bytes()).hexdigest(),
                hashes=hashes["candidate"], counters=rows)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("control", "candidate", "output"):
        parser.add_argument(name, type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        report = run(args, Path(tmp))
    with args.output.open("x", encoding="utf-8") as file:
        json.dump(report, file, indent=2)
        file.write("\n")
