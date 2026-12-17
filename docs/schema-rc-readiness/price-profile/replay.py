"""Reproduce the price read measurements and compare deterministic call counts."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import tempfile

root = Path(__file__).resolve().parent
parser = argparse.ArgumentParser()
parser.add_argument("core", type=Path)
parser.add_argument("--cache", type=Path)
parser.add_argument("--output", type=Path)
args = parser.parse_args()


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def read(path):
    return json.loads(path.read_bytes())


plan_file = root.parent / "price-beta12/plan.json"
require(sha(plan_file.read_bytes().replace(b"\r\n", b"\n")) ==
        "e3e569fc67dd67a224adc1fab1163cd1f91f15d3bfa374bdc58a51455bd4b62a", "Plan drift")
plan = read(plan_file)
receipt = read(root.parent / "BETA12-PUBLICATION.json")
example = subprocess.check_output(["git", "-C", str(args.core.resolve()), "show",
                                   plan["core"] + ":integrations/Schema/Example/PriceExample.cs"])
require(sha(example) == plan["sourceSha256"], "Example drift")
with tempfile.TemporaryDirectory() as temp:
    work = Path(temp)
    source = work / "PriceExample.cs"
    source.write_bytes(example)
    cache = args.cache.resolve() if args.cache else work / "cache"
    feed = str(cache) if args.cache else "https://api.nuget.org/v3/index.json"
    subprocess.run(["dotnet", "build", str(root / "ProfilePrice.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/ProfilePrice/release"
    binary = out / "ProfilePrice.dll"
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Signed payload drift")
    samples = []
    baseline = read(root / "results.json")
    for i in range(3):
        path = work / f"signed{i}.json"
        subprocess.run(["dotnet", str(binary), str(plan_file), "signed", str(path)], check=True, timeout=90)
        result = read(path)
        keys = ("lane", "action", "n")
        require([[row[k] for k in keys] for row in result["rows"]] ==
                [[row[k] for k in keys] for row in baseline["signed"][0]["rows"]], "Measurement inventory drift")
        samples.append(result)
    subprocess.run([sys.executable, "-B", str(root / "count.py"), str(args.core.resolve()),
                    str(binary), str(work / "counted")], check=True, timeout=360)
    counted = read(work / "counted/counts0.json")
    require(counted["rows"] == baseline["counterBuild"]["rows"], "Method count drift")
    if args.output:
        with args.output.open("x", encoding="utf-8") as stream:
            json.dump(dict(signed=samples, counterBuild=counted), stream, indent=2)
    print("Signed operations completed and both counter runs reproduced the recorded method counts.")
