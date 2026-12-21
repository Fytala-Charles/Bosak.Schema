"""Bind the ascending integer replay to the restored local package and both test hosts."""
import argparse
from copy import deepcopy
from xml.dom import minidom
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


def verify_order(folder, payload):
    groups = read(payload / "audit196.input.json")
    original, = [g for g in groups if g["id"] == "Assert/assert_026"]
    tools = runpy.run_path(str(HERE.parent / "remaining-42-review/replay.py"))
    trials, expected = [], {}
    for limit in ("5", "unbounded"):
        for annotated in (True, False):
            trial = deepcopy(original)
            key = f"{limit}/{annotated}"
            trial.update(id=key, original=False, cases=[])
            uri = trial["rootUri"]
            doc = minidom.parseString(trial["documents"][uri])
            xs = "http://www.w3.org/2001/XMLSchema"
            particle, = [e for e in doc.getElementsByTagNameNS(xs, "element") if e.getAttribute("name") == "y"]
            particle.setAttribute("maxOccurs", limit)
            if not annotated:
                for note in doc.getElementsByTagNameNS(xs, "annotation"):
                    note.parentNode.removeChild(note)
            trial["documents"][uri] = doc.toxml()
            for items in ([], [2], [2, 4, 6, 8, 10], [10, 8], [2, 4, 4], [2, 6, 4], [2, 3, 4], [0, 2],
                          [8, 10], list(range(2, 34, 2)), list(range(2, 36, 2))):
                label = str(items)
                content = "".join(f"<y>{item}</y>" for item in items)
                xml = f'<s:x xmlns:s="http://www.example.org">{content}</s:x>'
                trial["cases"].append(dict(id=label, instance=xml, expected="probe"))
                valid = items and items == sorted(set(items)) and all(i > 0 and i % 2 == 0 for i in items)
                if limit == "5" and len(items) > 5:
                    outcome = "Invalid"
                elif len(items) > 16:
                    outcome = "Unsupported"
                else:
                    outcome = "Valid" if valid else "Invalid"
                expected[key, label] = outcome
            trials.append(trial)
    source = folder / "order.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", source.name, "order.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "order.output.json")
    tools["verify"](trials, results)
    check(len(results) == len(expected) == 44, "order controls")
    for row in results:
        check(row["scalarCompile"] == "Valid" and
              row["scalarAssessment"] == expected[row["id"], row["caseId"]], str(row))
    print("Verified 44 annotated and unannotated order controls.")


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
    prior = read(HERE.parent / "totaldigits-version-metadata/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 95, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != prior[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        target, = [r for r in rows if r["id"] == "Assert/assert_026"]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] == "Valid" and
              target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original assert_026 result")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected assert_026 gain.")
        verify_order(folder, payload)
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
    version = "0.57.0-alpha.53.local"
    package = output / "ascseq-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ascseq-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ascseq-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ascseq-consumer/bin" / project / "release"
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
