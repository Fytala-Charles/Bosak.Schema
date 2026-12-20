"""Separate xsd021 catalog, repeated choice and attribute wildcard behavior."""
import argparse
from copy import deepcopy
import hashlib
from itertools import product
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
from urllib.parse import urljoin
from xml.dom import minidom
from xml.etree import ElementTree as ET

HERE = Path(__file__).resolve().parent
TARGET = "suntest/xsd021"
BRANCHES = ("skipAny", "laxAny", "strictAny", "skipOther", "laxLocal", "strictLocal", "strictTarget", "skipBar")
ORIGINAL = "relative/both/full/" + TARGET


def check(condition, message):
    if not condition:
        raise ValueError(message)


def names(mode):
    return {key: ("urn:" + key if mode == "absolute" or mode == "imports" and key != "foo" else key)
            for key in ("foo", "bar", "zot")}


def schema_variant(source, mode, imports, shape):
    uri = source["rootUri"]
    documents = source["documents"]
    ns = names(mode)
    doc = minidom.parseString(documents[uri])
    doc.documentElement.setAttribute("targetNamespace", ns["foo"])
    output = {}
    for link in list(doc.getElementsByTagName("import")):
        name = link.getAttribute("namespace")
        if imports not in ("both", name):
            link.parentNode.removeChild(link)
            continue
        path = urljoin(uri, link.getAttribute("schemaLocation"))
        library = minidom.parseString(documents[path])
        link.setAttribute("namespace", ns[name])
        library.documentElement.setAttribute("targetNamespace", ns[name])
        output[path] = library.toxml()

    choice, = doc.getElementsByTagName("choice")
    branches = {child.getAttribute("name"): child for child in choice.childNodes if child.nodeType == child.ELEMENT_NODE}
    check(tuple(branches) == BRANCHES, "branch inventory")
    branches["skipBar"].getElementsByTagName("anyAttribute")[0].setAttribute("namespace", ns["bar"])
    if shape in ("single", "strings", "repeated-strings", "bounded"):
        if shape == "bounded":
            choice.setAttribute("maxOccurs", "14")
        elif shape != "repeated-strings":
            choice.removeAttribute("maxOccurs")
        if shape.endswith("strings"):
            for branch in branches.values():
                branch.removeChild(branch.getElementsByTagName("complexType")[0])
                branch.setAttribute("type", "string")
    elif shape != "full":
        owner, label = shape.split("-")
        branch = branches[label]
        if owner == "root":
            replacement = branch.getElementsByTagName("anyAttribute")[0].cloneNode(True)
        else:
            replacement = doc.createElement("sequence")
            replacement.appendChild(branch.cloneNode(True))
        choice.parentNode.replaceChild(replacement, choice)
    output[uri] = doc.toxml()
    return output


def probes(mode, shape):
    ns = names(mode)
    bindings = f'xmlns:f="{ns["foo"]}" xmlns:b="{ns["bar"]}" xmlns:z="{ns["zot"]}" xmlns:u="urn:other"'
    if shape.startswith(("root-", "sequence-")):
        owner, branch = shape.split("-")
        for label, attributes in (
            ("empty", ""), ("target", 'f:a="5"'), ("bad-target", 'f:a="bad"'),
            ("unknown-target", 'f:other="x"'), ("bar", 'b:b="2"'), ("bad-bar", 'b:b="bad"'),
            ("zot", 'z:c="3"'), ("bad-zot", 'z:c="bad"'), ("local", 'a="1"'),
            ("foreign", 'u:a="x"'), ("mixed", 'f:a="1" b:a="2" z:a="3"'), ("unknown-bar", 'b:x="x"'),
        ):
            if owner == "root":
                xml = f"<f:root {bindings} {attributes}/>"
            else:
                xml = f"<f:root {bindings}><f:{branch} {attributes}/></f:root>"
            yield label, xml
    else:
        for label, content in (
            ("empty", ""), ("bare", "<f:laxAny/>"), ("repeat", "<f:laxAny/><f:laxAny/>"),
            ("mixed", "<f:skipAny/><f:strictAny/>"), ("unknown", "<f:other/>"),
            ("lax-known", '<f:laxAny f:a="5"/>'), ("lax-bad", '<f:laxAny f:a="bad"/>'),
            ("skip-bad", '<f:skipAny f:a="bad"/>'), ("strict-import", '<f:strictAny z:a="1"/>'),
            ("strict-unknown", '<f:strictAny u:a="1"/>'), ("strict-local", '<f:strictLocal a="1"/>'),
            ("other-target", '<f:skipOther f:a="5"/>'),
        ):
            yield label, f"<f:root {bindings}>{content}</f:root>"


