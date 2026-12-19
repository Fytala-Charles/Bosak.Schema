"""Reproduce the two wild064 refusals and isolate sequence and declaration effects."""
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
TARGET = "Wild/wild064"
HEAD = '<xs:element name="e" type="xs:decimal"/>'
MEMBER = '<xs:element name="g" substitutionGroup="e" type="xs:byte"/>'
FIRST = '<xs:element name="e" type="xs:integer"/>'
SECOND = '<xs:element name="f" type="xs:integer"/>'
ANY = '<xs:any namespace="##local" processContents="lax"/>'
ROOT = '<xs:element name="doc" type="zing"/>'
MODELS = {
    "local": ANY,
    "any": ANY.replace(' namespace="##local"', ""),
    "strict": ANY.replace("lax", "strict"),
    "skip": ANY.replace("lax", "skip"),
    "closed": "",
    "explicit": '<xs:element name="z" type="xs:integer"/>',
    "single-local": ANY,
    "single-any": ANY.replace(' namespace="##local"', ""),
}
GLOBALS = {
    "original": (HEAD, MEMBER),
    "equal": (HEAD.replace("decimal", "integer"), MEMBER),
    "independent": (HEAD, MEMBER.replace(' substitutionGroup="e"', "")),
    "head": (HEAD, ""),
    "none": ("", ""),
}


def check(condition, message):
    if not condition:
        raise ValueError(message)


def replace(schema, old, new):
    check(schema.count(old) == 1, old)
    return schema.replace(old, new)


def variants(original):
    source, = [g for g in original if g["id"] == TARGET]
    uri = source["rootUri"]
    for owner, model, declarations in product(("named", "inline"), MODELS, GLOBALS):
        group = deepcopy(source)
        group["id"] = f"{owner}/{model}/{declarations}/{TARGET}"
        schema = group["documents"][uri]
        head, member = GLOBALS[declarations]
        if model.startswith("single-"):
            schema = replace(replace(schema, FIRST, ""), SECOND, "")
        for old, new in ((HEAD, head), (MEMBER, member), (ANY, MODELS[model])):
            schema = replace(schema, old, new)
        if owner == "inline":
            schema = replace(schema, ROOT, "")
            schema = replace(schema, '<xs:complexType name="zing">',
                             '<xs:element name="doc"><xs:complexType>')
            schema = replace(schema, '</xs:complexType>', '</xs:complexType></xs:element>')
        group["documents"][uri] = schema
        # The original oracles apply only to the untouched schema.
        if (owner, model, declarations) != ("named", "local", "original"):
            group["original"] = False
            for case in group["cases"]:
                case["expected"] = "probe"
        prefix = "" if model.startswith("single-") else "<e>-12</e><f>42</f>"
        for label, tail in (
            ("missing", ""), ("integer", "<e>93</e>"), ("decimal", "<e>93.7</e>"),
            ("member", "<g>6</g>"), ("overflow", "<g>128</g>"), ("unknown", "<z>7</z>"),
            ("foreign", '<z xmlns="urn:other">7</z>'), ("extra", "<g>6</g><g>7</g>"),
        ):
            group["cases"].append(dict(id=label, instance=f"<doc>{prefix}{tail}</doc>",
                                       expected="probe", schemaExpected="valid"))
        if (owner, model, declarations) == ("named", "closed", "original"):
            for name, value in (("g", "6"), ("g", "128"), ("e", "93.7"), ("e", "1E2")):
                group["cases"].append(dict(id=f"global-{name}-{value}", instance=f"<{name}>{value}</{name}>",
                                           expected="probe", schemaExpected="valid"))
        yield group
        if (owner, model, declarations) == ("inline", "single-any", "none"):
            qualified = deepcopy(group)
            qualified["id"] = "qualified/single-any/none/" + TARGET
            qualified["documents"][uri] = replace(schema, "<xs:schema ", '<xs:schema targetNamespace="urn:q" ')
            for case in qualified["cases"]:
                xml = replace(case["instance"], "<doc>", '<q:doc xmlns:q="urn:q">')
                case["instance"] = replace(xml, "</doc>", "</q:doc>")
            yield qualified


def validate_inputs(trials, original):
    check(len(trials) == len({g["id"] for g in trials}) == 81, "schema inventory")
    source, = [g for g in original if g["id"] == TARGET]
    trial, = [g for g in trials if g["id"] == "named/local/original/" + TARGET]
    check(source["documents"] == trial["documents"] and source["cases"] == trial["cases"][:2],
          "original schema and instances")
    for group in trials:
        ET.fromstring(group["documents"][group["rootUri"]])
        check(len(group["cases"]) == len({c["id"] for c in group["cases"]}) == (14 if group["id"].startswith("named/closed/original/") else 10), "case inventory")
        for case in group["cases"]:
            ET.fromstring(case["instance"])


def outcomes(group, case):
    owner, model, _, _ = group.split("/", 3)
    label = case["id"]
    if owner == "qualified":
        valid = label in {"integer", "decimal", "member", "overflow", "unknown", "foreign"}
    elif model == "closed":
        valid = label in {"missing", "global-g-6", "global-e-93.7"}
    elif model == "explicit":
        valid = label == "unknown"
    else:
        return "Unsupported", None
    return "Valid", "Valid" if valid else "Invalid"


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 814, "row inventory")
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
    receipt = json.loads((HERE.parent / "scalar-references/package-replay.json").read_bytes())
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
    print("Verified 196 original results and 814 wild064 observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
