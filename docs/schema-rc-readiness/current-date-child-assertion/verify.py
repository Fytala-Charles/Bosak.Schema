"""Bind the current-date child replay to the restored local package and both test hosts."""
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


def review(folder, payload):
    groups = read(payload / "audit196.input.json")
    tools = runpy.run_path(str(HERE.parent / "remaining-42-review/replay.py"))
    xs = "http://www.w3.org/2001/XMLSchema"
    vc = "http://www.w3.org/2007/XMLSchema-versioning"
    trials = []
    variants = {
        "assertion/d4_3_15v13": ["original", "inline", "no-assert"],
        "assertion/d4_3_15ii32": ["original", "bounded", "no-assert"],
        "VC/vc_005": ["original", "no-version", "no-min", "no-max", "no-assert"],
        "Assert/assert_016": ["original", "no-facet", "no-assert", "neither"],
        "Assert/assert_026": ["original", "no-notes", "bounded", "neither"],
        "Assert/assert_015": ["original", "no-notes", "bounded", "neither"],
    }
    for key, modes in variants.items():
        source, = [g for g in groups if g["id"] == key]
        for mode in modes:
            trial = deepcopy(source)
            trial.update(id=mode + "/" + key, original=False)
            uri = trial["rootUri"]
            doc = minidom.parseString(trial["documents"][uri])

            def remove(tag):
                for element in doc.getElementsByTagNameNS(xs, tag):
                    element.parentNode.removeChild(element)

            if mode == "inline":
                owner = doc.getElementsByTagNameNS(xs, "element")[0]
                definition, = doc.getElementsByTagNameNS(xs, "complexType")
                definition.removeAttribute("name")
                owner.removeAttribute("type")
                owner.appendChild(definition)
            if mode in ("no-notes", "bounded", "neither"):
                remove("annotation")
            if mode == "bounded":
                for item in doc.getElementsByTagNameNS(xs, "element"):
                    if item.getAttribute("maxOccurs") == "unbounded":
                        item.setAttribute("maxOccurs", "5")
            if mode in ("no-version", "no-min", "no-max", "no-assert") and key == "VC/vc_005":
                for item in doc.getElementsByTagName("*"):
                    for attr in list(item.attributes.values()):
                        if attr.namespaceURI == vc and (mode in ("no-version", "no-assert") or
                                attr.localName == mode.removeprefix("no-") + "version"):
                            item.removeAttributeNode(attr)
            if mode in ("no-assert", "neither"):
                remove("assertion" if key == "VC/vc_005" else "assert")
            if mode in ("no-facet", "neither"):
                remove("assertion")
            if mode != "original":
                trial["documents"][uri] = doc.toxml()
            trial["cases"][0]["expected"] = "probe"
            if key == "assertion/d4_3_15v13":
                for label, date in (("earlier", "1999-12-31Z"), ("later", "2030-01-01Z"),
                                    ("bad", "2025-02-29")):
                    xml = f"<root><dateEle>{date}</dateEle></root>"
                    trial["cases"].append(dict(id=label, instance=xml, expected="probe"))
            trials.append(trial)
    source = folder / "six.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", source.name, "six.output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "six.output.json")
    tools["verify"](trials, results)
    check(len(trials) == 23 and len(results) == 32, "six-case inventory")
    with tempfile.TemporaryDirectory() as tmp:
        host = Path(tmp)
        for binary in folder.glob("Bosak.*.dll"):
            shutil.copyfile(binary, host / binary.name)
        traces = tools["trace"](trials, host)
    for trial, trace in zip(trials, traces, strict=True):
        records = [r for r in results if r["id"] == trial["id"]]
        check(trace["id"] == trial["id"] and all(r["scalarCompile"] == trace["outcome"] for r in records),
              "trace mismatch")
        trace["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in records}
        if trial["id"].endswith("/d4_3_15v13"):
            later = "Valid" if trial["id"].startswith("no-assert/") else "Invalid"
            check(list(trace["assessments"].values()) == ["Valid", "Valid", later, "Invalid"], str(trace))
    return traces


def verify(payload):
    prior = read(HERE.parent / "qname-attribute-assertions/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 93, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != prior[k]} == {"audit196"}, "frozen output drift")
        rows = read(folder / "audit196.json")
        target, = [r for r in rows if r["id"] == "assertion/d4_3_15v13"]
        check(target["expected"] == "valid" and target["scalarCompile"] == target["nodeCompile"] ==
              target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original date result")
        target.update(scalarCompile="Unsupported", nodeCompile="Unsupported", scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,596 unchanged results and the expected date gain.")
        check(review(folder, payload) == read(HERE / "review.json"), "six-case drift")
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
    version = "0.57.0-alpha.51.local"
    package = output / "dca-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "dca-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "dca-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "dca-consumer/bin" / project / "release"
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
