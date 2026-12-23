"""Verify Boolean simple content and replay historical package controls."""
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
history = runpy.run_path(str(HERE.parent / "addb148/verify.py"))
review = runpy.run_path(str(HERE / "review.py"))
read = history["read"]
check = history["check"]
helpers = history["helpers"]
DLL = history["DLL"]
prior = history["prior"]
recursive = history["recursive"]
previous_mixed = history["previous_mixed"]
particles = history["particles"]
verify_particles = history["verify_particles"]
errors = history["errors"]
verify_errors = history["verify_errors"]
chapters = history["chapters"]
verify_chapters = history["verify_chapters"]
verify_mixed = history["verify_mixed"]
verify_single = history["verify_single"]
verify_titles = history["verify_titles"]
verify_mixed_titles = history["verify_mixed_titles"]
verify_addresses = history["verify_addresses"]
verify_singleton = history["verify_singleton"]
verify_named_attributes = history["verify_named_attributes"]
verify_notations = history["verify_notations"]
verify_chain = history["verify_chain"]


verify_unions = history["verify_unions"]
verify_choice_history = history["verify_choice_history"]


verify_library = history["verify_library"]


def verify_boolean(folder, payload, rows):
    groups = read(payload / "audit196.input.json")
    review["verify"](groups, rows)
    first, *controls = read(HERE / "review.json")
    check(first["id"] == review["KEY"] and first["outcome"] == "Unsupported", "original review")
    prior = {r["id"]: r for r in controls}
    check(len(prior) == 30, "review counts")
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        for binary in folder.iterdir():
            if binary.suffix == ".dll" or binary.name.startswith("Compare."):
                shutil.copyfile(binary, work / binary.name)
        original, *records = review["observe"](groups, rows, work)
    check(original["outcome"] == "Valid" and original["expected"] == "valid", "original fixture")
    accepted = {"true": {"fixture", "true", "one", "padded", "attributed", "empty"},
                "zero": {"fixture", "false", "zero", "empty"},
                "free": {"fixture", "true", "one", "false", "zero", "padded", "attributed"}}
    for row in records:
        key = row["id"]
        if not key.startswith("boolean/implicit/"):
            check(row == prior[key], key)
            continue
        variant = key.split("/")[-1]
        check(prior[key]["outcome"] == "Unsupported", key)
        if variant in accepted:
            expected = {case: "Valid" if case in accepted[variant] else "Invalid"
                        for case in prior[key]["assessments"]}
            check(row["outcome"] == "Valid" and row["assessments"] == expected, key)
        else:
            check(row["outcome"] == ("Invalid" if variant == "invalid" else "Unsupported")
                  and row["phase"] == "compilation" and row["assessments"] == prior[key]["assessments"], key)
    print("Verified 360 Boolean and string controls in both sessions.")


def verify(payload):
    baseline = read(HERE.parent / "addb148/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 118, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        verify_boolean(folder, payload, rows)
        target, = [r for r in rows if r["id"] == review["KEY"]]
        check(target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original verdict")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,596 unchanged outcomes and the original valueconstraint00402m5 gain.")
        verify_library(folder, payload, rows)
        address, = [r for r in rows if r["id"] == history["review"]["KEY"]]
        address.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        for name in ("stZ071", "stZ074"):
            target, = [r for r in rows if r["id"] == "MS-SimpleType2006-07-15/" + name]
            check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
                  target["scalarAssessment"] == target["nodeAssessment"] == "Valid", name)
            target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        with tempfile.TemporaryDirectory() as tmp_paths:
            recursive["verify_paths"](payload, Path(tmp_paths))
        verify_unions(folder, payload)
        verify_chain(folder, payload)
        chain, = [r for r in rows if r["id"] == "MS-Element2006-07-15/elemZ009"]
        chain.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        notation, = [r for r in rows if r["id"] == "Notation/targetns00101m2"]
        notation.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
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
    version = "0.57.0-alpha.78.local"
    package = output / "bs78-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "bs78-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "bs78-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "bs78-consumer/bin" / project / "release"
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
