"""Replay namespace-list and duration identity controls against the PR 229 library."""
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
WILD = "Wildcard/nsconstraint00302m1"
ZONE = "Zone/zone301"
XS = "{http://www.w3.org/2001/XMLSchema}"


def check(condition, message):
    if not condition:
        raise ValueError(message)


def inventory(request, rows):
    pending = {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}
    for kind, names in (("wildcard", ("any", "anyAttribute")), ("identity", ("key", "keyref", "unique"))):
        tags = {XS + name for name in names}
        selected = {}
        for group in request:
            if group["id"] in pending and any(node.tag in tags for doc in group["documents"].values()
                                               for node in ET.fromstring(doc).iter()):
                selected[group["id"]] = len(group["cases"])
        expected = (18, 24) if kind == "wildcard" else (12, 14)
        check((len(selected), sum(selected.values())) == expected, kind + " inventory")
        print(kind, *expected, sorted(selected))


def variants(request):
    wild, = [g for g in request if g["id"] == WILD]
    zone, = [g for g in request if g["id"] == ZONE]
    for style, size, has_global in product(("relative", "absolute", "mixed"), (1, 2), (True, False)):
        if style == "mixed" and size == 1:
            continue
        group = deepcopy(wild)
        group["id"] = f"{style}/{size}/{int(has_global)}/{WILD}"
        uri = group["rootUri"]
        schema = group["documents"][uri]
        first = "ns_test1" if style == "relative" else "urn:test1"
        second = "urn:test2" if style == "absolute" else "ns_test2"
        tokens = [first, second][:size]
        check(schema.count("ns_test1 ns_test2") == 1, "namespace list")
        schema = schema.replace("ns_test1 ns_test2", " ".join(tokens))
        declaration = '<xsd:attribute name="date" type="xsd:date"/>'
        check(schema.count(declaration) == 1, "global declaration")
        group["documents"][uri] = schema if has_global else schema.replace(declaration, "")
        for case in group["cases"]:
            case["instance"] = case["instance"].replace("ns_test1", first).replace("ns_test2", second)
            if size == 1:
                case["expected"] = "invalid"
        for label, attributes, valid in (
            ("empty", "", True), ("first", 'p:date="bad"', True), ("second", 'q:time="bad"', size == 2),
            ("foreign", 'u:date="1"', False), ("local", 'date="1"', False),
            ("case", 'v:date="1"', False), ("combined", 'p:date="bad" u:date="1"', False)):
            xml = (f'<a xmlns="nsConstraint" xmlns:p="{first}" xmlns:q="{second}" '
                   f'xmlns:u="urn:other" xmlns:v="{first.upper()}" {attributes}/>')
            group["cases"].append(dict(id=label, instance=xml, expected="valid" if valid else "invalid"))
        yield group

    for kind, constraint, occurs in product(("dayTimeDuration", "integer", "string"), ("none", "key", "both"), ("unbounded", "2", "1")):
        group = deepcopy(zone)
        group["id"] = f"{kind}/{constraint}/{occurs}/{ZONE}"
        uri = group["rootUri"]
        schema = group["documents"][uri]
        check(schema.count('type="xs:dayTimeDuration"') == 2, "duration declarations")
        schema = schema.replace('type="xs:dayTimeDuration"', f'type="xs:{kind}"')
        check(schema.count('maxOccurs="unbounded"') == 1, "occurrence inventory")
        schema = schema.replace('maxOccurs="unbounded"', f'maxOccurs="{occurs}"')
        if constraint != "both":
            start = schema.index("<xs:key " if constraint == "none" else "<xs:keyref ")
            schema = schema[:start] + schema[schema.index("</xs:keyref>") + len("</xs:keyref>"):]
        group["documents"][uri] = schema
        if kind != "dayTimeDuration":
            group["cases"] = []
        elif constraint != "both":
            for case in group["cases"]:
                case["expected"] = "valid"
        target, equal, other, bad = {
            "dayTimeDuration": ("P1D", "PT24H", "PT86400.001S", "P1M"),
            "integer": ("1", "+01", "2", "bad"),
            "string": ("a", "a", "A", None)
        }[kind]
        for label, values, valid in (
            ("same", [target], True), ("equal", [equal, equal], True),
            ("different", [other], constraint != "both"), ("missing", [], False),
            ("malformed", [bad], False)):
            if bad is None and label == "malformed":
                continue
            children = "".join(f"<equiv>{value}</equiv>" for value in values)
            xml = f"<doc><target>{target}</target>{children}</doc>"
            group["cases"].append(dict(id=label, instance=xml, expected="valid" if valid else "invalid"))
        if occurs == "1":
            for case in group["cases"]:
                if case["instance"].count("<equiv>") > 1:
                    case["expected"] = "invalid"
        yield group


def outcomes(group, case):
    if group.endswith("/" + WILD):
        supported = group.startswith("absolute/")
    else:
        _, constraint, occurs, name = group.split("/", 3)
        check(name == ZONE, group)
        supported = constraint == "none" and occurs != "unbounded"
    return ("Valid", case["expected"].capitalize()) if supported else ("Unsupported", None)


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 234, "case inventory")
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
    receipt = json.loads((HERE.parent / "fixed-integer-attribute-group/package-replay.json").read_bytes())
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
    inventory(original, json.loads((work / "audit.json").read_bytes()))
    trials = list(variants(original))
    controls = work / "controls.json"
    controls.write_text(json.dumps(trials), encoding="utf-8")
    compare(controls, work / "results.json")
    verify(trials, json.loads((work / "results.json").read_bytes()))
    print("Verified 196 original results and 234 wildcard and identity observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
