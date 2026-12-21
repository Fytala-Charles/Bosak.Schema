"""Verify local type availability against the qualified package and historical replays."""
import argparse
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
previous = HERE.parent / "ordered-attribute-suffixes"
prior = runpy.run_path(str(previous / "verify.py"))
review = runpy.run_path(str(HERE.parent / "remaining-33-review/replay.py"))
read, check, helpers, DLL = (prior[k] for k in ("read", "check", "helpers", "DLL"))


recursive = runpy.run_path(str(HERE.parent / "recursive-attribute-paths/verify.py"))


def verify_references(folder, payload, rows):
    groups = read(payload / "audit196.input.json")
    selected = review["remaining"](groups, rows)
    trials = list(review["controls"](selected))
    saved = read(review["HERE"] / "review.json")
    expected = {r["id"]: r for r in saved if "assessments" in r}
    check(len(expected) == len(trials) == 20, "control inventory")
    # Reuse the prefiltered x-present and x-absent schemas as separate oracles.
    removed = expected["remove-x/VC/vc013"]
    check(removed["outcome"] == "Unsupported", "unexpected prior singleton outcome")
    removed.update(outcome="Valid", assessments={
        "VC/vc013/vc013.v1.xml": "Invalid", "missing": "Valid", "empty": "Invalid",
        "both": "Invalid", "y-only": "Valid", "unknown": "Invalid"})
    retained = expected["keep-x/VC/vc013"]
    original, = [g for g in selected if g["id"] == "VC/vc013"]
    for label, names, outcome in (
        ("original", " vc:list-of-QNames xs:integer ", retained),
        ("reverse", "xs:integer vc:list-of-QNames", retained),
        ("foreign", "vc:integer", retained),
        ("unprefixed", "integer", retained),
        ("known", "xs:integer", removed),
        ("duplicates", "xs:decimal xs:decimal", removed),
        ("all", "xs:boolean xs:string xs:integer xs:decimal", removed),
        ("empty", "", removed),
    ):
        probe = deepcopy(next(t for t in trials if t["id"] == "keep-x/VC/vc013"))
        probe["id"] = label + "/VC/vc013"
        uri = original["rootUri"]
        schema = original["documents"][uri]
        check(schema.count(" vc:list-of-QNames xs:integer ") == 1, "original type list")
        probe["documents"][uri] = schema.replace(" vc:list-of-QNames xs:integer ", names)
        trials.append(probe)
        expected[probe["id"]] = outcome
    key = "MS-Element2006-07-15/QFE1700f3"
    source, = [g for g in selected if g["id"] == key]
    # Keep every instance from the earlier implicit-16 control, changing only the schema.
    trial = deepcopy(next(t for t in trials if t["id"] == "implicit-16/" + key))
    trial["id"] = "implicit-unbounded/" + key
    trial["documents"] = source["documents"]
    outcomes = dict(expected["implicit-16/" + key]["assessments"])
    check(outcomes["seventeen"] == "Invalid", "prior declared maximum")
    outcomes["seventeen"] = "Unsupported"
    for label, xml, outcome in (
        ("nil-first", '<uid xsi:nil="1"/><uid>v</uid>', "Valid"),
        ("nil-last", '<uid>v</uid><uid xsi:nil="true"/>', "Valid"),
        ("nil-bound", '<uid xsi:nil="true"/>' * 16, "Valid"),
        ("nil-over", '<uid xsi:nil="true"/>' * 17, "Unsupported"),
        ("wrong-last", "<uid/>" * 15 + "<gid/>", "Invalid"),
        ("bad-nil", '<uid xsi:nil="bogus"/>', "Invalid"),
    ):
        instance = f'<root xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">{xml}</root>'
        trial["cases"].append(dict(id=label, instance=instance, expected="probe"))
        outcomes[label] = outcome
    trials.append(trial)
    expected[trial["id"]] = dict(outcome="Valid", assessments=outcomes)
    (folder / "qfe.input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "qfe.input.json", "qfe.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "qfe.output.json")
    review["verify"](trials, results)
    check(len(results) == 221, "reference inventory")
    for row in results:
        record = expected[row["id"]]
        check(row["scalarCompile"] == record["outcome"] and
              row["scalarAssessment"] == record["assessments"][row["caseId"]], str(row))
    print("Verified 150 unchanged controls, six singleton assessments, 48 availability checks and 17 reference observations.")


def verify(payload):
    baseline = read(HERE.parent / "nillable-anytype-reference/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 100, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        target, = [r for r in rows if r["id"] == "VC/vc013"]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
              target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original vc013 result")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected vc013 gain.")
        with tempfile.TemporaryDirectory() as tmp_paths:
            recursive["verify_paths"](payload, Path(tmp_paths))
        reference, = [r for r in rows if r["id"] == "MS-Element2006-07-15/QFE1700f3"]
        reference.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_references(folder, payload, rows)
        tree, = [r for r in rows if r["id"] == "assertion/d4_3_15ii32"]
        tree.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        suffix, = [r for r in rows if r["id"] == "Assert/assert_015"]
        suffix.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        prior["verify_suffixes"](folder, payload)
        paired, = [r for r in rows if r["id"] == "Assert/assert_016"]
        paired.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        prior["verify_simple_content"](folder, payload)
        order = runpy.run_path(str(HERE.parent / "ascending-integer-assertion/verify.py"))
        order["verify_order"](folder, payload)
        series, = [r for r in rows if r["id"] == "Assert/assert_026"]
        series.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        recursive["verify_metadata"](folder, payload)
        metadata, = [r for r in rows if r["id"] == "VC/vc_005"]
        metadata.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        # Reconstruct the historical input for earlier diagnostics.
        date, = [r for r in rows if r["id"] == "assertion/d4_3_15v13"]
        date.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        qname = runpy.run_path(str(HERE.parent / "qname-attribute-assertions/verify.py"))
        qname["verify_assertions"](folder, payload, rows)
        # Regenerate the pre-IDREF inventory for the historical choice controls.
        identity, = [r for r in rows if r["id"] == "ID_IDREF/s3_3_4ii24"]
        identity.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        choice = runpy.run_path(str(HERE.parent / "repeated-scalar-choice/verify.py"))
        choice["verify_review"](folder, payload, rows)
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
    version = "0.57.0-alpha.60.local"
    package = output / "vc60-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "vc60-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "vc60-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "vc60-consumer/bin" / project / "release"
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