def variants(original):
    source, = [g for g in original if g["id"] == TARGET]
    shapes = ["full", "bounded", "single", "strings", "repeated-strings"]
    shapes.extend(f"{owner}-{label}" for owner in ("root", "sequence") for label in BRANCHES)
    for mode, imports, shape in product(("relative", "imports", "absolute"), ("both", "bar", "zot", "none"), shapes):
        group = deepcopy(source)
        group["id"] = f"{mode}/{imports}/{shape}/{TARGET}"
        if group["id"] != ORIGINAL:
            group["original"] = False
            group["documents"] = schema_variant(source, mode, imports, shape)
            for case in group["cases"]:
                case["expected"] = "probe"
        for label, xml in probes(mode, shape):
            group["cases"].append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
        yield group


def validate_inputs(trials, original):
    check(len(trials) == len({g["id"] for g in trials}) == 252, "schema inventory")
    source, = [g for g in original if g["id"] == TARGET]
    trial, = [g for g in trials if g["id"] == ORIGINAL]
    check(source["documents"] == trial["documents"] and source["cases"] == trial["cases"][:2],
          "original schema and instances")
    for group in trials:
        uri = group["rootUri"]
        doc = ET.fromstring(group["documents"][uri])
        links = {urljoin(uri, e.get("schemaLocation")): e.get("namespace") for e in doc.findall("{*}import")}
        check(set(group["documents"]) == {uri, *links}, "catalog closure")
        for path, target in links.items():
            check(ET.fromstring(group["documents"][path]).get("targetNamespace") == target, "library namespace")
        check(len(group["cases"]) == len({c["id"] for c in group["cases"]}) == 14, "case inventory")
        for case in group["cases"]:
            ET.fromstring(case["instance"])



# Observed assessment statuses in input order (n00, v00, then the twelve probes).
# These are regression checks for the pinned candidate, not conformance expectations.
STATUSES = {
    "strings": "UIIVIIIUUUUUUU",
    "root-skipAny": "IIVVVVVVVVVVVV",
    "root-laxAny": "IIVVIVVVVVVVVV",
    "root-strictAny": "IIVVIIIIIIIIII",
    "root-skipOther": "IIVIIIVVVVIVIV",
    "root-laxLocal": "IIVIIIIIIIVIII",
    "root-strictLocal": "IIVIIIIIIIIIII",
    "root-strictTarget": "IIVVIIIIIIIIII",
    "root-skipBar": "IIVIIIVVIIIIIV",
    "sequence-skipAny": "IUVUUUUUUUUUUU",
    "sequence-laxAny": "IIVVIUUUUUUUUU",
    "sequence-strictAny": "IIVVIIIIIIIIII",
    "sequence-skipOther": "IIVIIIUUUUIUIU",
    "sequence-laxLocal": "IIVIIIIIIIUIII",
    "sequence-strictLocal": "IIVIIIIIIIIIII",
    "sequence-strictTarget": "IIVVIIIIIIIIII",
    "sequence-skipBar": "IIVIIIUUIIIIIU",
}


def outcomes(group, index):
    mode, imports, shape, _ = group.split("/", 3)
    if imports != "none" or shape not in STATUSES:
        return "Unsupported", None
    if mode == "absolute" and index < 2:
        # Original instances still use foo, so their root no longer matches urn:foo.
        return "Valid", "Invalid"
    return "Valid", {"V": "Valid", "I": "Invalid", "U": "Unsupported"}[STATUSES[shape][index]]


def verify(trials, rows):
    cases = [(group["id"], index, case) for group in trials for index, case in enumerate(group["cases"])]
    check(len(cases) == len(rows) == 3528, "row inventory")
    for (group, index, case), row in zip(cases, rows, strict=True):
        check("error" not in row and row["id"] == group and row["caseId"] == case["id"]
              and row["expected"] == case["expected"], "case identity")
        for session in ("scalar", "node"):
            check((row[session + "Compile"], row[session + "Assessment"]) == outcomes(group, index),
                  f"{group} {case['id']} {session}")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(payload, library, work):
    pin = json.loads((HERE.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]
    receipt = json.loads((HERE.parent / "string-switch-cta/package-replay.json").read_bytes())
    request = payload / "audit196.input.json"
    check(digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, receipt["dllSha256"]
        shutil.copyfile(source, work / name)
        check(digest(work / name) == expected, name)

    def compare(source, output):
        subprocess.run(["dotnet", str(work / "Compare.dll"), str(source), str(output), "2026"],
                       cwd=work, check=True, timeout=180)

    compare(request, work / "audit.json")
    check(digest(work / "audit.json") == receipt["outputs"]["audit196"], "audit output")
    original = json.loads(request.read_bytes())
    trials = list(variants(original))
    validate_inputs(trials, original)
    controls = work / "controls.json"
    controls.write_text(json.dumps(trials), encoding="utf-8")
    compare(controls, work / "results.json")
    verify(trials, json.loads((work / "results.json").read_bytes()))
    print("Verified 196 original results and 3528 xsd021 observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
