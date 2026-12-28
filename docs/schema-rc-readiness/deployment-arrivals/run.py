"""Exercise native typed reads at four scheduled requests per second."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent / "deployment-run"
RUN = runpy.run_path(str(BASE / "run.py"))
TOOLS = RUN["TOOLS"]
ORDER = (2, 4, 4, 2, 2, 4)


def client(source):
    text = (BASE / "Load.cs.txt").read_text(encoding="utf-8")
    row = next(line for line in text.splitlines() if "| 0.1 " in line)
    note = "Measure scheduled arrivals, dispatch and completion on a single shared timeline."
    changes = [
        (row, row + "\n//                      | Charles Korthout | 0.2   | 28-12-2026     | " + note.ljust(88) + " |"),
        ("long duration = seconds * Stopwatch.Frequency;", """int nextSlot = 0;
            var gate = new object();
            var samples = new long[seconds * 4][];"""),
        ("int pos = 37 * worker % 100;", "const long period = TimeSpan.TicksPerSecond / 4;"),
        ("""while (clock.ElapsedTicks < duration && !abort.IsCancellationRequested)
                    {
                        long tick = Stopwatch.GetTimestamp();
                        int index = mix[pos];
                        pos = (pos + 1) % 100;
                        Request(worker, index, typed);
                        double ms = Stopwatch.GetElapsedTime(tick).TotalMilliseconds;""",
         """while (!abort.IsCancellationRequested)
                    {
                        int slot;
                        long tick;
                        lock (gate)
                        {
                            if (nextSlot == samples.Length) break;
                            tick = clock.Elapsed.Ticks;
                            slot = nextSlot;
                            if (tick >= slot * period) nextSlot++;
                        }
                        if (tick < slot * period)
                        {
                            Thread.Sleep((int)Math.Max(1L, (slot * period - tick) / TimeSpan.TicksPerMillisecond));
                            continue;
                        }
                        int index = mix[slot % 100];
                        Request(worker, index, typed);
                        long done = clock.Elapsed.Ticks;
                        samples[slot] = [worker, index, tick, done];
                        double ms = (done - slot * period) / 10000.0;"""),
        ("elapsed, hist, memory, maximumMs", "elapsed, hist, memory, samples, maximumMs")
    ]
    for before, after in changes:
        if text.count(before) != 1:
            raise ValueError("Client drift: " + before)
        text = text.replace(before, after)
    source.write_text(text, encoding="utf-8")


def run(args, work):
    data = work / "inputs"
    RUN["generate"](data)
    original = json.loads((BASE / "observations/manifest.json").read_bytes())
    if json.loads((data / "manifest.json").read_bytes())["sha256"] != original["inputs"]:
        raise ValueError("Fixture drift")
    (data / "mix.json").write_text(json.dumps(original["mix"]), encoding="utf-8")
    source = work / "Arrivals.cs.txt"
    client(source)
    hashes, _, host = TOOLS["build"](work, args, source)
    if hashes["candidate"] != original["hashes"]:
        raise ValueError("Assembly drift")
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    out = args.output.resolve()
    out.mkdir(parents=True)
    metadata = dict(original, smoke=args.smoke, source=hashlib.sha256(source.read_bytes()).hexdigest(),
                    binary=hashlib.sha256((host / "Memory.dll").read_bytes()).hexdigest())
    (out / "manifest.json").write_text(json.dumps(metadata, indent=2), encoding="utf-8")
    for number, workers in enumerate(ORDER[:2] if args.smoke else ORDER):
        TOOLS["verify"](host, "candidate")
        if hashlib.sha256((host / "Memory.dll").read_bytes()).hexdigest() != metadata["binary"]:
            raise ValueError("Client drift")
        result = out / f"run-{number}.json"
        warm, steady = (2, 6) if args.smoke else (120, 900)
        print("Run", number, "workers", workers, flush=True)
        subprocess.run(["dotnet", str(host / "Memory.dll"), str(data), "typed", str(workers), str(warm),
                        str(steady), str(result)], cwd=host, check=True,
                       timeout=warm + steady + 120, env=dict(os.environ, DOTNET_PROCESSOR_COUNT="4"))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("control", "candidate", "output"):
        parser.add_argument(key, type=Path)
    parser.add_argument("--smoke", action="store_true")
    with tempfile.TemporaryDirectory() as tmp:
        run(parser.parse_args(), Path(tmp))
