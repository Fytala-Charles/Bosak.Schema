"""Isolate model group imports and singleton lax wildcard ownership after PR 230."""
import argparse
from copy import deepcopy
import hashlib
from itertools import product
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
from xml.etree import ElementTree as ET

HERE = Path(__file__).resolve().parent
GROUP = "MGroupDef/targetns00101m2"
WILD = "Wildcard/pscontents00301m2"


def check(condition, message):
    if not condition:
        raise ValueError(message)


def replace(text, old, new):
    check(text.count(old) == 1, old)
    return text.replace(old, new)


def add(group, label, content, valid, ns):
    xml = f'<test:a xmlns:test="{ns}">{content}</test:a>'
    group["cases"].append(dict(id=label, instance=xml, expected="valid" if valid else "invalid",
                               schemaExpected="valid"))


def groups(original):
    uri = original["rootUri"]
    dep, = [name for name in original["documents"] if name != uri]
    library = original["documents"][dep]
    declaration = library[library.index("<xsd:group name="):library.index("</xsd:group>") + len("</xsd:group>")]
    choice = declaration[declaration.index("<xsd:choice>"):declaration.index("</xsd:choice>") + len("</xsd:choice>")]
    modes = ("full", "minimal", "local", "inline", "implicit", "repeat", "typed-repeat")
    for mode, owner, form in product(modes, ("named", "anonymous"), ("unqualified", "qualified")):
        if form == "qualified" and mode in ("full", "minimal"):
            continue
        group = deepcopy(original)
        group["id"] = f"{mode}/{owner}/{form}/{GROUP}"
        docs = group["documents"]
        entry = docs[uri]
        if mode == "minimal":
            docs[dep] = library[:library.index('<xsd:complexType name="A">')] + "</xsd:schema>"
        if mode not in ("full", "minimal"):
            del docs[dep]
            entry = replace(entry, '<xsd:import namespace="targetNS0" schemaLocation="targetNS00101m1.xsd"/>',
                            declaration if mode != "inline" else "")
            entry = replace(entry, '<xsd:group ref="test:G1"/>',
                            '<xsd:group ref="G1"/>' if mode != "inline" else choice)
        if mode in ("implicit", "repeat"):
            entry = replace(replace(entry, ' type="xsd:int"', ""), ' type="xsd:date"', "")
        if mode in ("repeat", "typed-repeat"):
            entry = replace(entry, 'ref="G1"', 'ref="G1" maxOccurs="2"')
        if owner == "anonymous":
            start = entry.index('<xsd:complexType name="A">')
            end = entry.index("</xsd:complexType>") + len("</xsd:complexType>")
            body = replace(entry[start:end], ' name="A"', "")
            entry = replace(entry[:start] + entry[end:], '<xsd:element name="a" type="A" />',
                            f'<xsd:element name="a">{body}</xsd:element>')
        if form == "qualified":
            entry = replace(entry, '<xsd:schema', '<xsd:schema elementFormDefault="qualified"')
            for case in group["cases"]:
                if case["expected"] == "valid":
                    case["instance"] = case["instance"].replace("<date>", "<test:date>").replace("</date>", "</test:date>")
        docs[uri] = entry
        for label, content, valid in (
            ("int", "<c>-2147483648</c>", True), ("overflow", "<c>2147483648</c>", False),
            ("date", "<date>2000-02-29</date>", True), ("bad-date", "<date>1900-02-29</date>", False),
            ("empty", "", False), ("twice", "<c>1</c><c>2</c>", False),
            ("wrong-form", "<test:c>1</test:c>", False), ("foreign", '<c xmlns="targetNS0">1</c>', False)):
            if label in ("overflow", "bad-date") and mode in ("implicit", "repeat"):
                valid = True
            if label == "twice" and mode in ("repeat", "typed-repeat"):
                valid = True
            if form == "qualified" and label != "foreign":
                if label == "wrong-form":
                    content = "<c>1</c>"
                else:
                    content = content.replace("<c>", "<test:c>").replace("</c>", "</test:c>")
                    content = content.replace("<date>", "<test:date>").replace("</date>", "</test:date>")
            add(group, label, content, valid, "targetNS1")
        yield group


