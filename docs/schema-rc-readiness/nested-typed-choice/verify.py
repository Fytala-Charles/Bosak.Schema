"""Bind the nested typed choice replay to the restored local package and both test hosts."""
import argparse
import hashlib
import json
from pathlib import Path
import zipfile

import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
helpers = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
read, check = helpers["read"], helpers["check"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def verify(payload):
    prior = read(HERE.parent / "repeated-named-choice/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 36, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != prior[k]} == {"audit196"}, "non-audit drift")
        rows = read(folder / "audit196.json")
        for name, expected in (("Positive", "Valid"), ("Negative", "Invalid")):
            key = f"MGroup/particles00203m1/{name}"
            row, = [r for r in rows if r["caseId"] == key]
            check(row["expected"] == expected.lower() and row["scalarCompile"] == row["nodeCompile"]
                  == "Valid" and row["scalarAssessment"] == row["nodeAssessment"] == expected, key)
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
        # Reconstruct the prior Windows runner output by undoing just these two admissions.
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,597 results. Only the two particles00203m1 cases changed since PR 227.")
        verify_groups(folder, payload)
        return outputs


def verify_groups(folder, payload):
    counts = {"model-group-review": 6, "repeated-choice-review": 86, "nested-choice-review": 56}
    for directory, expected_count in counts.items():
        review = runpy.run_path(str(HERE.parent / directory / "replay.py"))
        trials = list(review["variants"](read(payload / "audit196.input.json")))
        source = folder / (directory + ".input.json")
        source.write_text(json.dumps(trials), encoding="utf-8")
        result = folder / (directory + ".output.json")
        subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                       cwd=folder, check=True, timeout=180)
        rows = read(result)
        # Reconstruct each historical verifier input only after checking every new assessment.
        admitted = {"original/MS-Particles2006-07-15/" + name for name in
                    ("particlesEc016", "particlesEc033", "particlesEa009", "particlesEa016")}
        admitted.add("original/MGroup/particles00203m1")
        if directory == "nested-choice-review":
            admitted = {g["id"] for g in trials if g["id"].startswith("named/nested/")}
        cases = [(group["id"], case) for group in trials for case in group["cases"]]
        count = 0
        for (group, case), row in zip(cases, rows, strict=True):
            if group not in admitted:
                continue
            check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
                  row["scalarAssessment"] == row["nodeAssessment"] == case["expected"].capitalize(),
                  case["id"])
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
            count += 1
        check(count == expected_count, "original control count")
        review["verify"](trials, rows)
        print(f"Verified {len(rows)} observations from {directory}.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "nestgroup-feed").glob("*.nupkg")
    cached, = (output / "nestgroup-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "nestgroup-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "nestgroup-consumer/bin" / project / "release"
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
    identity["outputs"] = verify(args.payload.resolve())
    check(package_identity(helpers["ROOT"]) == {k: v for k, v in identity.items() if k != "outputs"},
          "Package identity changed during replay")
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as receipt:
            json.dump(identity, receipt, indent=2)
            receipt.write("\n")
    else:
        saved = read(HERE / "package-replay.json")
        for key in ("package", "dependencies", "outputs"):
            check(identity[key] == saved[key], "Replay drift " + key)
        print("Original archive reproduced:", identity["archiveSha256"] == saved["archiveSha256"])
    print("Package identity verified", identity["dllSha256"])
