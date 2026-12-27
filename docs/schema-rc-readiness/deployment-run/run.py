"""Run the closed-loop node diagnostic against the reviewed package in a fresh directory."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import random
import runpy
import shutil
import subprocess
import sys
import tempfile
import time

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
TOOLS = runpy.run_path(str(BASE / "path-memory/measure.py"))
generate = runpy.run_path(str(BASE / "deployment-profile/fixtures.py"))["generate"]
NAMES = ["price-valid", "price-lexical", "price-missingCurrency", "price-child", "depth-3", "depth-4"]


def run(args, work):
    data = work / "inputs"
    generate(data)
    cases = json.loads((data / "manifest.json").read_bytes())["cases"]
    if [r["file"] for r in cases[:6]] != [x + ".xml" for x in NAMES]:
        raise ValueError("Unexpected input order")
    mix = [i for i, row in enumerate(cases) for _ in range(row["percent"])]
    random.Random(349).shuffle(mix)
    (data / "mix.json").write_text(json.dumps(mix), encoding="utf-8")
    hashes, _, host = TOOLS["build"](work, args, HERE / "Load.cs.txt")
    for file in hashes["candidate"]:
        shutil.copyfile(args.candidate / file, host / file)
    out = args.output.resolve()
    out.mkdir(parents=True)
    metadata = dict(mix=mix, hashes=hashes["candidate"], smoke=args.smoke,
                    source=hashlib.sha256((HERE / "Load.cs.txt").read_bytes()).hexdigest(),
                    binary=hashlib.sha256((host / "Memory.dll").read_bytes()).hexdigest(),
                    inputs=json.loads((data / "manifest.json").read_bytes())["sha256"])
    (out / "manifest.json").write_text(json.dumps(metadata, indent=2), encoding="utf-8")

    def launch(mode, workers, index, warm, duration):
        TOOLS["verify"](host, "candidate")
        if hashlib.sha256((host / "Memory.dll").read_bytes()).hexdigest() != metadata["binary"]:
            raise ValueError("Client drift")
        name = f"{mode}-{workers}-{index}"
        result = out / (name + ".json")
        command = ["dotnet", str(host / "Memory.dll"), str(data), mode, str(workers),
                   str(warm), str(duration), str(result)]
        print("Starting", name, warm, duration, flush=True)
        start = time.monotonic()
        with (out / (name + ".log")).open("wb") as log:
            child = subprocess.Popen(command, cwd=host, stdout=log, stderr=subprocess.STDOUT,
                                     env=dict(os.environ, DOTNET_PROCESSOR_COUNT="4"))
            try:
                while not log.tell() and child.poll() is None and time.monotonic() - start < 30:
                    time.sleep(.002)
                ready = (time.monotonic() - start) * 1000
                code = child.wait(timeout=warm + duration + 120)
            finally:
                if child.poll() is None:
                    child.kill()
                    child.wait()
        if code:
            print((out / (name + ".log")).read_text()[-1800:])
            raise ValueError("Diagnostic failed: " + name)
        row = json.loads(result.read_bytes())
        row["startupMs"] = ready
        result.write_text(json.dumps(row, separators=(",", ":")), encoding="utf-8")
        counts = [sum(h.values()) for h in row["phases"][-1]["hist"]] if row["phases"] else []
        print("Completed", name, counts, row["peakBytes"], flush=True)
        return counts

    for i in range(1 if args.smoke else 10):
        launch("cold", 1, i, 0, 0)
    for mode in ("typed", "validation"):
        for workers in (1, 2, 4):
            totals = [0] * 6
            rounds = 1 if args.smoke else 3
            for i in range(rounds):
                counts = launch(mode, workers, i, 2 if args.smoke else 120, 6 if args.smoke else 900)
                totals = [a + b for a, b in zip(totals, counts)]
            required = [0, 4, 5] if mode == "typed" else list(range(6))
            for extra in range(3, 10):
                if args.smoke or min(totals[j] for j in required) >= 1000:
                    break
                counts = launch(mode, workers, extra, 120, 900)
                totals = [a + b for a, b in zip(totals, counts)]
    launch("burst", 8, 0, 4 if args.smoke else 300, 6 if args.smoke else 7200)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("control", "candidate", "output"):
        parser.add_argument(key, type=Path)
    parser.add_argument("--smoke", action="store_true")
    with tempfile.TemporaryDirectory() as tmp:
        run(parser.parse_args(), Path(tmp))
