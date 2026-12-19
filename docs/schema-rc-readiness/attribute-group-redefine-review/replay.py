"""Isolate attribute-group redefinition, choice and fixed-value behavior after PR 228."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
from copy import deepcopy
from itertools import product
from xml.dom import minidom

XS = "http://www.w3.org/2001/XMLSchema"
PREFIX = "MS-AttributeGroup2006-07-15/"
TARGETS = {PREFIX + "attgD035", PREFIX + "attgD036"}



HERE = Path(__file__).resolve().parent
CONTROLS = {
    "exact": 'att="37"',
    "equivalent": 'att="+037"',
    "different": 'att="36"',
    "malformed": 'att="bad"',
    "omitted": '',
    "qualified": 'x:att="37"',
    "both": 'att="37" x:att="37"',
    "strings": 'att="37" att1="abc" att2="xyz"',
}


def check(condition, message):
    if not condition:
        raise ValueError(message)


def expected(label, fixed):
    if label in ("malformed", "qualified", "both") or fixed and label == "different":
        return "invalid"
    return "valid"


def variants(request):
    for original in request:
        if original["id"] not in TARGETS:
            continue
        uri = original["rootUri"]
        dep, = [k for k in original["documents"] if k != uri]
        for mode, fixed, choice in product(("original", "include", "namespace", "same", "local", "extended"), (True, False), (True, False)):
            group = deepcopy(original)
            group["id"] = "/".join((mode, "fixed" if fixed else "plain", "choice" if choice else "sequence",
                                    original["id"]))
            docs = group["documents"]
            check(docs[dep].count(' fixed="37"') == 1, "fixed value inventory")
            check(docs[uri].count('xsd:choice') == 2, "choice inventory")
            if not fixed:
                docs[dep] = docs[dep].replace(' fixed="37"', '')
            if not choice:
                docs[uri] = docs[uri].replace("xsd:choice", "xsd:sequence")
            if mode == "namespace":
                docs[dep] = docs[dep].replace("<xsd:schema ", '<xsd:schema targetNamespace="http://xsdtesting" ')
            if mode == "same":
                docs[dep] = docs[dep].replace("<xsd:schema ", '<xsd:schema targetNamespace="http://xsdtesting" elementFormDefault="qualified" ')
            if mode == "extended":
                docs[uri] = docs[uri].replace("</xsd:redefine>", '</xsd:redefine><xsd:attributeGroup name="extra">'
                                              '<xsd:attribute name="probe" type="xsd:string"/></xsd:attributeGroup>')
                docs[uri] = docs[uri].replace('<xsd:attributeGroup ref="x:car"/>',
                                              '<xsd:attributeGroup ref="x:car"/><xsd:attributeGroup ref="x:extra"/>', 1)
            if mode not in ("original", "extended"):
                with minidom.parseString(docs[uri]) as entry, minidom.parseString(docs[dep]) as source:
                    directive, = entry.getElementsByTagNameNS(XS, "redefine")
                    if mode in ("include", "namespace", "same"):
                        node = entry.createElementNS(XS, "xsd:include")
                        node.setAttribute("schemaLocation", directive.getAttribute("schemaLocation"))
                    else:
                        definition, = source.getElementsByTagNameNS(XS, "attributeGroup")
                        node = entry.importNode(definition, True)
                        del docs[dep]
                    directive.parentNode.replaceChild(node, directive)
                    docs[uri] = entry.toxml()
            if mode == "extended":
                check(docs[uri].count('ref="x:extra"') == 1, "extra reference")
            if mode in ("same", "namespace"):
                check('targetNamespace="http://xsdtesting"' in docs[dep], "target namespace")
            case, = original["cases"]
            for label, attributes in CONTROLS.items():
                xml = f'<x:doc xmlns:x="http://xsdtesting"><x:elem {attributes}/></x:doc>'
                group["cases"].append(dict(case, id=case["id"] + "/" + label,
                                           instance=xml, expected=expected(label, fixed)))
            yield group


def outcomes(group, case):
    mode, constraint, compositor, _, name = group.split("/")
    fixed = constraint == "fixed"
    if compositor != "sequence" or not (mode in ("local", "same") or mode == "include" and not fixed):
        return "Unsupported", None
    label = case["id"].split("/")[-1]
    if fixed and label in ("omitted", "qualified", "attgD035.i"):
        return "Valid", "Unsupported"
    return "Valid", case["expected"].capitalize()


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 432, "case inventory")
    check(len({(g, c["id"]) for g, c in cases}) == len(cases), "duplicate case")
    for (group, case), row in zip(cases, rows, strict=True):
        check("error" not in row and row["id"] == group and row["caseId"] == case["id"]
              and row["expected"] == case["expected"], "case identity")
        for session in ("scalar", "node"):
            check((row[session + "Compile"], row[session + "Assessment"]) == outcomes(group, case),
                  f"{group} {case['id']} {session}")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(payload, library, work):
    pin = json.loads((HERE.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]
    receipt = json.loads((HERE.parent / "nested-typed-choice/package-replay.json").read_bytes())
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
    trials = list(variants(json.loads(request.read_bytes())))
    controls = work / "controls.json"
    controls.write_text(json.dumps(trials), encoding="utf-8")
    compare(controls, work / "results.json")
    verify(trials, json.loads((work / "results.json").read_bytes()))
    print("Verified 196 original results and 432 attribute group observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
