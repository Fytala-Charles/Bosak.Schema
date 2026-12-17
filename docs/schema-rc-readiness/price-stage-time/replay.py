"""Measure first-read stages with a matched uninstrumented control."""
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
parser.add_argument("--reverse", action="store_true", help="Start with the timed build")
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
    subprocess.run(["dotnet", "build", str(root / "TimePrice.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/TimePrice/release"
    binary = out / "TimePrice.dll"
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Signed payload drift")
    prior = read(root.parent / "price-first-read/results.json")
    require(dlls == prior["assemblies"] and plan["core"] == prior["core"], "Prior identity drift")
    variants = ("control", "timed")
    runtime = "Bosak.XPath.Runtime.dll"
    hashes = {}
    for variant in variants:
        subprocess.run([sys.executable, "-B", str(root / "build.py"), str(args.core.resolve()),
                        str(binary), str(work / variant), variant], check=True, timeout=300)
        folder = work / variant / "run"
        for file in out.iterdir():
            if file.is_file() and file.name != runtime:
                require(file.read_bytes() == (folder / file.name).read_bytes(), "Consumer payload drift")
        hashes[variant] = sha((folder / runtime).read_bytes())
    require(hashes["control"] != hashes["timed"], "Identical runtimes")
    pairs = []
    for i in range(4):
        pair = {}
        for variant in (variants if i % 2 == int(args.reverse) else variants[::-1]):
            path = work / f"{variant}{i}.json"
            subprocess.run(["dotnet", str(work / variant / "run" / binary.name), str(plan_file),
                            str(i), str(path), variant], check=True, timeout=120)
            pair[variant] = read(path)
        pairs.append(pair)
        print(f"Matched pair {i+1} completed", flush=True)
    data = dict(core=plan["core"], assemblies=dlls, runtimeHashes=hashes, pairs=pairs)
    from summarize import analyze
    data["summary"] = analyze(data)
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(data, stream, indent=2)
            stream.write("\n")
    print(data["summary"]["overhead"])
