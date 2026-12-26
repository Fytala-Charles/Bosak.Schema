"""Verify the original purchase order gain and replay the prior open022 controls."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
history = runpy.run_path(str(HERE.parent / "transitive-anytype/verify.py"))
review = runpy.run_path(str(HERE.parent / "open022-review/replay.py"))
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


verify_single = history["verify_single"]
verify_wildcard = history["verify_wildcard"]


verify_group = history["verify_group"]


verify_member = history["verify_member"]


verify_transitive = history["verify_transitive"]


def verify_open(folder, payload, rows):
    groups = read(payload / "audit196.input.json")
    review["verify"](groups, rows)
    saved = read(review["HERE"] / "review.json")
    review["validate"](saved)
    source, = [g for g in groups if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    expected = {r["id"]: r for r in saved[1:]}
    # The existing empty open base supplies independent expected assessments and values.
    for variant in ("original", "default", "other", "wider", "strict", "suffix", "suffix-other",
                    "suffix-wider", "suffix-strict", "suffix-skip", "closed", "absent"):
        key = "original/" + variant
        check(expected[key]["outcome"] == "Unsupported", key)
        reference = {"original": "suffix", "default": "suffix", "other": "suffix-other",
                     "wider": "suffix-wider", "strict": "suffix-strict"}.get(variant, variant)
        record = dict(expected["default/" + reference], id=key)
        if variant in ("other", "wider", "strict"):
            record["reason"] = record["reason"].replace("suffix", "interleave")
        expected[key] = record
    (folder / "open.input.json").write_text(json.dumps(trials), encoding="utf-8")
    results = review["compare"](folder, "open.input.json", "open.output.json")
    review["verify"](trials, results)
    check(len({(r["id"], r["caseId"]) for r in results}) == len(results) == 2550, "open inventory")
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
        check(len(values) == 77 and sum(map(len, values.values())) == 200, "typed inventory")
        # Keep each batch within the original typed reader watchdog.
        actual = {}
        for start in range(0, len(probes), 12):
            batch = work / f"batch-{start}"
            batch.mkdir()
            for binary in work.glob("Bosak.*.dll"):
                shutil.copyfile(binary, batch / binary.name)
            shutil.copyfile(work / "Trace.csproj", batch / "Trace.csproj")
            actual.update(review["prior"]["typed_reads"](probes[start:start + 12], batch))
        check(actual == values, "child values")
    print("Verified 2,550 observations, 200 child values and 77 exports in both sessions.")


def verify(payload, *, next_gain=None, additional_gains=()):
    baseline = read(HERE.parent / "transitive-anytype/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 126 + int(next_gain is not None) + len(additional_gains), "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        for check_gain in additional_gains:
            rows = check_gain(folder, payload, rows, outputs)
        if next_gain is not None:
            rows = next_gain(folder, payload, rows, outputs)
        previous = read(HERE.parent / "order-address-rule/package-replay.json")["outputs"]
        check({k for k in outputs if outputs[k] != previous[k]} == {"audit196"}, "non-order drift")
        order_row, = [r for r in rows if r["id"] == "Assert/assert_019"]
        check(order_row["caseId"] == "Assert/assert_019/assert_019_2" and order_row["expected"] == "valid"
              and order_row["scalarCompile"] == order_row["nodeCompile"] == "Valid"
              and order_row["scalarAssessment"] == order_row["nodeAssessment"] == "Valid", "original order")
        print("Original order passed in both sessions.")
        # Reconstruct the prior input to the historical comparison chain in memory only.
        order_row.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        before = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(before).hexdigest() == previous["audit196"], "other audit drift")
        print("Verified 1,596 unchanged outcomes and the original assert_019 gain.")
        verify_open(folder, payload, rows)
        target, = [r for r in rows if r["id"] == review["KEY"]]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid"
              and target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original verdict")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified the earlier open022 gain.")
        verify_transitive(folder, payload, rows)
        transitive, = [r for r in rows if r["id"] == history["review"]["KEY"]]
        transitive.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_member(folder, payload, rows)
        member, = [r for r in rows if r["id"] == history["history"]["review"]["KEY"]]
        member.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_group(folder, payload, rows)
        group, = [r for r in rows if r["id"] == "MS-Group2006-07-15/groupB010v"]
        group.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_wildcard(folder, payload, rows)
        wildcard, = [r for r in rows if r["id"] == "wildcard/s3_10_1v02"]
        wildcard.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_particles_db(folder, payload, rows)
        pair, = [r for r in rows if r["id"] == "MS-Particles2006-07-15/particlesDb006"]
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