def wildcards(original):
    uri = original["rootUri"]
    for owner, mode in product(("root", "named", "nested"), ("explicit", "implicit", "skip", "typed")):
        group = deepcopy(original)
        group["id"] = f"{owner}/{mode}/{WILD}"
        entry = group["documents"][uri]
        if mode == "implicit":
            entry = replace(entry, ' namespace="##any"', "")
        elif mode == "skip":
            entry = replace(entry, 'processContents="lax"', 'processContents="skip"')
        elif mode == "typed":
            entry = replace(entry, '<xsd:any namespace="##any" processContents="lax"/>',
                            '<xsd:element name="date" type="xsd:date" form="qualified"/>')
        start = entry.index("<xsd:complexType>")
        end = entry.index("</xsd:complexType>") + len("</xsd:complexType>")
        body = entry[start:end]
        if owner == "named":
            named = replace(body, "<xsd:complexType>", '<xsd:complexType name="T">')
            entry = replace(entry, body, "")
            entry = replace(entry, '<xsd:element name="a">', named + '<xsd:element name="a" type="T">')
        elif owner == "nested":
            entry = replace(entry, body, '<xsd:complexType><xsd:sequence><xsd:element name="wrap">' +
                            body + '</xsd:element></xsd:sequence></xsd:complexType>')
            for case in group["cases"]:
                xml = replace(case["instance"], "<test:date>", "<wrap><test:date>")
                case["instance"] = replace(xml, "</test:a>", "</wrap></test:a>")
        group["documents"][uri] = entry
        for label, content, valid in (
            ("empty", "", False), ("text", "abc", False),
            ("local", "<date>abc</date>", mode != "typed"),
            ("qualified", "<test:date>abc</test:date>", mode != "typed"),
            ("valid-date", "<test:date>2000-02-29</test:date>", True),
            ("other", '<b xmlns="urn:other"/>', mode != "typed"),
            ("attribute", '<b code="3"/>', mode != "typed"),
            ("subtree", "<b><c/></b>", mode != "typed"),
            ("twice", "<test:date>2000-02-29</test:date><b/>", False)):
            if owner == "nested":
                content = f"<wrap>{content}</wrap>"
            add(group, label, content, valid, "psContents")
        yield group


def variants(request):
    for name, generate in ((GROUP, groups), (WILD, wildcards)):
        original, = [group for group in request if group["id"] == name]
        yield from generate(original)


def validate_inputs(trials):
    for group in trials:
        for doc in group["documents"].values():
            ET.fromstring(doc)
        for case in group["cases"]:
            malformed = group["id"].endswith(WILD) and case["id"] == WILD + "/Negative"
            try:
                ET.fromstring(case["instance"])
            except ET.ParseError as error:
                check(malformed and "mismatched tag" in str(error), case["id"])
            else:
                check(not malformed, "expected mismatched closing tag")


def outcomes(group, case):
    if group.endswith("/" + GROUP):
        mode, owner, form, _ = group.split("/", 3)
        supported = mode == "inline" or (mode, owner, form) == ("repeat", "anonymous", "qualified")
    else:
        owner, mode, name = group.split("/", 2)
        check(name == WILD, group)
        supported = mode == "typed" or (owner, mode) in (("root", "skip"), ("nested", "implicit"))
        if owner == "root" and mode == "skip" and case["id"] == "attribute":
            return "Valid", "Unsupported"
    return ("Valid", case["expected"].capitalize()) if supported else ("Unsupported", None)


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 372, "case inventory")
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
    receipt = json.loads((HERE.parent / "wildcard-duration-identity/package-replay.json").read_bytes())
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
    validate_inputs(trials)
    controls = work / "controls.json"
    controls.write_text(json.dumps(trials), encoding="utf-8")
    compare(controls, work / "results.json")
    verify(trials, json.loads((work / "results.json").read_bytes()))
    print("Verified 196 original results and 372 group and wildcard observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
