"""Bind the ordered attribute suffix replay to the restored local package and both test hosts."""
import argparse
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import zipfile

import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
helpers = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
read, check = helpers["read"], helpers["check"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def verify_suffixes(folder, payload):
    groups = read(payload / "audit196.input.json")
    original, = [g for g in groups if g["id"] == "Assert/assert_015"]
    trial = deepcopy(original)
    trial.update(original=False, cases=[])
    expected = {}
    for count in (None, "1", "2", "+002", "3"):
        for keys in (("val2", "val10"), ("val10", "val2"), ("val1", "val1"),
                     ("val1", None), ("val1", "val0"), ("val1", "val123456789012345678")):
            for value in ("2", "3", "0"):
                key = str(len(expected))
                size = "" if count is None else f' x_count="{count}"'
                items = "".join(f'<x a="{k}">{value}</x>' if k else f"<x>{value}</x>" for k in keys)
                xml = f"<Example{size}>{items}</Example>"
                trial["cases"].append(dict(id=key, instance=xml, expected="probe"))
                valid = count in ("2", "+002") and keys == ("val2", "val10") and value == "2"
                expected[key] = "Valid" if valid else "Invalid"
    source = folder / "suffix.input.json"
    source.write_text(json.dumps([trial]), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", source.name, "suffix.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "suffix.output.json")
    runpy.run_path(str(HERE.parent / "remaining-42-review/replay.py"))["verify"]([trial], results)
    check(len(results) == len(expected) == 90, "suffix inventory")
    for row in results:
        check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
              row["scalarAssessment"] == row["nodeAssessment"] == expected[row["caseId"]], str(row))
    print("Verified 90 count, suffix and integer controls.")


def verify_simple_content(folder, payload):
    groups = read(payload / "audit196.input.json")
    original, = [g for g in groups if g["id"] == "Assert/assert_016"]
    tools = runpy.run_path(str(HERE.parent / "remaining-42-review/replay.py"))
    trials, expected = [], {}
    for literal in ("Element", "ment A", "Case"):
        trial = deepcopy(original)
        trial.update(id=literal, original=False, cases=[])
        uri = trial["rootUri"]
        check("contains($value, 'Element')" in trial["documents"][uri], "source expression")
        trial["documents"][uri] = trial["documents"][uri].replace("'Element'", f"'{literal}'")
        for value in (None, "0", "-2147483648", "2147483647", "2147483648", "bad"):
            for text in ("Element A", "Case", "element a", ""):
                key = str(len(trial["cases"]))
                attr = "" if value is None else f' a="{value}"'
                trial["cases"].append(dict(id=key, instance=f"<A{attr}>{text}</A>", expected="probe"))
                valid = value in ("0", "-2147483648", "2147483647") and literal in text
                expected[literal, key] = "Valid" if valid else "Invalid"
        trials.append(trial)
    source = folder / "simple.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", source.name, "simple.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "simple.output.json")
    tools["verify"](trials, results)
    check(len(results) == len(expected) == 72, "simple-content inventory")
    for row in results:
        check(row["scalarCompile"] == "Valid" and
              row["scalarAssessment"] == expected[row["id"], row["caseId"]], str(row))
    print("Verified 72 simple-content controls.")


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
    prior = read(HERE.parent / "simple-content-assertions/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 97, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != prior[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        target, = [r for r in rows if r["id"] == "Assert/assert_015"]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
              target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original assert_015 result")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected assert_015 gain.")
        verify_suffixes(folder, payload)
        paired, = [r for r in rows if r["id"] == "Assert/assert_016"]
        paired.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        verify_simple_content(folder, payload)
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
    version = "0.57.0-alpha.55.local"
    package = output / "ordsuf-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ordsuf-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ordsuf-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ordsuf-consumer/bin" / project / "release"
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
