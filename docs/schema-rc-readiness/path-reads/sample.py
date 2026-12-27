"""Sample managed thread time on the four-step client. Keep raw traces local."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
TOOLS = runpy.run_path(str(HERE.parent / "path-memory/measure.py"))


def trace(args, work):
    hashes, plan, host = TOOLS["build"](work, args, HERE / "Client.cs.txt")
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    for lane in ("scalar", "node"):
        TOOLS["verify"](host, "candidate")
        output = args.output.resolve() / (lane + ".nettrace")
        subprocess.run([str(args.profiler.resolve()), "collect", "--profile",
                        "dotnet-sampled-thread-time,dotnet-common", "--format", "Speedscope",
                        "--output", str(output), "--", "dotnet", str(host / "Memory.dll"),
                        str(plan), lane, "1", "4"], cwd=host, check=True, timeout=300)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("profiler", "control", "candidate", "output"):
        parser.add_argument(name, type=Path)
    args = parser.parse_args()
    args.output.mkdir(parents=True)
    with tempfile.TemporaryDirectory() as tmp:
        trace(args, Path(tmp))
