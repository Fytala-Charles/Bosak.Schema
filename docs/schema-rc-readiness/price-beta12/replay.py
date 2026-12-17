"""Rebuild the public example from pinned Git blobs and check signed package behavior."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import tempfile

root = Path(__file__).resolve().parent
parser = argparse.ArgumentParser()
parser.add_argument("core", type=Path, help="Local public Bosak Core repository")
parser.add_argument("--cache", type=Path, help="Existing NuGet cache for offline replay")
parser.add_argument("--output", type=Path, help="Save new timings to a new file")
args = parser.parse_args()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def read(path):
    return json.loads(path.read_bytes())


def original(name, key):
    blob = subprocess.check_output(["git", "-C", str(args.core.resolve()), "show",
                                    plan["core"] + ":integrations/Schema/" + name])
    require(sha(blob) == plan[key], "Unexpected Core input: " + name)
    return blob


plan_file = root / "plan.json"
plan_hash = sha(plan_file.read_bytes().replace(b"\r\n", b"\n"))
require(plan_hash == "e3e569fc67dd67a224adc1fab1163cd1f91f15d3bfa374bdc58a51455bd4b62a", "Plan drift")
plan = read(plan_file)
published = read(root.parent / "BETA12-PUBLICATION.json")
require(plan["package"] == published["registryPackageSha256"], "Package drift")
example = original("Example/PriceExample.cs", "sourceSha256")
tests = original("Tests/OpenSchemaIntegrationTests.cs", "testsSha256")
for case in plan["cases"]:
    require(case["xml"].encode() in tests, "Case missing from integration tests")

with tempfile.TemporaryDirectory() as folder:
    work = Path(folder)
    source = work / "PriceExample.cs"
    source.write_bytes(example)
    cache = args.cache.resolve() if args.cache else work / "packages"
    feed = str(cache) if args.cache else "https://api.nuget.org/v3/index.json"
    subprocess.run(["dotnet", "build", str(root / "PriceReview.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/PriceReview/release"
    pins = {"bosak.schema": (published["version"], plan["package"])}
    pins.update({entry["id"].lower(): (entry["version"], entry["archiveSha256"]) for entry in published["core"]})
    for name, (version, digest) in pins.items():
        archive = cache / name / version / f"{name}.{version}.nupkg"
        require(sha(archive.read_bytes()) == digest, "Archive drift: " + name)
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(published["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Assembly drift")
    report = {"assemblies": dlls, "planSha256": plan_hash, "outcomes": {}, "measurements": {}}
    expected = read(root / "results.json")
    for lane in ("xslt", "scalar", "node"):
        samples = []
        for i in range(3):
            output = work / f"{lane}-{i}.json"
            subprocess.run(["dotnet", str(out / "PriceReview.dll"), str(plan_file), lane, str(output)],
                           check=True, timeout=120)
            data = read(output)
            require(data["lane"] == lane and data["outcomes"] == expected["outcomes"][lane], lane + " outcome drift")
            rows = data["measures"]
            for key in ("stage", "count", "padding"):
                require([v[key] for v in rows] == [v[key] for v in expected["measurements"][lane][0]],
                        lane + " measurement drift")
            report["outcomes"][lane] = data["outcomes"]
            samples.append(rows)
        report["measurements"][lane] = samples
        print(lane, "verified", flush=True)
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(report, stream, indent=2)
            stream.write("\n")
