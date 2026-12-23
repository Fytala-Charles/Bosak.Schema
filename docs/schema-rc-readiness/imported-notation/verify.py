"""Verify imported notation declarations against the qualified package and historical replays."""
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
from xml.etree import ElementTree as ET

HERE = Path(__file__).resolve().parent
previous = HERE.parent / "ordered-attribute-suffixes"
prior = runpy.run_path(str(previous / "verify.py"))
review = runpy.run_path(str(HERE.parent / "remaining-33-review/replay.py"))
read, check, helpers, DLL = (prior[k] for k in ("read", "check", "helpers", "DLL"))


recursive = runpy.run_path(str(HERE.parent / "recursive-attribute-paths/verify.py"))


previous_mixed = runpy.run_path(str(HERE.parent / "mixed-singleton-sequence/verify.py"))
particles = runpy.run_path(str(HERE.parent / "particles-ic006/replay.py"))


bounded_review = runpy.run_path(str(HERE.parent / "bounded-anytype-restriction/verify.py"))
check_counts, verify_particles = bounded_review["check_counts"], bounded_review["verify_particles"]
errors = runpy.run_path(str(HERE.parent / "error-alternative-review/replay.py"))


conditional = runpy.run_path(str(HERE.parent / "conditional-error-alternative/verify.py"))
check_error, verify_errors = conditional["check_error"], conditional["verify_errors"]
chapters = runpy.run_path(str(HERE.parent / "cta0012-review/replay.py"))


previous_chapter = runpy.run_path(str(HERE.parent / "chapter-inheritance/verify.py"))
verify_chapters, verify_mixed = previous_chapter["verify_chapters"], previous_chapter["verify_mixed"]


verify_single = runpy.run_path(str(HERE.parent / "single-floating-alternative/verify.py"))["verify_single"]


verify_titles = runpy.run_path(str(HERE.parent / "inline-title-alternatives/verify.py"))["verify_titles"]


verify_mixed_titles = runpy.run_path(str(HERE.parent / "mixed-title-restrictions/verify.py"))["verify_mixed_titles"]


verify_addresses = runpy.run_path(str(HERE.parent / "required-address-wildcards/verify.py"))["verify_addresses"]


verify_singleton = runpy.run_path(str(HERE.parent / "imported-singleton-element/verify.py"))["verify_singleton"]


verify_named_attributes = runpy.run_path(str(HERE.parent / "named-attribute-exclusions/verify.py"))["verify_named_attributes"]


def verify_notations(folder, payload):
    review = runpy.run_path(str(HERE.parent / "imported-notation-review/replay.py"))
    report = read(review["HERE"] / "review.json")
    review["validate"](report)
    expected = {r["id"]: r for r in report if "assessments" in r}
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    for mode, namespace in (("relative", "tck_test"), ("absolute", "urn:library")):
        for owner in ("used", "unused"):
            prefix = f"{mode}/{owner}/"
            for variant in ("element", "empty", "mismatch"):
                expected[prefix + variant]["outcome"] = "Invalid"
            expected[prefix + "missing"]["outcome"] = "Unsupported"
            for variant in ("full", "notation"):
                record = deepcopy(expected[prefix + "local"])
                if owner == "used":
                    cases = record["assessments"]
                    for key in ("entry", "alias", "default", "spaces"):
                        cases[key] = "Invalid"
                    cases["foreign"] = "Valid"
                    record["values"] = [f"entry/QName/{namespace}/png"]
                if variant == "full":
                    record["assessments"]["foreign-root"] = "Valid"
                expected[prefix + variant] = record

    (folder / "notation.input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "notation.input.json", "notation.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "notation.output.json")
    review["verify"](trials, results)
    check(len({(r["id"], r["caseId"]) for r in results}) == len(results) == 896, "notation inventory")
    for row in results:
        record = expected[row["id"]]
        check(row["scalarCompile"] == record["outcome"] and
              row["scalarAssessment"] == record["assessments"][row["caseId"]], str(row))

    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        for binary in folder.glob("Bosak.*.dll"):
            shutil.copyfile(binary, work / binary.name)
        admitted = [g for g in trials if "values" in expected[g["id"]]]
        traces = review["trace"](admitted, work)
        check(len(traces) == 20 and all(t["outcome"] == "Valid" for t in traces), "notation compilation")
        # The historical reader selects a case called entry. Supply the foreign instance in that slot.
        for group in admitted:
            if group["id"].endswith(("/used/full", "/used/notation")):
                foreign, = [case for case in group["cases"] if case["id"] == "foreign"]
                group["cases"] = [dict(foreign, id="entry")]
        values = review["typed_reads"](admitted, work)
        check(values == {g["id"]: expected[g["id"]]["values"] for g in admitted}, "notation values")
        check(sum(map(len, values.values())) == 38, "typed reads")
    print("Verified 896 notation controls and 38 typed reads with both XML exports.")


