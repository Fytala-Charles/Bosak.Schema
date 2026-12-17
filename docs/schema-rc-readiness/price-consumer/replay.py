"""Compare local price bindings and selective native reads on verified signed assemblies."""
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
    subprocess.run(["dotnet", "build", str(root / "ConsumerReads.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/ConsumerReads/release"
    binary = out / "ConsumerReads.dll"
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Signed payload drift")
    baseline = read(root / "results.json")
    require(baseline["assemblies"] == dlls and baseline["planSha256"] == sha(plan_file.read_bytes().replace(b"\r\n", b"\n")),
            "Evidence drift")
    samples = []
    for index, order in enumerate(("original", "changed", "original", "changed")):
        path = work / f"sample{index}.json"
        subprocess.run(["dotnet", str(binary), str(plan_file), order, str(path)], check=True, timeout=120)
        sample = read(path)
        expected = baseline["samples"][index]
        require(sample["checks"] == expected["checks"], "Output or refusal drift")
        for field in ("lane", "variant", "count", "nativeReads"):
            require([v[field] for v in sample["timings"]] == [v[field] for v in expected["timings"]],
                    "Measurement inventory drift: " + field)
        samples.append(sample)
        print(f"Process {index + 1} verified", flush=True)
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(dict(planSha256=baseline["planSha256"], assemblies=dlls, samples=samples), stream, indent=2)
            stream.write("\n")
