"""Generate and validate the fixed comparison inputs using the reviewed native assemblies."""
import argparse
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

from fixtures import generate

HERE = Path(__file__).resolve().parent
tools = runpy.run_path(str(HERE.parent / "path-memory/measure.py"))


def run(args, work):
    folder = work / "inputs"
    generate(folder)
    hashes, _, host = tools["build"](work, args, HERE / "Client.cs.txt")
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    tools["verify"](host, "candidate")
    subprocess.run(["dotnet", str(host / "Memory.dll"), str(folder)], cwd=host, check=True, timeout=180)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("control", type=Path)
    parser.add_argument("candidate", type=Path)
    with tempfile.TemporaryDirectory() as tmp:
        run(parser.parse_args(), Path(tmp))