def verify_choice_history(folder, payload, rows):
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
    singleton = "MS-Particles2006-07-15/particlesZ003"
    gains = {singleton + "/particlesZ003.v": "Valid", "text": "Valid",
             "absent": "Invalid", "wrong": "Invalid", "twice": "Invalid"}
    attribute = "anyAttribute/s3_10_6ii02"
    attribute_checks = notation_checks = 0
    for row in results:
        key, label = row["id"], row["caseId"]
        entry = saved[key]
        old = entry["outcome"], entry["assessments"][label]
        actual = row["scalarCompile"], row["scalarAssessment"]
        if key in {f"limit-{n}/{name}" for n in (2, 4, 10)}:
            valid = label in {"member", "head", "local"} or (label == target["caseId"] and key != "limit-2/" + name)
            check(old == ("Unsupported", None) and actual == ("Valid", "Valid" if valid else "Invalid"), str(row))
            changed.add((key, label))
        elif key == "absolute/" + singleton:
            check(old == ("Unsupported", None) and actual == ("Valid", gains.pop(label)), str(row))
        elif key == "absolute/" + attribute and label == attribute + "/s3_10_6v02i":
            check(old == ("Unsupported", None) and actual == ("Valid", "Invalid"), str(row))
            attribute_checks += 1
        elif key == "absolute/Notation/targetns00101m2" and label == "Notation/targetns00101m2/Positive":
            check(old == ("Unsupported", None) and actual == ("Valid", "Valid"), str(row))
            notation_checks += 1
        else:
            check(old == actual, str(row))
    check(notation_checks == attribute_checks == 1 and not gains and len(changed) == 24 and len(results) == 62, "review inventory")
    print("Verified 62 controls including 24 choice observations and seven historical import observations.")


def verify(payload):
    baseline = read(HERE.parent / "named-attribute-exclusions/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 113, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        target, = [r for r in rows if r["id"] == "Notation/targetns00101m2"]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
              target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original targetns00101m2 result")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected targetns00101m2 gain.")
        with tempfile.TemporaryDirectory() as tmp_paths:
            recursive["verify_paths"](payload, Path(tmp_paths))
        verify_notations(folder, payload)
        attribute, = [r for r in rows if r["id"] == "anyAttribute/s3_10_6ii02"]
        attribute.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_named_attributes(folder, payload)
        singleton, = [r for r in rows if r["id"] == "MS-Particles2006-07-15/particlesZ003"]
        singleton.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_singleton(folder, payload)
        address, = [r for r in rows if r["id"] == "TypeAlternativeTests/s3_12ii04"]
        address.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_addresses(folder, payload)
        mixed_title, = [r for r in rows if r["id"] == "TypeAlternativeTests/s3_12v03"]
        mixed_title.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_mixed_titles(folder, payload)
        title, = [r for r in rows if r["id"] == "TypeAlternativeTests/s3_12v02"]
        title.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_titles(folder, payload)
        floating, = [r for r in rows if r["id"] == "TypeAlternativeTests/s3_12ii01"]
        floating.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_single(folder, payload)
        chapter, = [r for r in rows if r["id"] == chapters["KEY"]]
        chapter.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_chapters(folder, payload)
        error, = [r for r in rows if r["id"] == errors["KEY"]]
        error.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_errors(folder, payload)
        bounded, = [r for r in rows if r["id"] == particles["KEY"]]
        bounded.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_particles(folder, payload)
        mixed, = [r for r in rows if r["id"] == "PopenContent/s3_4_1v11"]
        mixed.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_mixed(folder, payload, rows)
        unordered, = [r for r in rows if r["id"] == "All/all003"]
        unordered.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        attribute, = [r for r in rows if r["id"] == "MS-ComplexType2006-07-15/ctA049"]
        attribute.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        version, = [r for r in rows if r["id"] == "VC/vc013"]
        version.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        reference, = [r for r in rows if r["id"] == "MS-Element2006-07-15/QFE1700f3"]
        reference.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        previous_mixed["verify_references"](folder, payload, rows)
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
        verify_choice_history(folder, payload, rows)
        previous_dir = HERE.parent / "named-grouped-fixed-integers"
        controls = runpy.run_path(str(previous_dir / "verify.py"))
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        child = runpy.run_path(str(HERE.parent / "child-attribute-wildcards/verify.py"))
        child["verify_attributes"](folder, payload)
        keys = runpy.run_path(str(HERE.parent / "local-key-scopes/verify.py"))
        prior_choice = runpy.run_path(str(HERE.parent / "single-complex-choice/verify.py"))
        runpy.run_path(str(HERE.parent / "implicit-global-attribute/verify.py"))["verify_controls"](folder, payload, rows)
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
    version = "0.57.0-alpha.74.local"
    package = output / "ino74-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ino74-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ino74-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ino74-consumer/bin" / project / "release"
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
