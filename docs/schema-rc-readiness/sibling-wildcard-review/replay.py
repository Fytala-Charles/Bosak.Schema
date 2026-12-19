"""Separate sibling exclusion, substitution and occurrence effects after PR 231."""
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
SEQUENCE = "Wild/wild071"
ALL = "Wild/wild072"
MODES = ("original", "bounded", "explicit", "disjoint", "closed", "interleave")
HEADS = ("member", "global", "local")


def check(condition, message):
    if not condition:
        raise ValueError(message)


def replace(text, old, new):
    check(text.count(old) == 1, old)
    return text.replace(old, new)


def schema_variant(schema, mode, head, ordered):
    if head != "member":
        schema = replace(schema, '<xs:element name="A" substitutionGroup="a"/>', "")
    if head == "local":
        schema = replace(schema, '<xs:element name="a" type="xs:string"/>', "")
        schema = replace(schema, '<xs:element ref="a"', '<xs:element name="a" type="xs:string"')
    if mode == "bounded":
        schema = replace(schema, 'maxOccurs="unbounded"', 'maxOccurs="2"')
    elif mode == "disjoint":
        schema = replace(schema, 'notQName="##definedSibling"', 'namespace="urn:other"')
    elif mode == "explicit":
        names = "a A b c" if head == "member" else "a b c"
        schema = replace(schema, 'notQName="##definedSibling"', f'notQName="{names}"')
    elif mode in ("closed", "interleave"):
        begin = schema.index("<xs:any ")
        end = schema.index("/>", begin) + 2
        schema = replace(schema, schema[begin:end], "")
        if mode == "interleave":
            particle = "<xs:sequence>" if ordered else "<xs:all>"
            schema = replace(schema, particle, '<xs:openContent mode="interleave">'
                             '<xs:any notQName="##definedSibling" processContents="skip"/>'
                             '</xs:openContent>' + particle)
    return schema


def probes(ordered, mode, head):
    first = "<A/>" if head == "member" else "<a/>"
    prefix = first + "<b/><c/>"
    extras = mode not in ("closed", "disjoint")
    interleave = mode == "interleave"
    yield "empty", "", not ordered
    yield "prefix", prefix, not ordered or mode in ("closed", "interleave")
    yield "one", prefix + "<d/>", extras
    yield "head", "<a/><b/><c/><d/>", extras
    yield "three", prefix + "<d/><d/><d/>", extras and mode != "bounded"
    yield "early", first + "<d/><b/><c/>", extras and (not ordered or interleave)
    yield "reverse", first + "<c/><b/><d/>", extras and not ordered
    yield "only-extra", "<d/>", extras and not ordered
    yield "foreign", prefix + '<p:b xmlns:p="urn:other"/>', mode != "closed"
    yield "text", prefix + "abc<d/>", False
    for name in ("a", "A", "b", "c"):
        yield "repeat-" + name, prefix + f"<{name}/>", extras and name == "A" and head != "member"


def variants(request):
    for name in (SEQUENCE, ALL):
        source, = [g for g in request if g["id"] == name]
        uri = source["rootUri"]
        ordered = name == SEQUENCE
        for mode, head in product(MODES, HEADS):
            group = deepcopy(source)
            group["id"] = f"{mode}/{head}/{name}"
            docs = group["documents"]
            docs[uri] = schema_variant(docs[uri], mode, head, ordered)
            for case in group["cases"]:
                if head != "member":
                    case["instance"] = case["instance"].replace("<A/>", "<a/>")
                if mode in ("closed", "disjoint"):
                    case["expected"] = "invalid"
            for label, children, valid in probes(ordered, mode, head):
                group["cases"].append(dict(id=label, instance=f"<root>{children}</root>",
                                           expected="valid" if valid else "invalid", schemaExpected="valid"))
            yield group


def validate_inputs(trials):
    check(len(trials) == 36, "schema inventory")
    for group in trials:
        ET.fromstring(group["documents"][group["rootUri"]])
        check(len(group["cases"]) == 16, group["id"])
        for case in group["cases"]:
            ET.fromstring(case["instance"])


def outcomes(group, case):
    mode, head, name = group.split("/", 2)
    check(mode in MODES and head in HEADS and name in (SEQUENCE, ALL), group)
    if mode == "closed" or (mode == "interleave" and name == SEQUENCE):
        return "Valid", case["expected"].capitalize()
    return "Unsupported", None


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 576, "case inventory")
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
    receipt = json.loads((HERE.parent / "lax-imported-choice/package-replay.json").read_bytes())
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
    print("Verified 196 original results and 576 sibling wildcard observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
