"""Bind the QName assertion replay to the restored local package and both test hosts."""
import argparse
from copy import deepcopy
from xml.dom import minidom
import hashlib
import json
from pathlib import Path
import zipfile
import xml.etree.ElementTree as ET

import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
helpers = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
read, check = helpers["read"], helpers["check"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def verify_assertions(folder, payload, rows):
    groups = read(payload / "audit196.input.json")
    tools = runpy.run_path(str(HERE.parent / "remaining-42-review/replay.py"))
    tools["verify"](groups, rows)
    qname_row, = [r for r in rows if r["id"] == "Assert/assert024"]
    check(qname_row["expected"] == "valid" and qname_row["scalarCompile"] ==
          qname_row["scalarAssessment"] == "Valid", "original QName result")
    qname_row.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
    identity = "ID_IDREF/s3_3_4ii24"
    target, = [r for r in rows if r["id"] == identity]
    check(target["expected"] == "invalid" and target["scalarCompile"] == "Valid" and
          target["scalarAssessment"] == "Invalid", "original IDREF result")


    trials = []
    expected = {}
    original, = [g for g in groups if g["id"] == identity]
    for key in ("abc", "zxc"):
        for ref in ("abc", "zxc"):
            trial = deepcopy(original)
            name = f"identity/{key}/{ref}"
            trial.update(id=name, original=False, cases=[])
            uri = trial["rootUri"]
            trial["documents"][uri] = trial["documents"][uri].replace(
                "@id_attr = 'abc'", f"@id_attr = '{key}'").replace("@idref_attr = 'zxc'", f"@idref_attr = '{ref}'")
            for supplied_id in (None, "abc", "zxc"):
                for supplied_ref in (None, "abc", "zxc"):
                    attrs = "".join(f' {n}="{v}"' for n, v in (
                        ("id_attr", supplied_id), ("idref_attr", supplied_ref)) if v is not None)
                    label = f"{supplied_id}/{supplied_ref}"
                    trial["cases"].append(dict(id=label, instance=f"<root{attrs}/>", expected="probe"))
                    valid = (supplied_id or "zxc") == key == ref == (supplied_ref or "zxc")
                    expected[name, label] = ("Valid", "Valid" if valid else "Invalid")
            trials.append(trial)

    qname, = [g for g in groups if g["id"] == "Assert/assert024"]
    for limit in ("1", "2", "16", "unbounded"):
        for asserted in (True, False):
            trial = deepcopy(qname)
            name = f"qname/{limit}/{asserted}"
            trial.update(id=name, original=False)
            uri = trial["rootUri"]
            doc = minidom.parseString(trial["documents"][uri])
            xs = "http://www.w3.org/2001/XMLSchema"
            rule, = [e for e in doc.getElementsByTagNameNS(xs, "element") if e.getAttribute("name") == "Rule"]
            rule.setAttribute("maxOccurs", limit)
            if not asserted:
                assertion, = doc.getElementsByTagNameNS(xs, "assert")
                assertion.parentNode.removeChild(assertion)
            trial["documents"][uri] = doc.toxml()
            trial["cases"][0]["expected"] = "probe"
            for label, content in (("alias", '<Rule xmlns:q="urn:other" name="q:element"/>'),
                                   ("mixed", '<Rule name="xsd:element"/><Rule name="xsd:attribute"/>'),
                                   ("missing", "<Rule/>")):
                trial["cases"].append(dict(id=label, instance=f'<Test xmlns:xsd="{xs}">{content}</Test>', expected="probe"))
            for case in trial["cases"]:
                valid = case["id"] != "missing" and (case["id"] != "mixed" or limit != "1")
                if asserted:
                    valid = case["id"] == qname_row["caseId"]
                expected[name, case["id"]] = (("Unsupported", None) if not asserted and limit == "unbounded"
                                              else ("Valid", "Valid" if valid else "Invalid"))
            trials.append(trial)

    source = folder / "assertions.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", source.name, "assertions.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "assertions.output.json")
    tools["verify"](trials, results)
    check(len(results) == len(expected) == 68, "assertion inventory")
    for row in results:
        check((row["scalarCompile"], row["scalarAssessment"]) == expected[row["id"], row["caseId"]], str(row))
    print("Verified 36 identity comparisons and 32 QName controls.")


def verify(payload):
    prior = read(HERE.parent / "identity-attribute-assertions/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 92, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != prior[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        verify_assertions(folder, payload, rows)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected QName gain.")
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
    version = "0.57.0-alpha.50.local"
    package = output / "qn-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "qn-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "qn-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "qn-consumer/bin" / project / "release"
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
