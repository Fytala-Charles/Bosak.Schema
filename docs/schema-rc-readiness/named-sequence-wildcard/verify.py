"""Verify named sequence wildcard exclusions and replay prior package controls."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
history = runpy.run_path(str(HERE.parent / "particlesdb006/verify.py"))
review = runpy.run_path(str(HERE.parent / "s3-10-1v02-review/replay.py"))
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


verify_particles_db = history["verify_particles_db"]


def verify_single(folder, payload):
    review25 = runpy.run_path(str(HERE.parent / "remaining-25-review/replay.py"))
    report = read(review25["HERE"] / "review.json")
    review25["validate"](report)
    expected = {r["id"]: r for r in report if "assessments" in r}
    trials = list(review25["controls"](read(payload / "audit196.input.json")))
    (folder / "single.input.json").write_text(json.dumps(trials), encoding="utf-8")
    results = review["compare"](folder, "single.input.json", "single.output.json")
    # This earlier matrix contains the original wildcard with eight child
    # shapes at zero, one and two occurrences. Preserve the old receipt.
    key = "wildcard/named/exclude/repeated"
    check(expected[key]["outcome"] == "Unsupported", key)
    expected[key] = dict(outcome="Valid", assessments={
        f"{label}-{count}": "Valid" if count and label in ("b", "d", "unknown", "foreign") else "Invalid"
        for label in ("a", "b", "c", "d", "invalid", "unknown", "excluded", "foreign")
        for count in (0, 1, 2)})
    review25["verify"](trials, results)
    check(len(trials) == 14 and len(results) == 616, "review inventory")
    single = {}
    for row in results:
        key = row["id"]
        if key == "float/single":
            single[row["caseId"]] = row["scalarAssessment"]
            key = "float/duplicate"
        record = expected[key]
        check(row["scalarCompile"] == record["outcome"] and
              row["scalarAssessment"] == record["assessments"][row["caseId"]], str(row))
    check(len(single) == 94 and single == expected["float/duplicate"]["assessments"], "singleton drift")
    print("Verified 94 single-entry outcomes and 24 wildcard outcomes and 498 unchanged controls.")


def verify_bindings(folder, source):
    uri = source["rootUri"]
    schema = source["documents"][uri]
    fixture = source["cases"][0]["instance"]
    variants = []
    expected = {}
    for key, token, binding, verdict in (
        ("inherited", "a:b", "", "Invalid"),
        ("rebound", "a:b", ' xmlns:a="other"', "Valid"),
        ("alias", "p:b", ' xmlns:p="a"', "Invalid"),
    ):
        xml = schema.replace('notQName="a:a b a:c"', f'notQName="{token}"{binding}')
        variants.append(dict(source, id=key, original=False, documents={uri: xml},
                             cases=[dict(id="fixture", instance=fixture, expected="probe")]))
        expected[key, "fixture"] = verdict
    cases = []
    for count, verdict in ((0, "Invalid"), (16, "Valid"), (17, "Unsupported")):
        xml = '<root xmlns="a">' + "<b>1</b>" * count + "</root>"
        cases.append(dict(id=str(count), instance=xml, expected="probe"))
        expected["bounds", str(count)] = verdict
    variants.append(dict(source, id="bounds", cases=cases, original=False))
    (folder / "bindings.input.json").write_text(json.dumps(variants), encoding="utf-8")
    rows = review["compare"](folder, "bindings.input.json", "bindings.output.json")
    review["verify"](variants, rows)
    for row in rows:
        key = (row["id"], row["caseId"])
        check(row["scalarCompile"] == "Valid" and row["scalarAssessment"] == expected.pop(key), str(row))
    check(not expected, "missing binding or capacity control")


def verify_wildcard(folder, payload, rows):
    groups = read(payload / "audit196.input.json")
    review["verify"](groups, rows)
    saved = read(review["HERE"] / "review.json")
    review["validate"](saved)
    source, = [g for g in groups if g["id"] == review["KEY"]]
    verify_bindings(folder, source)
    trials = list(review["controls"](source))
    expected = {r["id"]: r for r in saved[1:]}
    for mode in ("relative", "absolute", "target-only", "list-only"):
        key = "named/many/both/" + mode
        old = expected[key]
        check(old["outcome"] == "Unsupported", key)
        valid = {"b", "d", "alias", "unknown", "other", "local", "pair", "repeat"}
        values = {"b": ["Integer/1"], "d": ["Integer/7"], "alias": ["Integer/1"],
                  "repeat": ["Integer/1", "Integer/2"], "pair": ["Integer/4", "Integer/2"]}
        if mode in ("relative", "list-only"):
            valid.add("fixture")
            values["fixture"] = ["Integer/1"]
        assessments = {case: "Valid" if case in valid else "Invalid" for case in old["assessments"]}
        expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None,
                             assessments=assessments, values=values)
    (folder / "wildcard.input.json").write_text(json.dumps(trials), encoding="utf-8")
    results = review["compare"](folder, "wildcard.input.json", "wildcard.output.json")
    review["verify"](trials, results)
    check(len({(r["id"], r["caseId"]) for r in results}) == len(results) == 1584, "wildcard inventory")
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
        check(len(values) == 33 and sum(map(len, values.values())) == 41, "typed inventory")
        check(review["prior"]["typed_reads"](probes, work) == values, "child values")
    print("Verified 1,584 observations, 41 ordered child values and 33 exports in both sessions.")


def verify(payload):
    baseline = read(HERE.parent / "particlesdb006/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 121, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        verify_wildcard(folder, payload, rows)
        target, = [r for r in rows if r["id"] == review["KEY"]]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid"
              and target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original verdict")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,596 unchanged outcomes and the original s3_10_1v02 gain.")
        verify_particles_db(folder, payload, rows)
        pair, = [r for r in rows if r["id"] == history["review"]["KEY"]]
        pair.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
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
    version = "0.57.0-alpha.81.local"
    package = output / "wc81-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "wc81-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "wc81-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "wc81-consumer/bin" / project / "release"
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
