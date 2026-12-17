"""Repeat the original price revocation scenarios on the scan candidate."""
from pathlib import Path
import argparse
import hashlib
import json
import runpy
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
REVIEW = runpy.run_path(str(HERE / "replay.py"))
BASE = REVIEW["BASE"]
PRICE = BASE / "price-revocation"
digest, check = REVIEW["digest"], REVIEW["check"]


def read(path):
    return json.loads(path.read_bytes())


def run(folder, core, cache):
    tree = REVIEW["ROOT"]
    source = digest(tree / REVIEW["FILE"], True)
    check(source == REVIEW["SCAN"], "Source drift")
    plan = BASE / "price-beta12/plan.json"
    pin = read(plan)
    example = folder / "PriceExample.cs"
    example.write_bytes(subprocess.check_output(["git", "-C", str(core), "show",
        pin["core"] + ":integrations/Schema/Example/PriceExample.cs"]))
    check(digest(example) == pin["sourceSha256"], "Example drift")
    subprocess.run(["dotnet", "build", str(PRICE / "RevokePrice.csproj"), "-c", "Release",
                    "--artifacts-path", str(folder / "build"), "-p:PriceSource=" + str(example),
                    "-p:RestorePackagesPath=" + str(cache), "--source", str(cache), "-v:q"], check=True, timeout=300)
    out = folder / "build/bin/RevokePrice/release"
    dlls = {p.name: digest(p) for p in out.glob("Bosak.*.dll")}
    check(len(dlls) == 10 and all(REVIEW["PIN"]["signedReplay"]["binaries"][k] == v for k, v in dlls.items()), "Payload drift")
    schema = out / "Bosak.Schema.dll"
    shutil.copyfile(tree / "src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll", schema)
    binary = out / "RevokePrice.dll"
    subprocess.run(["dotnet", str(binary), str(plan), "signed", str(folder / "control.json")], check=True, timeout=150)
    subprocess.run([sys.executable, "-B", str(PRICE / "inject.py"), str(core), str(binary),
                    str(folder / "wrapped")], check=True, timeout=360)
    return dict(source=source, binary=digest(schema), control=read(folder / "control.json")["rows"],
                injected=read(folder / "wrapped/counts0.json")["rows"])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    parser.add_argument("--core", type=Path)
    parser.add_argument("--cache", type=Path)
    args = parser.parse_args()
    if args.save:
        if not args.cache or not args.core or args.save.exists():
            parser.error("Provide --cache, --core and a new output file")
        with tempfile.TemporaryDirectory() as work:
            result = run(Path(work), args.core.resolve(), args.cache.resolve())
    else:
        result = read(HERE / "revocation.json")
    original = read(PRICE / "results.json")
    check(result["source"] == REVIEW["SCAN"], "Source drift")
    check(result["control"] == original["signed"]["rows"], "Unwrapped behavior changed")
    check(result["injected"] == original["wrapped"]["rows"], "Revocation behavior changed")
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(result, f, separators=(",", ":"))
            f.write("\n")
    print("Matched 8 clean controls, 8 wrapped controls and 32 refusal and recovery cases.")
