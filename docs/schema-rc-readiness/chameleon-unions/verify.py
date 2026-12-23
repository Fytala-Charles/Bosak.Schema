"""Verify chameleon union and list projection and replay historical controls."""
import argparse
from functools import cache
from unittest.mock import patch
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
# Earlier verifiers load overlapping sets of the same scripts. Load each
# module once during setup, then restore normal execution for every replay.

with patch.object(runpy, "run_path", cache(runpy.run_path)):
    history = runpy.run_path(str(HERE.parent / "chained-complex-imports/verify.py"))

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


def verify_unions(folder, payload):
    diagnostic = runpy.run_path(str(HERE.parent / "chameleon-union-review/replay.py"))
    report = read(diagnostic["HERE"] / "review.json")
    diagnostic["validate"](report)
    expected = {r["id"]: r for r in report if "assessments" in r}
    groups = read(payload / "audit196.input.json")
    trials = [t for g in groups if g["id"] in diagnostic["KEYS"] for t in diagnostic["controls"](g)]
    for key in expected:
        if key.endswith("/include"):
            expected[key] = expected[key.removesuffix("/include") + "/aligned"]
    (folder / "unions.input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "unions.input.json", "unions.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "unions.output.json")
    diagnostic["verify"](trials, results)
    check(len({(r["id"], r["caseId"]) for r in results}) == len(results) == 1116, "union inventory")
    for row in results:
        record = expected[row["id"]]
        check(row["scalarCompile"] == record["outcome"] and
              row["scalarAssessment"] == record["assessments"][row["caseId"]], str(row))

    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        for binary in folder.glob("Bosak.*.dll"):
            shutil.copyfile(binary, work / binary.name)
        traces = diagnostic["trace"](trials, work)
        for trial, trace in zip(trials, traces, strict=True):
            record = expected[trial["id"]]
            check(trace["id"] == trial["id"] and all(trace[k] == record[k]
                  for k in ("outcome", "phase", "reason")), str(trace))
        probes = []
        values = {}
        for trial in trials:
            key = trial["id"]
            if "values" in expected[key]:
                items = expected[key]["values"]
                probes.append(dict(trial, cases=[c for c in trial["cases"] if c["id"] in items]))
                values.update({key + "/" + k: v for k, v in items.items()})
        # Keep each host invocation within the original diagnostic watchdog.
        check(len(probes) == 62, "admitted union variants")
        actual = {}
        for start in range(0, len(probes), 16):
            batch = work / str(start)
            batch.mkdir()
            for binary in [work / "Trace.csproj", *work.glob("Bosak.*.dll")]:
                shutil.copyfile(binary, batch / binary.name)
            actual.update(diagnostic["typed_reads"](probes[start:start + 16], batch))
        check(actual == values, "union values")
    print(f"Verified 1,116 union controls and {len(values)} typed reads with both XML exports.")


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
    attribute_checks = notation_checks = chain_checks = 0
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
        elif key == "absolute/MS-Element2006-07-15/elemZ009" and label == "MS-Element2006-07-15/elemZ009/elemZ009.v":
            check(old == ("Unsupported", None) and actual == ("Valid", "Valid"), str(row))
            chain_checks += 1
        else:
            check(old == actual, str(row))
    check(chain_checks == notation_checks == attribute_checks == 1 and not gains and len(changed) == 24 and len(results) == 62, "review inventory")
    print("Verified 62 controls including 24 choice observations and eight historical import observations.")


def verify(payload):
    baseline = read(HERE.parent / "chained-complex-imports/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 116, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        for name in ("stZ071", "stZ074"):
            target, = [r for r in rows if r["id"] == "MS-SimpleType2006-07-15/" + name]
            check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
                  target["scalarAssessment"] == target["nodeAssessment"] == "Valid", name)
            target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,595 unchanged results and the two expected union gains.")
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
    version = "0.57.0-alpha.76.local"
    package = output / "cu76-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "cu76-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "cu76-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "cu76-consumer/bin" / project / "release"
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
