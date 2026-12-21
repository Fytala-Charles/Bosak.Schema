"""Verify recursive path behavior against the qualified package and historical replays."""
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
review = runpy.run_path(str(HERE.parent / "recursive-subtree-review/verify.py"))
read, check, helpers, DLL = (prior[k] for k in ("read", "check", "helpers", "DLL"))


def verify_paths(payload, folder):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]["binaries"]
    for name, expected in pin.items():
        check(digest(payload / name) == expected, name)
        shutil.copyfile(payload / name, folder / name)
    shutil.copyfile(helpers["ROOT"] / DLL, folder / DLL.name)
    audit = payload / "audit196.input.json"
    check(digest(audit) == "0daca516b77c400357d9ce003457c30c96cf112ef5d0d973959d8373ce4696c6", "audit input")
    source, = [g for g in read(audit) if g["id"] == "assertion/d4_3_15ii32"]
    trials = list(review["variants"](source))
    expected = read(review["HERE"] / "review.json")
    for row in expected:
        if row["id"].startswith("recursive/"):
            check(row["outcome"] == "Unsupported", "prior recursive refusal")
            verdict = "Invalid" if row["id"].endswith("/absolute") else "Valid"
            row.update(outcome="Valid", phase=None, reason=None,
                       assessments={"assertion/d4_3_15ii32/d4_3_15ii32i": verdict})
    for mode in ("relative", "absolute"):
        key = "finite/" + mode
        baseline, = [r for r in expected if r["id"] == key]
        check(baseline["outcome"] == "Unsupported", key)
        baseline.update(outcome="Valid", phase=None, reason=None,
                        assessments={"zero": "Invalid", "one": "Valid" if mode == "relative" else "Invalid",
                                     "wrong": "Invalid"})
        trial, = [g for g in review["variants"](source) if g["id"] == key]
        uri = trial["rootUri"]
        check("eq 1" in trial["documents"][uri], "threshold drift")
        trial["documents"][uri] = trial["documents"][uri].replace("eq 1", "eq 0")
        trial["id"] += "/zero"
        trials.append(trial)
        expected.append(dict(id=trial["id"], outcome="Valid", phase=None, reason=None,
                             assessments={"zero": "Valid" if mode == "relative" else "Invalid",
                                          "one": "Invalid", "wrong": "Invalid"}))
    (folder / "input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "input.json", "output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "output.json")
    review["tools"]["verify"](trials, results)
    check(len(results) == 21, "path inventory")
    host = folder / "trace"
    host.mkdir()
    for binary in folder.glob("Bosak.*.dll"):
        shutil.copyfile(binary, host / binary.name)
    traces = review["tools"]["trace"](trials, host)
    for trial, trace in zip(trials, traces, strict=True):
        records = [r for r in results if r["id"] == trial["id"]]
        check(trace["id"] == trial["id"] and all(r["scalarCompile"] == trace["outcome"] for r in records),
              "trace mismatch")
        trace["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in records}
    check(traces == expected, "unexpected path results")
    print("Verified 21 path observations in both sessions, including six recursive variants.")


def verify_metadata(folder, payload):
    prior = HERE.parent / "current-date-child-assertion"
    review = runpy.run_path(str(prior / "verify.py"))["review"]
    expected = read(prior / "review.json")
    changed = {"original/VC/vc_005", "no-min/VC/vc_005"}
    for row in expected:
        if row["id"] in changed:
            check(row["outcome"] == "Unsupported" and row["phase"] == "assembly", "prior refusal")
            row.update(outcome="Valid", phase=None, reason=None, assessments={"VC/vc_005/vc_005_2": "Invalid"})
            changed.remove(row["id"])
    check(not changed, "missing metadata controls")
    changed = {mode + "/Assert/assert_026" for mode in ("original", "no-notes", "bounded")}
    for row in expected:
        if row["id"] in changed:
            check(row["outcome"] == "Unsupported", "prior order refusal")
            row.update(outcome="Valid", phase=None, reason=None, assessments={"Assert/assert_026/assert_026_2": "Valid"})
            changed.remove(row["id"])
    paired, = [r for r in expected if r["id"] == "original/Assert/assert_016"]
    check(paired["outcome"] == "Unsupported", "prior simple-content refusal")
    paired.update(outcome="Valid", phase=None, reason=None, assessments={"Assert/assert_016/assert_016_2": "Valid"})
    for mode in ("original", "no-notes", "bounded"):
        suffix, = [r for r in expected if r["id"] == mode + "/Assert/assert_015"]
        check(suffix["outcome"] == "Unsupported", "prior suffix refusal")
        suffix.update(outcome="Valid", phase=None, reason=None, assessments={"Assert/assert_015/assert_015_2": "Valid"})
    for mode, verdict in (("original", "Invalid"), ("no-assert", "Valid")):
        tree, = [r for r in expected if r["id"] == mode + "/assertion/d4_3_15ii32"]
        check(tree["outcome"] == "Unsupported", "prior recursive refusal")
        tree.update(outcome="Valid", phase=None, reason=None,
                    assessments={"assertion/d4_3_15ii32/d4_3_15ii32i": verdict})
    check(not changed and review(folder, payload) == expected, "six-case drift")

    groups = read(payload / "audit196.input.json")
    original, = [g for g in groups if g["id"] == "VC/vc_005"]
    tools = runpy.run_path(str(HERE.parent / "remaining-42-review/replay.py"))
    trials = []
    outcomes = {}
    for digits in ("maxversion", "maxVersion"):
        for parity in ("minversion", "minVersion"):
            trial = deepcopy(original)
            key = digits + "/" + parity
            trial.update(id=key, original=False, cases=[])
            uri = trial["rootUri"]
            text = trial["documents"][uri]
            check('vc:maxversion="1.0"' in text and 'vc:minversion="1.0"' in text, "source metadata")
            trial["documents"][uri] = text.replace('vc:maxversion="1.0"', f'vc:{digits}="1.0"').replace(
                'vc:minversion="1.0"', f'vc:{parity}="2.0"')
            for n in (0, 300, 301, 1000, 1001):
                trial["cases"].append(dict(id=str(n), instance=f"<test>{n}</test>", expected="probe"))
                valid = n > 0 and (digits == "maxVersion" or n < 1000) and (parity == "minVersion" or n % 2 == 0)
                outcomes[key, str(n)] = "Valid" if valid else "Invalid"
            trials.append(trial)
    source = folder / "metadata.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", source.name, "metadata.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "metadata.output.json")
    tools["verify"](trials, results)
    check(len(results) == 20, "metadata case count")
    for row in results:
        check(row["scalarCompile"] == "Valid" and
              row["scalarAssessment"] == outcomes[row["id"], row["caseId"]], str(row))
    print("Verified 32 review observations and 20 case-sensitive metadata controls.")


def verify(payload):
    baseline = read(HERE.parent / "finite-attribute-paths/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 98, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == baseline.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != baseline[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        target, = [r for r in rows if r["id"] == "assertion/d4_3_15ii32"]
        check(target["expected"] == "invalid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
              target["scalarAssessment"] == target["nodeAssessment"] == "Invalid", "original d4_3_15ii32 result")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == baseline["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected d4_3_15ii32 gain.")
        with tempfile.TemporaryDirectory() as tmp_paths:
            verify_paths(payload, Path(tmp_paths))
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
        verify_metadata(folder, payload)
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
    version = "0.57.0-alpha.57.local"
    package = output / "rpath-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "rpath-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "rpath-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "rpath-consumer/bin" / project / "release"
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
