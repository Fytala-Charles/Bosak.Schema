"""Verify the bounded recursive choice and replay the unchanged audit."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
prior = runpy.run_path(str(BASE / "recursive-root-group/verify.py"))
review = runpy.run_path(str(BASE / "recursive-choice-review/verify.py"))
read, check, helpers, DLL = (prior[k] for k in ("read", "check", "helpers", "DLL"))


def verify_capacity(identity):
    folder = BASE / "recursive-capacity-review"
    probe = runpy.run_path(str(folder / "capacity.py"))
    expected = read(folder / "capacity.json")["width"]
    package = helpers["ROOT"] / "obj/cw107-feed" / identity["package"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        project = work / "test"
        project.mkdir()
        shutil.copyfile(folder / "Probe.cs.txt", project / "Program.cs")
        template = (BASE / "xslt-beta12/CompareXslt.csproj").read_text(encoding="utf-8-sig")
        version = package.name.removeprefix("Bosak.Schema.").removesuffix(".nupkg")
        csproj = project / "Probe.csproj"
        csproj.write_text(template.replace("[0.56.0-beta.12]", f"[{version}]"), encoding="utf-8")
        subprocess.run(["dotnet", "build", str(csproj), "-c", "Release", "-v:q",
                        "--source", str(package.parent), "-p:RestorePackagesPath=" + str(work / "cache"),
                        "-p:RestoreFallbackFolders=" + str(Path.home() / ".nuget/packages"),
                        "-p:NuGetAudit=false"], check=True, timeout=300)
        host = project / "bin/Release/net10.0"
        actual = {f.name: digest(f) for f in host.glob("Bosak.*.dll")}
        check(actual == {**identity["dependencies"], "Bosak.Schema.dll": identity["dllSha256"]},
              "Probe dependency drift")
        plan = work / "plan.json"
        plan.write_text(json.dumps(probe["inputs"]()), encoding="utf-8")
        output = work / "result.json"
        subprocess.run(["dotnet", str(host / "Probe.dll"), str(plan), str(output)],
                       cwd=work, check=True, timeout=180)
        rows = read(output)
        check(rows == expected and len(rows) == 69 and sum(r["reads"] for r in rows) == 257
              and not any(r["pathRefusals"] for r in rows), "Capacity or path drift")
        print("Verified 69 documents and 257 reads per session")
        return digest(output)


def compare(identity):
    previous = read(BASE / "recursive-choice-review/results.json")
    plan = review["make_plan"]()
    limits = {"four-levels"}
    invalid = {"overflow", "text", "unknown", "namespace", "attribute", "bad-int"}
    expected = previous["results"]
    for lane in ("scalar", "node"):
        for case in plan["cases"]:
            if case["member"] != "recursive":
                continue
            key = case["id"]
            verdict = "Unsupported" if key in limits else "Invalid" if key in invalid else "Valid"
            expected[lane][key] = ["assess", verdict]
            case["native"] = verdict
    package = helpers["ROOT"] / "obj/cw107-feed" / identity["package"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        binary = review["build"](work, package, identity, False)
        path = work / "plan.json"
        path.write_text(json.dumps(plan), encoding="utf-8")
        for lane in ("scalar", "node", "xslt"):
            out = work / (lane + ".json")
            subprocess.run(["dotnet", str(binary), str(path), lane, str(out)], check=True, timeout=120)
            data = read(out)
            rows = data["results"]
            check(data["lane"] == lane and len(rows) == 24, "Incorrect comparison inventory")
            for row in rows:
                key = row["id"]
                check([row["phase"], row["actual"]] == expected[lane][key], str(row))
                if lane == "xslt":
                    details = row["details"]
                    value = details.get("output") or details["message"].split(":")[0]
                    check(value == previous["xslt"][key], key)
                elif key in limits:
                    check(row["details"][0]["UnsupportedReason"] == "RepresentationCapacity", str(row))
            check({r["id"] for r in rows} == expected[lane].keys(), "Missing comparison cases")
            print("Verified 24 comparisons", lane)
    return expected


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.107.local"
    package = output / "cw107-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "cw107-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "cw107-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "cw107-consumer/bin" / project / "release"
    with zipfile.ZipFile(package) as archive:
        library = archive.read("lib/net10.0/Bosak.Schema.dll")
        check(archive.read("NUGET_README.md") == (root / "docs/NUGET_README.md").read_bytes(), "Package guide")
    for path in (root / DLL, host / DLL.name,
                 root / "tests" / project / "bin/Release/net10.0" / DLL.name,
                 root / "tests/Bosak.Schema.Tests/bin/Release/net10.0" / DLL.name):
        check(path.read_bytes() == library, f"Assembly mismatch {path.name}")
    dependencies = {p.name: digest(p) for p in sorted(host.glob("Bosak.X*.dll"))}
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]["binaries"]
    check(len(dependencies) == 9 and all(pin[k] == v for k, v in dependencies.items()), "Core payload drift")
    return {"package": package.name, "archiveSha256": digest(package),
            "dllSha256": digest(host / DLL.name), "dependencies": dependencies}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    identity = package_identity(helpers["ROOT"])
    capacity = verify_capacity(identity)
    comparisons = compare(identity)
    identity["outputs"] = prior["verify"](args.payload.resolve())
    check(identity["outputs"] == read(BASE / "recursive-root-group/package-replay.json")["outputs"],
          "Frozen replay drift")
    check(package_identity(helpers["ROOT"]) == {k: v for k, v in identity.items() if k != "outputs"},
          "Package identity changed during replay")
    previous = read(BASE / "recursive-int-choice/package-replay.json")["comparisons"]
    for lane in ("scalar", "node"):
        for key in ("sixteen-items", "seventeen-items"):
            check(previous[lane][key] == ["assess", "Unsupported"], "Prior comparison drift")
            previous[lane][key] = ["assess", "Valid"]
    check(previous == comparisons, "Unexpected comparison change")
    identity["capacitySha256"] = capacity
    identity["comparisons"] = comparisons
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as receipt:
            json.dump(identity, receipt, indent=2)
            receipt.write("\n")
    else:
        saved = read(HERE / "package-replay.json")
        for key in ("package", "dependencies", "outputs", "comparisons", "capacitySha256"):
            check(identity[key] == saved[key], "Replay drift " + key)
        print("Original archive reproduced:", identity["archiveSha256"] == saved["archiveSha256"])
    print("Package identity verified", identity["dllSha256"])
