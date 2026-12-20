"""Separate outer parity, the diagnostic attribute and inner count in assert004."""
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
TARGET = "Assert/assert004"
PARITY = "count(inner) mod 2 = 0"
DESCENDANTS = '<xs:assert test="count(.//b) le 4"/>'
ORIGINAL = "group/implicit/count/message/" + TARGET


def check(condition, message):
    if not condition:
        raise ValueError(message)


def replace(schema, old, new):
    check(schema.count(old) == 1, old)
    return schema.replace(old, new)


def probes():
    def owner(*counts):
        body = "".join("<a>" + "<b/>" * n + "</a>" for n in counts)
        return f'<inner x="1">{body}</inner>'

    single = owner()
    four = owner(2, 2)
    five = owner(3, 2)
    maximum = owner(4, 4, 4, 4)
    for label, children in (
        ("empty", ""), ("one", single), ("two", single * 2), ("three", single * 3),
        ("four", single * 4), ("missing-x", "<inner/>" + single),
        ("optional-y", '<inner x="a" y="b"/>' + single),
        ("four-each", four * 2), ("five-first", five + single), ("five-last", single + five),
        ("five-a", owner(0, 0, 0, 0, 0) + single), ("five-b", owner(5) + single),
        ("sixteen", maximum + single), ("seventeen", maximum + owner(1)),
        ("wrong-child", single + "<other/>"), ("nested", '<inner x="a"><a><b><c/></b></a></inner>' + single),
    ):
        yield label, f"<outer>{children}</outer>"
    yield "direct-four", four
    yield "direct-five", five


def variants(original):
    source, = [g for g in original if g["id"] == TARGET]
    uri = source["rootUri"]
    for repeat, attributes, inner, outer in product(
            ("group", "reference", "single"), ("implicit", "string"), ("count", "none"),
            ("message", "plain", "eq", "wrong-name", "none")):
        group = deepcopy(source)
        group["id"] = f"{repeat}/{attributes}/{inner}/{outer}/{TARGET}"
        schema = group["documents"][uri]
        if repeat != "group":
            schema = replace(schema, '<xs:sequence maxOccurs="unbounded">', "<xs:sequence>")
        if repeat == "reference":
            schema = replace(schema, '<xs:element ref="inner"/>', '<xs:element ref="inner" maxOccurs="unbounded"/>')
        if attributes == "string":
            for name in ("x", "y"):
                tag = f'<xs:attribute name="{name}"'
                schema = replace(schema, tag, tag + ' type="xs:string"')
        if inner == "none":
            schema = replace(schema, DESCENDANTS, "")
        start = schema.index(f'<xs:assert test="{PARITY}"')
        assertion = schema[start:schema.index("/>", start) + 2]
        check("saxon:message=" in assertion, "missing diagnostic")
        if outer != "message":
            test = {"plain": PARITY, "eq": "count(inner) mod 2 eq 0",
                    "wrong-name": "count(other) mod 2 = 0", "none": ""}[outer]
            schema = replace(schema, assertion, f'<xs:assert test="{test}"/>' if test else "")
        group["documents"][uri] = schema
        if group["id"] != ORIGINAL:
            group["original"] = False
            for case in group["cases"]:
                case["expected"] = "probe"
        for label, xml in probes():
            group["cases"].append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
        yield group


def validate_inputs(trials, original):
    check(len(trials) == len({g["id"] for g in trials}) == 60, "schema inventory")
    source, = [g for g in original if g["id"] == TARGET]
    trial, = [g for g in trials if g["id"] == ORIGINAL]
    check(source["documents"] == trial["documents"] and source["cases"] == trial["cases"][:2],
          "original schema and instances")
    for group in trials:
        ET.fromstring(group["documents"][group["rootUri"]])
        check(len(group["cases"]) == len({c["id"] for c in group["cases"]}) == 20, "case inventory")
        for case in group["cases"]:
            ET.fromstring(case["instance"])


def outcomes(group, case):
    repeat, _, inner, outer, _ = group.split("/", 4)
    if outer != "none":
        return "Unsupported", None
    label = case["id"]
    if label == "nested" or repeat != "single" and label in {"four", "seventeen"}:
        return "Valid", "Unsupported"
    if label.startswith("direct-"):
        valid = label == "direct-four" or inner == "none"
    elif repeat == "single":
        valid = label == "one"
    else:
        valid = label not in {"empty", "missing-x", "five-a", "five-b", "wrong-child"}
        if inner == "count" and label in {"five-first", "five-last", "sixteen"}:
            valid = False
    return "Valid", "Valid" if valid else "Invalid"


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 1200, "row inventory")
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
    receipt = json.loads((HERE.parent / "local-lax-tail/package-replay.json").read_bytes())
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
    print("Verified 196 original results and 1200 assert004 observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
