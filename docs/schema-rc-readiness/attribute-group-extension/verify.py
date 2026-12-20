"""Bind the attribute extension replay to the restored local package and both test hosts."""
import argparse
import hashlib
import json
from pathlib import Path
import zipfile

import runpy
import shutil
import subprocess
import tempfile

CONTROL_SHA = "12e5989dd50c43c9442804dbecf83d9c489f8f3b9bf0ca858bfefdd7218a6745"
HERE = Path(__file__).resolve().parent
helpers = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
read, check = helpers["read"], helpers["check"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def verify(payload):
    prior = read(HERE.parent / "strict-singleton-wildcard/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 70, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({key for key in outputs if outputs[key] != prior[key]} == {"audit196"}, "non-audit drift")
        rows = read(folder / "audit196.json")
        targets = {
            "MS-AttributeGroup2006-07-15/attgC025/attgC025.i": "Invalid",
            "MS-AttributeGroup2006-07-15/attgC026/attgC026.v": "Valid",
        }
        for key, expected in targets.items():
            row, = [r for r in rows if r["caseId"] == key]
            check(row["expected"] == expected.lower() and row["scalarCompile"] == row["nodeCompile"]
                  == "Valid" and row["scalarAssessment"] == row["nodeAssessment"] == expected, key)
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,597 results. Only attgC025 and attgC026 changed.")
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        child = runpy.run_path(str(HERE.parent / "child-attribute-wildcards/verify.py"))
        child["verify_attributes"](folder, payload)
        verify_controls(folder, payload, rows)
        return outputs


def verify_controls(folder, payload, rows):
    # Reconstruct the earlier refusal inventory to regenerate the same controls.
    review = HERE.parent / "remaining-68-review"
    original = {r["case"] for r in read(review / "review.json") if "case" in r}
    for row in rows:
        if row["caseId"] in original:
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
    tools = runpy.run_path(str(review / "replay.py"))
    selected = tools["remaining"](read(payload / "audit196.input.json"), rows)
    trials = list(tools["controls"](selected))
    source = folder / "strict.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "strict.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["verify"](trials, results)
    for group, verdict in (("attgC025", "Invalid"), ("attgC026", "Valid")):
        name = "string/MS-AttributeGroup2006-07-15/" + group
        row, = [r for r in results if r["id"] == name]
        check((row["scalarCompile"], row["scalarAssessment"]) == ("Valid", verdict), name)
        row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                   scalarAssessment=None, nodeAssessment=None)
    previous = json.dumps(results, indent=2).replace("\n", "\r\n").encode("utf-8")
    check(hashlib.sha256(previous).hexdigest() == "d391e2b08d479a168767fcda2231f6030deeb73ecb1e9928a560ca08483bcf22",
          "other strict controls changed")
    print("Verified 309 historical controls including two string variants.")
    dossier = HERE.parent / "wildcard-attribute-group-review"
    tools = runpy.run_path(str(dossier / "replay.py"))
    groups = read(payload / "audit196.input.json")
    trials = list(tools["controls"](groups))
    tools["validate"](groups, trials)
    source = folder / "catalog.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "catalog.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["prior"]["verify"](trials, results)
    baseline = {r["id"]: r for r in read(dossier / "review.json")}
    changed = {}
    for row in results:
        name, label = row["id"], row["caseId"]
        prior = baseline[name]
        old = prior["outcome"], prior.get("assessments", {}).get(label)
        now = row["scalarCompile"], row["scalarAssessment"]
        if now == old:
            continue
        check(not name.endswith(tools["WILD"]) and old == ("Unsupported", None)
              and now[0] == "Valid", f"unexpected change {name} {label}")
        _, model, owner, numeric, fixed, *_ = name.split("/")
        if owner == "extension":
            invalid = {"malformed", "age-bad", "overflow", "overflow-with-fix", "unknown",
                       "unknown-with-fix", "qualified"}
            if fixed == "fixed":
                invalid.add("different")
                invalid.add("MS-AttributeGroup2006-07-15/attgC025/attgC025.i")
            if model == "removed":
                invalid.update(("model", "model-with-fix", "mixed"))
            check(numeric == "int" and now[1] == ("Invalid" if label in invalid else "Valid"),
                  f"extension {name} {label}")
        changed.setdefault(name, {})[label] = now[1]
    check(len(changed) == 66 and all(len(values) == 18 for values in changed.values()), "catalog changes")
    check(digest(result) == CONTROL_SHA, "catalog replay drift")
    print("Verified 3,800 observations including 66 newly compiled catalog variants.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "ag-feed").glob("*.nupkg")
    cached, = (output / "ag-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ag-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ag-consumer/bin" / project / "release"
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
