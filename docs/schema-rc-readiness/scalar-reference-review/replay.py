"""Separate scalar repetition, selector and reference constraints after PR 232."""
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
DECIMAL = "suntest/identitytestsuitetest001"
STRING = "MS-IdentityConstraint2006-07-15/idL052"


def check(condition, message):
    if not condition:
        raise ValueError(message)


def constraints(schema, prefix, mode, path):
    key = f"<{prefix}:key "
    ref = f"<{prefix}:keyref "
    end = f"</{prefix}:keyref>"
    check(all(schema.count(fragment) == 1 for fragment in (key, ref, end)), "constraint inventory")
    if mode in ("none", "key"):
        start = schema.index(key if mode == "none" else ref)
        schema = schema[:start] + schema[schema.index(end) + len(end):]
    if path == "direct":
        schema = schema.replace('xpath=".//', 'xpath="')
    return schema


def add(group, label, xml, valid):
    group["cases"].append(dict(id=label, instance=xml, expected="valid" if valid else "invalid",
                               schemaExpected="valid"))


def decimals(source):
    uri = source["rootUri"]
    for maximum, mode, path in product(("unbounded", "2", "1"), ("none", "key", "both"), ("desc", "direct")):
        if mode == "none" and path == "direct":
            continue
        group = deepcopy(source)
        group["id"] = f"{maximum}/{mode}/{path}/{DECIMAL}"
        schema = constraints(group["documents"][uri], "xs", mode, path)
        check(schema.count('maxOccurs="unbounded"') == 1, "choice occurrence")
        group["documents"][uri] = schema.replace('maxOccurs="unbounded"', f'maxOccurs="{maximum}"')
        limit = 16 if maximum == "unbounded" else int(maximum)
        for case in group["cases"]:
            if limit == 1:
                case["expected"] = "invalid"
            elif mode == "none":
                case["expected"] = "valid"
        for label, items, valid in (
            ("empty", [], False), ("key-only", [("key", "1")], True),
            ("orphan", [("ref", "1")], mode != "both"),
            ("forward", [("ref", "1.00"), ("key", "+01")], True),
            ("scale", [("key", "2"), ("key", "2.0")], mode == "none"),
            ("different", [("key", "2"), ("key", "2.01")], True),
            ("repeated-ref", [("ref", "1.0"), ("key", "1"), ("ref", "01")], True),
            ("missing", [("key", "1"), ("ref", "1.01")], mode != "both"),
            ("bad-number", [("key", "1E2")], False), ("unknown", [("other", "1")], False)):
            body = "".join(f"<{name}>{value}</{name}>" for name, value in items)
            add(group, label, f'<root xmlns="foo">{body}</root>', valid and len(items) <= limit)
        yield group


def strings(source):
    uri = source["rootUri"]
    for maximum, form, mode, path in product(("unbounded", "4"), ("global", "local"),
                                               ("none", "key", "both", "no-id"), ("desc", "direct")):
        if mode == "none" and path == "direct":
            continue
        group = deepcopy(source)
        group["id"] = f"{maximum}/{form}/{mode}/{path}/{STRING}"
        schema = constraints(group["documents"][uri], "xsd", mode, path)
        check(schema.count('maxOccurs="unbounded"') == 2, "sequence occurrences")
        schema = schema.replace('maxOccurs="unbounded"', f'maxOccurs="{maximum}"')
        if form == "local":
            declaration = '<xsd:element name="uid" type="xsd:string"/>'
            check(schema.count(declaration) == schema.count('ref="uid"') == 1, "global uid")
            schema = schema.replace(declaration, "").replace('ref="uid"', 'name="uid" type="xsd:string"')
        if mode == "no-id":
            check(schema.count(' id="foo123"') == 1, "keyref id")
            schema = schema.replace(' id="foo123"', "")
        group["documents"][uri] = schema
        paired = mode in ("both", "no-id")
        case, = group["cases"]
        if not paired:
            case["expected"] = "valid"
        for label, refs, keys, valid in (
            ("match", ["a"], ["a"], True), ("repeat", ["a", "a"], ["a"], True),
            ("unused", ["a"], ["a", "b"], True),
            ("missing", ["a", "b"], ["a"], not paired),
            ("case", ["a"], ["A"], not paired), ("space", ["a"], [" a "], not paired),
            ("numeric", ["1"], ["01"], not paired),
            ("duplicate", ["a"], ["a", "a"], mode == "none"),
            ("empty-value", [""], [""], True), ("no-key", ["a"], [], False),
            ("no-ref", [], ["a"], False)):
            body = "".join(f"<uid>{value}</uid>" for value in refs)
            body += "".join(f"<kid>{value}</kid>" for value in keys)
            add(group, label, f"<root>{body}</root>", valid)
        add(group, "order", "<root><kid>a</kid><uid>a</uid></root>", False)
        yield group


def union_control(source):
    # Compare duplicate detection on the supported global string/decimal union key.
    group = deepcopy(source)
    group["id"] = "union/" + DECIMAL
    uri = group["rootUri"]
    schema = constraints(group["documents"][uri], "xs", "key", "desc")
    for name in ("key", "ref"):
        old = f'<xs:element name="{name}" type="xs:decimal"/>'
        check(schema.count(old) == 1, name)
        schema = schema.replace(old, f'<xs:element ref="tn:{name}" maxOccurs="unbounded"/>')
    schema = schema.replace('xpath=".//tn:key"', 'xpath=".//tn:key | .//tn:ref"')
    group["documents"][uri] = schema.replace("</xs:schema>",
        '<xs:element name="key" type="xs:decimal"/><xs:element name="ref" type="xs:string"/></xs:schema>')
    for label, body, valid in (
        ("same-number", "<key>5</key><key>5.0</key>", False),
        ("signed-zero", "<key>+0</key><key>-0</key>", False),
        ("different", "<key>5</key><key>5.01</key>", True),
        ("mixed", "<key>5</key><ref>5</ref>", True),
        ("same-string", "<ref>5</ref><ref>5</ref>", False),
        ("space", "<ref>5</ref><ref> 5 </ref>", True),
        ("scale", "<ref>5</ref><ref>5.0</ref>", True),
        ("nondecimal", "<key>1e2</key>", False)):
        add(group, label, f'<root xmlns="foo">{body}</root>', valid)
    return group


def variants(request):
    for name, generate in ((DECIMAL, decimals), (STRING, strings)):
        source, = [g for g in request if g["id"] == name]
        yield from generate(source)
        if name == DECIMAL:
            yield union_control(source)


def validate_inputs(trials, original):
    check(len(trials) == 44, "schema inventory")
    for group in trials:
        ET.fromstring(group["documents"][group["rootUri"]])
        for case in group["cases"]:
            ET.fromstring(case["instance"])
    for name, prefix in ((DECIMAL, "unbounded/both/desc/"), (STRING, "unbounded/global/both/desc/")):
        source, = [g for g in original if g["id"] == name]
        trial, = [g for g in trials if g["id"] == prefix + name]
        check(source["documents"] == trial["documents"] and
              source["cases"] == trial["cases"][:len(source["cases"])], name)


def outcomes(group, case):
    supported = group in {
        "1/none/desc/" + DECIMAL, "union/" + DECIMAL,
        "4/global/none/desc/" + STRING, "4/local/none/desc/" + STRING,
    }
    return ("Valid", case["expected"].capitalize()) if supported else ("Unsupported", None)


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 554, "case inventory")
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
    receipt = json.loads((HERE.parent / "sibling-wildcards/package-replay.json").read_bytes())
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
    print("Verified 196 original results and 554 scalar identity observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
