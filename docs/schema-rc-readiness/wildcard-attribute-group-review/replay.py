"""Replay wildG010 and attgC025/026 using the qualified strict singleton package."""
import argparse
from collections import Counter
from copy import deepcopy
from itertools import product
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
from urllib.parse import urljoin
from xml.dom import minidom
from xml.etree import ElementTree as ET

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-68-review/replay.py"))
check, digest, read = prior["check"], prior["digest"], prior["read"]
XHTML = "http://www.w3.org/1999/xhtml"
TARGET = "http://xsdtesting"
WILD = "MS-Wildcards2006-07-15/wildG010"
PAIR = ("MS-AttributeGroup2006-07-15/attgC025", "MS-AttributeGroup2006-07-15/attgC026")


def children(node):
    return [child for child in node.childNodes if child.nodeType == child.ELEMENT_NODE]


def probes(group, items):
    for label, xml in items:
        group["cases"].append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
    return group


def wildcard(group):
    local, foreign = "<bar>test</bar>", "<x:foo>test</x:foo>"
    pair = local + foreign
    items = [
        ("empty", ""), ("text", "text"), ("local", local), ("foreign", foreign),
        ("foreign-string", "<x:b>text</x:b>"), ("target-string", "<a:b>text</a:b>"),
        ("unknown-local", "<missing/>"), ("unknown-foreign", "<x:missing/>"),
        ("other", '<foo xmlns="urn:other"/>'), ("pair", pair), ("reverse", foreign + local),
        ("ten", pair * 5), ("eleven", pair * 5 + local),
    ]
    limits = {"list": "##local " + XHTML, "local": "##local", "foreign": XHTML,
              "target": "##targetNamespace", "any": "##any"}
    uri = group["rootUri"]
    for catalog, constraint, maximum in product(("both", "local", "foreign", "none"), limits, (10, 1)):
        key = f"{catalog}/{constraint}/{maximum}"
        trial = prior["variant"](group, key)
        if key == "both/list/10":
            trial["documents"] = deepcopy(group["documents"])
        else:
            doc = minidom.parseString(group["documents"][uri])
            for link in list(doc.getElementsByTagName("xsd:import")):
                kind = "foreign" if link.hasAttribute("namespace") else "local"
                if catalog not in ("both", kind):
                    del trial["documents"][urljoin(uri, link.getAttribute("schemaLocation"))]
                    link.parentNode.removeChild(link)
            particle, = doc.getElementsByTagName("xsd:any")
            particle.setAttribute("namespace", limits[constraint])
            particle.setAttribute("maxOccurs", str(maximum))
            trial["documents"][uri] = doc.toxml()
        yield probes(trial, ((label, f'<a:foo xmlns:a="{TARGET}" xmlns:x="{XHTML}">{body}</a:foo>')
                             for label, body in items))


def attributes(group):
    items = [
        ("absent", ""), ("equal", 'attFix="37"'), ("different", 'attFix="38"'),
        ("lexical", 'attFix="+0037"'), ("malformed", 'attFix="abc"'),
        ("currency", 'currency="EUR"'), ("model", 'model="raw"'),
        ("age", 'age="12"'), ("age-bad", 'age="1.2"'), ("overflow", 'age="2147483648"'),
        ("mixed", 'currency="EUR" model="raw" age="12" attFix="37"'),
        ("overflow-with-fix", 'age="2147483648" attFix="37"'),
        ("unknown-with-fix", 'other="x" attFix="37"'),
        ("currency-with-fix", 'currency="EUR" attFix="37"'),
        ("model-with-fix", 'model="raw" attFix="37"'),
        ("unknown", 'other="x"'), ("qualified", 'xmlns:t="urn:other" t:attFix="37"'),
    ]
    uri = group["rootUri"]
    library, = set(group["documents"]) - {uri}
    catalogs = ("full", "no-derived", "no-address", "car") if group["id"] == PAIR[0] else ("full",)
    for catalog, model, owner, numeric, fixed in product(
            catalogs, ("implicit", "string", "removed"), ("extension", "flat", "flat-no-base"),
            ("int", "integer"), ("fixed", "plain")):
        key = f"{catalog}/{model}/{owner}/{numeric}/{fixed}"
        trial = prior["variant"](group, key)
        if key != "full/implicit/extension/int/fixed":
            root = minidom.parseString(group["documents"][uri])
            lib = minidom.parseString(group["documents"][library])
            for member in children(lib.documentElement):
                if (catalog == "car" and member.getAttribute("name") != "car" or
                        catalog == "no-derived" and member.getAttribute("name") == "Address1" or
                        catalog == "no-address" and member.localName == "complexType"):
                    lib.documentElement.removeChild(member)
            for attr in list(lib.getElementsByTagName("xsd:attribute")):
                if fixed == "plain" and attr.getAttribute("name") == "attFix":
                    attr.removeAttribute("fixed")
                if attr.getAttribute("type") == "xsd:int":
                    attr.setAttribute("type", "xsd:" + numeric)
                if attr.getAttribute("name") == "model" and not attr.hasAttribute("type"):
                    if model == "string":
                        attr.setAttribute("type", "xsd:string")
                    elif model == "removed":
                        attr.parentNode.removeChild(attr)
            if owner != "extension":
                types = {e.getAttribute("name"): e for e in root.getElementsByTagName("xsd:complexType")}
                derived = types["testElem"]
                content, = children(derived)
                link, = derived.getElementsByTagName("xsd:attributeGroup")
                derived.removeChild(content)
                if owner == "flat":
                    currency, = children(types["foo"])
                    derived.appendChild(currency.cloneNode(True))
                derived.appendChild(link.cloneNode(True))
                root.documentElement.removeChild(types["foo"])
            trial["documents"] = {uri: root.toxml(), library: lib.toxml()}
        yield probes(trial, ((label, f"<doc><test {attrs}/></doc>") for label, attrs in items))


