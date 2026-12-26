"""Compare a local Schema package with the recorded beta.12 consumer outcomes."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent


def read(path):
    return json.loads(path.read_bytes().decode("utf-8-sig"))


def sha(data):
    return hashlib.sha256(data).hexdigest()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def verify(args):
    package = args.package.resolve(strict=True)
    version = package.name.removeprefix("Bosak.Schema.").removesuffix(".nupkg")
    require(package.name == f"Bosak.Schema.{version}.nupkg" and version.endswith(".local"), "Local package required")
    published = read(BASE / "BETA12-PUBLICATION.json")
    pinned = published["signedReplay"]["binaries"]
    with zipfile.ZipFile(package) as archive:
        schema = sha(archive.read("lib/net10.0/Bosak.Schema.dll"))
    report = dict(package=package.name, archiveSha256=sha(package.read_bytes()), dllSha256=schema, workloads={})
    for name, project, field in (("xslt-beta12", "CompareXslt", "results"), ("price-beta12", "PriceReview", "outcomes")):
        folder = BASE / name
        plan = folder / "plan.json"
        expected = read(folder / "results.json")
        require(sha(plan.read_bytes().replace(b"\r\n", b"\n")) == expected["planSha256"], "Plan drift")
        require(read(plan)["package"] == published["registryPackageSha256"], "Baseline drift")
        with tempfile.TemporaryDirectory() as tmp:
            work = Path(tmp) / "project"
            work.mkdir()
            shutil.copyfile(folder / "Program.cs", work / "Program.cs")
            csproj = project + ".csproj"
            template = (folder / csproj).read_text(encoding="utf-8-sig")
            (work / csproj).write_text(template.replace("[0.56.0-beta.12]", f"[{version}]"), encoding="utf-8")
            options = []
            if project == "PriceReview":
                pin = read(plan)
                for path, key in (("Example/PriceExample.cs", "sourceSha256"),
                                  ("Tests/OpenSchemaIntegrationTests.cs", "testsSha256")):
                    blob = subprocess.check_output(["git", "-C", str(args.core), "show",
                                                    pin["core"] + ":integrations/Schema/" + path])
                    require(sha(blob) == pin[key], "Core input drift")
                    if key == "sourceSha256":
                        example = Path(tmp) / "PriceExample.cs"
                        example.write_bytes(blob)
                        options.append("-p:PriceSource=" + str(example))
                    else:
                        require(all(case["xml"].encode() in blob for case in pin["cases"]), "Core cases changed")
            subprocess.run(["dotnet", "build", str(work / csproj), "-c", "Release", "-v:q",
                            "--source", str(package.parent), "-p:RestorePackagesPath=" + str(Path(tmp) / "cache"),
                            "-p:RestoreFallbackFolders=" + str(args.cache.resolve()), "-p:NuGetAudit=false",
                            *options], check=True, timeout=300)
            host = work / "bin/Release/net10.0"
            actual = {p.name: sha(p.read_bytes()) for p in host.glob("Bosak.*.dll")}
            require(len(actual) == 10 and actual.pop("Bosak.Schema.dll") == schema and
                    all(pinned[k] == v for k, v in actual.items()), "Payload drift")
            lanes = {}
            for lane in ("scalar", "node", "xslt"):
                for attempt in range(3):
                    output = work / f"{lane}-{attempt}.json"
                    subprocess.run(["dotnet", str(host / (project + ".dll")), str(plan), lane, str(output)],
                                   check=True, timeout=120)
                    data = read(output)
                    require(data["lane"] == lane, "Lane mismatch")
                    rows = data[field]
                    require(lanes.setdefault(lane, rows) == rows, "Unstable outcome")
                require(rows == expected["outcomes"][lane], f"{name} {lane} outcome drift")
                print(name, lane, "verified", flush=True)
            report["workloads"][name] = lanes
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("package", type=Path)
    parser.add_argument("core", type=Path)
    parser.add_argument("--cache", type=Path, default=Path.home() / ".nuget/packages")
    args = parser.parse_args()
    result = verify(args)
    result.pop("workloads")
    print(json.dumps(result, indent=2))
