"""Bind the attribute import replay to the restored local package and both test hosts."""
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
    prior = read(HERE.parent / "string-switch-cta/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 61, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check(outputs == prior, "frozen output drift")
        print("Verified 1,597 unchanged results.")
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        verify_attributes(folder, payload)
        return outputs


def verify_attributes(folder, payload):
    review = runpy.run_path(str(HERE.parent / "xsd021-review/replay.py"))
    original = read(payload / "audit196.input.json")
    trials = list(review["variants"](original))
    review["validate_inputs"](trials, original)
    source = folder / "attributes.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "attributes.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    rows = read(result)
    changed = valid = 0
    for row in rows:
        _, imports, shape, _ = row["id"].split("/", 3)
        if imports == "none" or not shape.startswith("root-"):
            continue
        label = row["caseId"]
        if shape == "root-laxAny":
            invalid = {"bad-target"}
            if imports != "zot":
                invalid.add("bad-bar")
            if imports != "bar":
                invalid.add("bad-zot")
            accepted = not label.startswith("suntest/") and label not in invalid
        elif shape == "root-strictAny":
            accepted = (label in {"empty", "target"} or label in {"bar", "zot"} and imports in {label, "both"}
                        or label == "mixed" and imports == "both")
        else:
            # Namespace filters and skip processing retain their no-import results.
            index = changed % 14
            accepted = review["STATUSES"][shape][index] == "V"
        expected = "Valid" if accepted else "Invalid"
        check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
              row["scalarAssessment"] == row["nodeAssessment"] == expected, f"{row['id']} {label}")
        changed += 1
        valid += accepted
        row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                   scalarAssessment=None, nodeAssessment=None)
    check((changed, valid) == (1008, 372), "attribute admissions")
    review["verify"](trials, rows)
    print("Verified 3,528 observations including 1,008 newly assessed root controls.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "ia-feed").glob("*.nupkg")
    cached, = (output / "ia-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ia-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ia-consumer/bin" / project / "release"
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
