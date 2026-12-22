"""Verify inline chapter defaults and inheritance against the qualified package and historical replays."""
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


previous_mixed = runpy.run_path(str(HERE.parent / "mixed-singleton-sequence/verify.py"))
particles = runpy.run_path(str(HERE.parent / "particles-ic006/replay.py"))


bounded_review = runpy.run_path(str(HERE.parent / "bounded-anytype-restriction/verify.py"))
check_counts, verify_particles = bounded_review["check_counts"], bounded_review["verify_particles"]
errors = runpy.run_path(str(HERE.parent / "error-alternative-review/replay.py"))


conditional = runpy.run_path(str(HERE.parent / "conditional-error-alternative/verify.py"))
check_error, verify_errors = conditional["check_error"], conditional["verify_errors"]
chapters = runpy.run_path(str(HERE.parent / "cta0012-review/replay.py"))


def check_chapter(row, mode, kind, inherited):
    case = row["caseId"]
    if case in ("missing", "local"):
        valid = False
    elif case in ("original", "empty", "repeat", "mixed"):
        if inherited:
            valid = case == "repeat"
        else:
            valid = mode == "implicit" or (mode == "inline" and case == "original")
    else:
        lang, child = case.split("-")
        if lang == "123" and kind == "language":
            valid = False
        elif inherited and lang in ("de", "fr"):
            valid = child == lang
        else:
            valid = mode == "implicit" or (mode == "inline" and child == "en")
    check(row["scalarCompile"] == "Valid" and
          row["scalarAssessment"] == ("Valid" if valid else "Invalid"), str(row))


def verify_chapters(folder, payload):
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == chapters["KEY"]]
    trials = list(chapters["controls"](source))
    (folder / "chapters.input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "chapters.input.json", "chapters.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "chapters.output.json")
    chapters["verify"](trials, results)
    check(len(trials) == 72 and len(results) == 1872, "chapter inventory")
    for row in results:
        mode, kind, declaration, usage = row["id"].split("/")
        inherited = (declaration if usage == "absent" else usage) == "true"
        check_chapter(row, mode, kind, inherited)
    print("Verified 1,872 chapter observations.")


def verify_mixed(folder, payload, rows):
    review29 = runpy.run_path(str(HERE.parent / "remaining-29-review/replay.py"))
    groups = read(payload / "audit196.input.json")
    selected = review29["remaining"](groups, rows)
    trials = list(review29["controls"](selected))
    expected = {r["id"]: r for r in read(review29["HERE"] / "review.json") if "assessments" in r}
    key = "PopenContent/s3_4_1v11"
    source, = [g for g in selected if g["id"] == key]
    probe = deepcopy(next(t for t in trials if t["id"] == "child/" + key))
    probe["id"] = "original/" + key
    probe["documents"] = source["documents"]
    trials.append(probe)
    expected[probe["id"]] = expected["child/" + key]
    (folder / "mixed.input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "mixed.input.json", "mixed.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "mixed.output.json")
    review29["verify"](trials, results)
    check(len(results) == 444, "mixed sequence inventory")
    for row in results:
        if row["id"].endswith("/" + chapters["KEY"]):
            check_chapter(row, "inline", "language", row["id"].startswith("declaration-only/"))
            continue
        if row["id"] == "append/" + errors["KEY"]:
            check_error(row, "explicit")
            continue
        if row["id"].endswith("/" + particles["KEY"]):
            maximum = int(row["id"].split("/")[0].split("-")[1])
            check_counts(row, maximum, maximum)
            continue
        record = expected[row["id"]]
        check(row["scalarCompile"] == record["outcome"] and
              row["scalarAssessment"] == record["assessments"][row["caseId"]], str(row))
    print("Verified 407 review controls and 37 mixed sequence observations.")


def verify(payload):
    baseline = read(HERE.parent / "conditional-error-alternative/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 106, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        target, = [r for r in rows if r["id"] == "CTA/cta0012"]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
              target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original cta0012 result")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected cta0012 gain.")
        with tempfile.TemporaryDirectory() as tmp_paths:
            recursive["verify_paths"](payload, Path(tmp_paths))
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
    version = "0.57.0-alpha.66.local"
    package = output / "ch66-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ch66-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ch66-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ch66-consumer/bin" / project / "release"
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
