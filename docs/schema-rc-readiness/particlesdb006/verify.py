"""Verify namespace-sensitive pairs, optional choices and prior package controls."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
history = runpy.run_path(str(HERE.parent / "local-string-unique/verify.py"))
review = runpy.run_path(str(HERE.parent / "particlesdb006-review/replay.py"))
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


verify_boolean = history["verify_boolean"]


verify_fields = history["verify_fields"]


def verify_particles_db(folder, payload, rows):
    groups = read(payload / "audit196.input.json")
    review["verify"](groups, rows)
    saved = read(review["HERE"] / "review.json")
    review["validate"](saved)
    source, = [g for g in groups if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    expected = {r["id"]: r for r in saved[1:]}
    # Reuse the independently measured local pair and optional group as oracles.
    for abstract in ("explicit", "implicit"):
        for unused in ("both", "choice", "foo", "neither"):
            retained = "foo" if unused in ("both", "foo") else "neither"
            for library in ("same", "different", "empty", "local"):
                key = f"{abstract}/{unused}/{library}"
                expected[key] = expected[f"{abstract}/{retained}/local"]
    expected["reference/alias"] = expected["local/alias"]
    expected["reference/unbound"]["reason"] = "Undefined type prefix."
    for key in expected:
        if key.startswith("choice/"):
            _, mode, branch, owner = key.split("/")
            if branch == "nullable":
                branch = "optional-group"
            expected[key] = expected[f"choice/local/{branch}/{owner}"]
    # The untyped foo root retains the bound on foreign descendants when
    # their namespace has a global declaration in the supplied library.
    bare = {f"{abstract}/{shape}/{lib}" for abstract in ("explicit", "implicit")
            for shape in ("both", "foo") for lib in ("same", "different")}
    bare.update({"choice/same/required/unused", "choice/same/optional-group/unused"})
    for key in bare:
        record = expected[key]
        check(record["assessments"]["choice-foreign"] == "Valid", key)
        expected[key] = dict(record, assessments={**record["assessments"], "choice-foreign": "Unsupported"})
    (folder / "pair.input.json").write_text(json.dumps(trials), encoding="utf-8")
    results = review["compare"](folder, "pair.input.json", "pair.output.json")
    review["verify"](trials, results)
    check(len({(r["id"], r["caseId"]) for r in results}) == len(results) == 2052, "pair inventory")
    for result in results:
        record = expected[result["id"]]
        check(result["scalarCompile"] == record["outcome"] and
              result["scalarAssessment"] == record["assessments"][result["caseId"]], str(result))
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        for binary in folder.glob("Bosak.*.dll"):
            shutil.copyfile(binary, work / binary.name)
        traces = review["trace"](trials, work)
        probes = []
        values = {}
        for trial, trace in zip(trials, traces, strict=True):
            key = trial["id"]
            record = expected[key]
            check(trace["id"] == key and all(trace[k] == record[k] for k in ("outcome", "reason", "phase")), key)
            if "values" in record:
                items = record["values"]
                probes.append(dict(trial, cases=[case for case in trial["cases"] if case["id"] in items]))
                values.update({key + "/" + case: v for case, v in items.items()})
        check(len(values) == 152 and sum(map(len, values.values())) == 302, "typed inventory")
        check(review["typed_reads"](probes, work) == values, "child values")
    print("Verified 2,052 observations, 302 ordered child values and 152 exports in both sessions.")


def verify(payload):
    baseline = read(HERE.parent / "local-string-unique/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 120, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        verify_particles_db(folder, payload, rows)
        target, = [r for r in rows if r["id"] == review["KEY"]]
        check(target["expected"] == "invalid" and target["scalarCompile"] == target["nodeCompile"] == "Valid"
              and target["scalarAssessment"] == target["nodeAssessment"] == "Invalid", "original verdict")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,596 unchanged outcomes and the original particlesDb006 gain.")
        verify_fields(folder, payload, rows)
        fields, = [r for r in rows if r["id"] == "IdConstrDefs/fields00203m5"]
        fields.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_boolean(folder, payload, rows)
        boolean, = [r for r in rows if r["id"] == "ElemDecl/valueconstraint00402m5"]
        boolean.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_library(folder, payload, rows)
        address, = [r for r in rows if r["id"] == "MS-Additional2006-07-15/addB148"]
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
    version = "0.57.0-alpha.80.local"
    package = output / "pd80-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "pd80-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "pd80-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "pd80-consumer/bin" / project / "release"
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
