"""Bind the repeated scalar choice replay to the restored local package and both test hosts."""
import argparse
import hashlib
import json
from pathlib import Path
import zipfile
import xml.etree.ElementTree as ET

import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
helpers = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
read, check = helpers["read"], helpers["check"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def verify_review(folder, payload, rows):
    review = HERE.parent / "remaining-42-review"
    tools = runpy.run_path(str(review / "replay.py"))
    groups = read(payload / "audit196.input.json")
    tools["verify"](groups, rows)
    name = "MS-Element2006-07-15/elemZ020"
    target, = [r for r in rows if r["id"] == name]
    check(target["expected"] == "valid" and target["scalarCompile"] == target["scalarAssessment"] == "Valid",
          "original substitution choice")
    target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
    selected = tools["remaining"](groups, rows)
    trials = list(tools["controls"](selected))
    source = folder / "review.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", source.name, "review.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "review.output.json")
    tools["verify"](trials, results)
    saved = {r["id"]: r for r in read(review / "review.json") if "assessments" in r}
    changed = set()
    for row in results:
        key, label = row["id"], row["caseId"]
        entry = saved[key]
        old = entry["outcome"], entry["assessments"][label]
        actual = row["scalarCompile"], row["scalarAssessment"]
        if key in {f"limit-{n}/{name}" for n in (2, 4, 10)}:
            valid = label in {"member", "head", "local"} or (label == target["caseId"] and key != "limit-2/" + name)
            check(old == ("Unsupported", None) and actual == ("Valid", "Valid" if valid else "Invalid"), str(row))
            changed.add((key, label))
        else:
            check(old == actual, str(row))
    check(len(changed) == 24 and len(results) == 62, "review inventory")
    print("Verified 62 controls including 24 newly assessed choice observations.")


def verify(payload):
    prior = read(HERE.parent / "named-grouped-fixed-integers/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 90, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != prior[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        verify_review(folder, payload, rows)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected elemZ020 gain.")
        previous_dir = HERE.parent / "named-grouped-fixed-integers"
        controls = runpy.run_path(str(previous_dir / "verify.py"))
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        child = runpy.run_path(str(HERE.parent / "child-attribute-wildcards/verify.py"))
        child["verify_attributes"](folder, payload)
        keys = runpy.run_path(str(HERE.parent / "local-key-scopes/verify.py"))
        prior_choice = runpy.run_path(str(HERE.parent / "single-complex-choice/verify.py"))
        controls["verify_controls"](folder, payload, rows)
        imports = runpy.run_path(str(HERE.parent / "imported-string-unique/verify.py"))
        imports["verify_imports"](folder, payload)
        mixed = runpy.run_path(str(HERE.parent / "redefined-mixed-key/verify.py"))
        mixed["verify_rows"](folder, payload)
        keys["verify_scopes"](folder, payload)
        controls["verify_choices"](folder, payload, prior_choice["omitted"])
        controls["verify_remaining"](folder, payload)
        runpy.run_path(str(previous_dir / "fixed_controls.py"))["verify"](folder)
        return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "rs-feed").glob("*.nupkg")
    cached, = (output / "rs-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "rs-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "rs-consumer/bin" / project / "release"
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
