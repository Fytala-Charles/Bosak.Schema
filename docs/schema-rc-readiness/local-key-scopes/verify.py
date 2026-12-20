"""Bind the local key replay to the restored local package and both test hosts."""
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
    prior = read(HERE.parent / "redefined-mixed-key/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 79, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({key for key in outputs if outputs[key] != prior[key]} == {"audit196"}, "non-audit drift")
        rows = read(folder / "audit196.json")
        targets = {"MS-IdentityConstraint2006-07-15/idZ006/idZ006.v": "Valid"}
        for key, expected in targets.items():
            row, = [r for r in rows if r["caseId"] == key]
            check(row["expected"] == expected.lower() and row["scalarCompile"] == row["nodeCompile"]
                  == "Valid" and row["scalarAssessment"] == row["nodeAssessment"] == expected, key)
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,597 results. Only idZ006 changed.")
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        child = runpy.run_path(str(HERE.parent / "child-attribute-wildcards/verify.py"))
        child["verify_attributes"](folder, payload)
        verify_controls(folder, payload, rows)
        imports = runpy.run_path(str(HERE.parent / "imported-string-unique/verify.py"))
        imports["verify_imports"](folder, payload)
        mixed = runpy.run_path(str(HERE.parent / "redefined-mixed-key/verify.py"))
        mixed["verify_rows"](folder, payload)
        verify_scopes(folder, payload)
        return outputs


def verify_controls(folder, payload, rows):
    previous = runpy.run_path(str(HERE.parent / "imported-repeated-wildcard/verify.py"))
    previous["verify_controls"](folder, payload, rows)
    dossier = HERE.parent / "identity-constraint-review"
    tools = runpy.run_path(str(dossier / "replay.py"))
    groups = read(payload / "audit196.input.json")
    trials = list(tools["controls"](groups))
    tools["validate"](groups, trials)
    source = folder / "identity.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "identity.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["prior"]["verify"](trials, results)
    baseline = {r["id"]: r for r in read(dossier / "review.json")}
    targets = {f"{group}/{form}/original/original" for group in ("idL085", "idL087", "idL088")
               for form in ("source", "named")}
    changed = set()
    for row in results:
        name, label = row["id"], row["caseId"]
        prior = baseline[name]
        old = prior["outcome"], prior.get("assessments", {}).get(label)
        now = row["scalarCompile"], row["scalarAssessment"]
        if name in ("idL054/source/original/original", "idL054/source/original/4"):
            check(now == ("Valid", "Valid"), name)
        elif name.startswith(("idG019/", "idZ006/source/", "idZ006/outer-only/")) or name in ("idH030/source/original/original", "idF029/source/original/original"):
            check(old == ("Unsupported", None) and now == ("Valid", "Valid"), name)
            changed.add((name, label))
        elif name in targets:
            group, form, *_ = name.split("/")
            selects_children = group != "idL088" and form == "source"
            invalid = selects_children or label in ("missing", "duplicate")
            check(old == ("Unsupported", None) and now == ("Valid", "Invalid" if invalid else "Valid"),
                  f"{name} {label} {now}")
            changed.add((name, label))
        else:
            check(now == old, f"unexpected change {name} {label} {now}")
    check(len(results) == 478 and len(changed) == 50, "identity control drift")
    print("Verified 478 observations with four newly compiled idZ006 variants.")


def verify_scopes(folder, payload):
    dossier = HERE.parent / "local-key-scope-review"
    tools = runpy.run_path(str(dossier / "replay.py"))
    groups = read(payload / "audit196.input.json")
    trials = list(tools["controls"](groups))
    tools["validate"](groups, trials)
    source = folder / "scopes.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "scopes.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["prior"]["verify"](trials, results)
    baseline = {r["id"]: r for r in read(dossier / "review.json")}
    comparison = read(dossier / "comparison.json")["results"]
    changes = set()
    for row in results:
        name, label = row["id"], row["caseId"]
        prior = baseline[name]
        old = prior["outcome"], prior.get("assessments", {}).get(label)
        now = row["scalarCompile"], row["scalarAssessment"]
        if not name.endswith("/none"):
            expected = comparison[name][label]
            if label == "many-owners":
                expected = "Unsupported"
            check(old == ("Unsupported", None) and now == ("Valid", expected), f"{name} {label} {now}")
            changes.add((name, label))
        else:
            check(now == old, f"unexpected change {name} {label} {now}")
    check(len(results) == 2500 and len(changes) == 1950, "local key control drift")
    print("Verified 2,500 observations including 78 newly compiled local key variants.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "zk-feed").glob("*.nupkg")
    cached, = (output / "zk-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "zk-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "zk-consumer/bin" / project / "release"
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