def controls(groups):
    by_id = {g["id"]: g for g in groups}
    yield from wildcard(by_id[WILD])
    for name in PAIR:
        yield from attributes(by_id[name])


def validate(groups, trials):
    check(len(trials) == len({g["id"] for g in trials}) == 220, "schema inventory")
    for group in trials:
        uri = group["rootUri"]
        doc = ET.fromstring(group["documents"][uri])
        links = {urljoin(uri, e.get("schemaLocation")): e.get("namespace") for e in doc
                 if e.tag in ("{" + prior["XS"] + "}include", "{" + prior["XS"] + "}import")}
        check(set(group["documents"]) == {uri, *links}, "catalog closure")
        for path, target in links.items():
            check(ET.fromstring(group["documents"][path]).get("targetNamespace") == target, "library namespace")
        count = 14 if group["id"].endswith(WILD) else 18
        check(len(group["cases"]) == len({c["id"] for c in group["cases"]}) == count, "case inventory")
        for case in group["cases"]:
            check(case["expected"] == "probe", "control label")
            ET.fromstring(case["instance"])
    for name in (WILD, *PAIR):
        source, = [g for g in groups if g["id"] == name]
        prefix = "both/list/10/" if name == WILD else "full/implicit/extension/int/fixed/"
        original, = [g for g in trials if g["id"] == prefix + name]
        check(original["documents"] == source["documents"] and
              original["cases"][0] == dict(source["cases"][0], expected="probe"), "original payload")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "strict-singleton-wildcard/package-replay.json")
    request = work / "audit196.input.json"
    shutil.copyfile(payload / request.name, request)
    check(digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, receipt["dllSha256"]
        shutil.copyfile(source, work / name)
        check(digest(work / name) == expected, name)

    def compare(source, output):
        subprocess.run(["dotnet", "Compare.dll", source, output, "2026"], cwd=work, check=True, timeout=180)
        return read(work / output)

    rows = compare(request.name, "audit.json")
    check(digest(work / "audit.json") == receipt["outputs"]["audit196"], "audit output")
    groups = read(request)
    prior["verify"](groups, rows)
    check(Counter((r["scalarCompile"], r["scalarAssessment"]) for r in rows) ==
          {("Valid", "Valid"): 78, ("Valid", "Invalid"): 55, ("Unsupported", None): 63}, "audit totals")
    selected = [r for r in rows if r["id"] in (WILD, *PAIR)]
    check(len(selected) == 3 and all(r["scalarCompile"] == "Unsupported" for r in selected), "targets")
    trials = list(controls(groups))
    validate(groups, trials)
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    prior["verify"](trials, results)
    traces = prior["trace"](trials, work)
    report = []
    offset = 0
    for trial, trace in zip(trials, traces, strict=True):
        end = offset + len(trial["cases"])
        section = results[offset:end]
        offset = end
        check(trace["id"] == trial["id"] and all(r["scalarCompile"] == trace["outcome"] for r in section),
              "trace disagreement")
        if trace["outcome"] == "Unsupported":
            check(trace["reason"] and all(r["scalarAssessment"] is None for r in section), "refusal drift")
        else:
            check(trace["outcome"] == "Valid", "unexpected schema verdict")
            trace["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in section}
        report.append(trace)
    check(offset == len(results) == 3800, "control inventory")
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        report = run(args.payload.resolve(), args.library.resolve(), Path(tmp))
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as output:
            json.dump(report, output, indent=2)
            output.write("\n")
    else:
        check(report == read(HERE / "review.json"), "diagnostic drift")
    print("Verified 196 original results and 3,800 controls in both sessions, plus 220 scalar compiler traces.")
