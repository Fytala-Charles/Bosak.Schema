"""Repeat the same balanced comparison with tiered compilation enabled."""
from pathlib import Path
import argparse
import json
import os
import runpy
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
C = runpy.run_path(str(HERE / "compare.py"))


def invoke(folder, dll, *args):
    return json.loads(subprocess.check_output(["dotnet", str(folder / dll), *args], cwd=folder,
                      env=dict(os.environ, DOTNET_TieredCompilation="1"), timeout=180))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    parser.add_argument("--core", type=Path)
    parser.add_argument("--cache", type=Path)
    args = parser.parse_args()
    if args.save:
        if not args.core or not args.cache or args.save.exists():
            parser.error("Provide --core, --cache and a new report path")
        with tempfile.TemporaryDirectory() as tmp:
            work = Path(tmp)
            hashes = C["build"](args.core.resolve(), work)
            C["measure"].__globals__["invoke"] = invoke
            result = C["measure"](work, args.cache.resolve(), hashes)
            result["tiered"] = C["digest"](Path(__file__), True)
    else:
        result = json.loads((HERE / "tiered.json").read_bytes())
    C["check"](result["tiered"] == C["digest"](Path(__file__), True), "Tiered runner")
    C["verify"](result)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(result, f, separators=(",", ":"))
            f.write("\n")
