"""Run a paired Windows CPU placement diagnostic against the original node workload."""
import argparse
import ctypes
import hashlib
import json
import os
from pathlib import Path
import runpy
import shutil
import struct
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent / "deployment-run"
RUN = runpy.run_path(str(BASE / "run.py"))
TOOLS = RUN["TOOLS"]
ORDER = (15, 3075, 3075, 15, 15, 3075)


def topology():
    query = ctypes.WinDLL("kernel32", use_last_error=True).GetSystemCpuSetInformation
    size = ctypes.c_ulong()
    query(None, 0, ctypes.byref(size), None, 0)
    data = ctypes.create_string_buffer(size.value)
    if not query(data, size, ctypes.byref(size), None, 0):
        raise ctypes.WinError(ctypes.get_last_error())
    offset = 0
    cpus = {}
    while offset < size.value:
        length, kind, _, group, number, core, _, _, efficiency = struct.unpack_from("<IIIH5B", data, offset)
        if length < 19 or offset + length > size.value:
            raise ValueError("Invalid CPU record")
        if kind == group == 0:
            cpus[str(number)] = [core, efficiency]
        offset += length
    for mask, expected in ((15, [1, 1, 0, 0]), (3075, [1, 1, 1, 1])):
        selected = [cpus[str(i)] for i in range(12) if mask & (1 << i)]
        if len({c[0] for c in selected}) != 4 or [c[1] for c in selected] != expected:
            raise ValueError("This host does not match the recorded topology")
    return cpus


def client(source):
    text = (BASE / "Load.cs.txt").read_text(encoding="utf-8")
    row = next(line for line in text.splitlines() if "| 0.1 " in line)
    note = "Record per-request worker CPU time and processor endpoints in the temporary client."
    changes = [
        (row, row + "\n//                      | Charles Korthout | 0.2   | 27-12-2026     | " + note.ljust(88) + " |"),
        ("proc.ProcessorAffinity = (nint)15;", """nint mask = int.Parse(args[6]);
    proc.ProcessorAffinity = mask;"""),
        ("proc.ProcessorAffinity != (nint)15", "proc.ProcessorAffinity != mask"),
        ("var peaks = new double[count];", """var peaks = new double[count];
            var samples = Enumerable.Range(0, count).Select(_ => new List<long[]>(3200)).ToArray();"""),
        ("long tick = Stopwatch.GetTimestamp();", """long cpu = WorkerTime.Now();
                        uint from = WorkerTime.GetCurrentProcessorNumber();
                        long tick = Stopwatch.GetTimestamp();"""),
        ("double ms = Stopwatch.GetElapsedTime(tick).TotalMilliseconds;", """long elapsedTicks = Stopwatch.GetElapsedTime(tick).Ticks;
                        uint to = WorkerTime.GetCurrentProcessorNumber();
                        long used = WorkerTime.Now() - cpu;
                        double ms = elapsedTicks / 10000.0;
                        samples[worker].Add([index, elapsedTicks, used, from, to]);"""),
        ("elapsed, hist, memory, maximumMs", "elapsed, hist, memory, samples, maximumMs")
    ]
    for before, after in changes:
        if text.count(before) != 1:
            raise ValueError("Client drift: " + before)
        text = text.replace(before, after)
    text += """
file static class WorkerTime
{
    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    internal static extern uint GetCurrentProcessorNumber();

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern nint GetCurrentThread();

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetThreadTimes(nint thread, out long creation, out long exit,
        out long kernel, out long user);

    internal static long Now()
    {
        if (!GetThreadTimes(GetCurrentThread(), out _, out _, out long kernel, out long user))
            throw new System.ComponentModel.Win32Exception();
        return kernel + user;
    }
}
"""
    source.write_text(text, encoding="utf-8")


def run(args, work):
    data = work / "inputs"
    RUN["generate"](data)
    original = json.loads((BASE / "observations/manifest.json").read_bytes())
    if json.loads((data / "manifest.json").read_bytes())["sha256"] != original["inputs"]:
        raise ValueError("Fixture drift")
    (data / "mix.json").write_text(json.dumps(original["mix"]), encoding="utf-8")
    source = work / "Placement.cs.txt"
    client(source)
    hashes, _, host = TOOLS["build"](work, args, source)
    if hashes["candidate"] != original["hashes"]:
        raise ValueError("Assembly drift")
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    out = args.output.resolve()
    out.mkdir(parents=True)
    metadata = dict(original, topology=topology(), smoke=args.smoke,
                    source=hashlib.sha256(source.read_bytes()).hexdigest(),
                    binary=hashlib.sha256((host / "Memory.dll").read_bytes()).hexdigest())
    (out / "manifest.json").write_text(json.dumps(metadata, indent=2), encoding="utf-8")
    for number, mask in enumerate(ORDER[:2] if args.smoke else ORDER):
        TOOLS["verify"](host, "candidate")
        if topology() != metadata["topology"] or hashlib.sha256((host / "Memory.dll").read_bytes()).hexdigest() != metadata["binary"]:
            raise ValueError("Topology or client drift")
        result = out / f"run-{number}.json"
        warm, steady = (2, 6) if args.smoke else (120, 900)
        print("Run", number, "mask", mask, flush=True)
        subprocess.run(["dotnet", str(host / "Memory.dll"), str(data), "typed", "4", str(warm),
                        str(steady), str(result), str(mask)], cwd=host, check=True,
                       timeout=warm + steady + 120, env=dict(os.environ, DOTNET_PROCESSOR_COUNT="4"))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("control", "candidate", "output"):
        parser.add_argument(key, type=Path)
    parser.add_argument("--smoke", action="store_true")
    with tempfile.TemporaryDirectory() as tmp:
        run(parser.parse_args(), Path(tmp))
