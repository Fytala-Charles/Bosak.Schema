"""Compare the default and enabled session on the common subset, without fourth-index requests."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import random
import re
import shutil
import subprocess
import tempfile

from run import HERE, TOOLS, generate


def compare(args, work):
    data = work / "inputs"
    generate(data)
    cases = json.loads((data / "manifest.json").read_bytes())["cases"]
    mix = [i for i, row in enumerate(cases) for _ in range(row["percent"]) if i != 5]
    random.Random(349).shuffle(mix)
    (data / "mix.json").write_text(json.dumps(mix), encoding="utf-8")
    text = (HERE / "Load.cs.txt").read_text(encoding="utf-8")
    marker = list(re.finditer(r"// +\| Charles Korthout +\| 0\.1 +\|.*", text))[-1]
    note = "Compare both settings on the shared three-step subset in a temporary build."
    text = text[:marker.end()] + "\n//                      | Charles Korthout | 0.2   | 27-12-2026     | " + note.ljust(88) + " |" + text[marker.end():]
    for old, new in (("SetValue(options, true)", "SetValue(options, bool.Parse(args[6]))"),
                     ("inputs[5]", "inputs[4]"), ("paths[1][0]", "paths[0][0]"), ("% 100", "% mix.Length")):
        if text.count(old) != (2 if old in ("% 100", "paths[1][0]") else 1):
            raise ValueError("Client drift")
        text = text.replace(old, new)
    source = work / "Shared.cs.txt"
    source.write_text(text, encoding="utf-8")
    hashes, _, host = TOOLS["build"](work, args, source)
    for name in hashes["candidate"]:
        shutil.copyfile(args.candidate / name, host / name)
    out = args.output.resolve()
    out.mkdir(parents=True)
    identity = dict(source=hashlib.sha256(source.read_bytes()).hexdigest(),
                    binary=hashlib.sha256((host / "Memory.dll").read_bytes()).hexdigest(),
                    hashes=hashes["candidate"], mix=mix)
    (out / "manifest.json").write_text(json.dumps(identity), encoding="utf-8")
    for index, enabled in enumerate((False, True, True, False)):
        TOOLS["verify"](host, "candidate")
        result = out / f"shared-{index}.json"
        subprocess.run(["dotnet", str(host / "Memory.dll"), str(data), "typed", "2", "120",
                        "900", str(result), str(enabled)], cwd=host, check=True, timeout=1140,
                       env=dict(os.environ, DOTNET_PROCESSOR_COUNT="4"))
        row = json.loads(result.read_bytes())
        row["enabled"] = enabled
        result.write_text(json.dumps(row, separators=(",", ":")), encoding="utf-8")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("control", "candidate", "output"):
        parser.add_argument(key, type=Path)
    with tempfile.TemporaryDirectory() as tmp:
        compare(parser.parse_args(), Path(tmp))
