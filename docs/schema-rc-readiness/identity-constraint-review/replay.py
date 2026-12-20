"""Replay eight identity constraints against the qualified repeated wildcard package."""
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
from xml.dom import minidom

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-68-review/replay.py"))
check, digest, read = prior["check"], prior["digest"], prior["read"]
PREFIX = "MS-IdentityConstraint2006-07-15/"
CASES = ("idL054", "idH030", "idL085", "idL087", "idL088", "idZ006", "idG019", "idF029")
XS = "http://www.w3.org/2001/XMLSchema"


def nodes(doc, name):
    return list(doc.getElementsByTagNameNS(XS, name))


def controls(groups):
    for name in CASES:
        group, = [g for g in groups if g["id"] == PREFIX + name]
        forms = ["source", "removed"]
        if name.startswith("idL08"):
            forms.extend(["named", "named-reversed", "child-only", "local-unique"])
        if name == "idL054":
            forms.append("short-axis")
        if name == "idH030":
            forms.append("direct-field")
        if name == "idZ006":
            forms.append("outer-only")
        variants = ["original"]
        if name in ("idG019", "idF029"):
            variants.append("flatten")
        elif name != "idZ006":
            variants.append("inline")
        for form, shape, limit in product(forms, variants, ("original", "4")):
            trial = deepcopy(group)
            trial["id"] = f"{name}/{form}/{shape}/{limit}"
            trial["cases"][0]["expected"] = "probe"
            root = trial["rootUri"]
            doc = minidom.parseString(trial["documents"][root])
            if form == "removed":
                for tag in ("key", "keyref", "unique"):
                    for node in nodes(doc, tag):
                        node.parentNode.removeChild(node)
            elif form == "outer-only":
                for key in nodes(doc, "key")[1:]:
                    key.parentNode.removeChild(key)
            elif form in ("short-axis", "direct-field"):
                path = "myNS:row" if form == "short-axis" else "@myNS:val"
                nodes(doc, "field")[-1].setAttribute("xpath", path)
            elif form not in ("source", "removed"):
                key, = nodes(doc, "key")
                nodes(doc, "selector")[0].setAttribute("xpath", ".//myNS:t")
                first, second = nodes(doc, "field")
                first.setAttribute("xpath", "@myNS:col" if name == "idL088" else "@col")
                if form == "child-only":
                    key.removeChild(first)
                if form in ("named-reversed", "local-unique"):
                    key.insertBefore(second, first)
                if form == "local-unique":
                    doc.renameNode(key, XS, "xs:unique")
            if shape == "inline":
                ref, = [n for n in nodes(doc, "element") if n.hasAttribute("ref")]
                target, = [n for n in nodes(doc, "element") if n.getAttribute("name") == ref.getAttribute("ref")]
                replacement = target.cloneNode(True)
                replacement.setAttribute("maxOccurs", ref.getAttribute("maxOccurs"))
                ref.parentNode.replaceChild(replacement, ref)
                target.parentNode.removeChild(target)
            elif shape == "flatten":
                other, = [uri for uri in trial["documents"] if uri != root]
                base = minidom.parseString(trial["documents"].pop(other))
                if name == "idG019":
                    redefine, = nodes(doc, "redefine")
                    table, = nodes(base, "complexType")
                    nodes(table, "sequence")[0].appendChild(doc.importNode(nodes(redefine, "element")[0], True))
                    redefine.parentNode.replaceChild(doc.importNode(table, True), redefine)
                else:
                    link, = nodes(doc, "import")
                    link.parentNode.removeChild(link)
                    ref, = [n for n in nodes(doc, "element") if n.getAttribute("ref") == "import:r"]
                    ref.parentNode.replaceChild(doc.importNode(nodes(base, "element")[0], True), ref)
                    for field in nodes(doc, "field"):
                        field.setAttribute("xpath", "r")
                    for case in trial["cases"]:
                        case["instance"] = case["instance"].replace("import:r", "r")
            if limit == "4":
                for element in nodes(doc, "element"):
                    if element.getAttribute("maxOccurs") in ("unbounded", "11"):
                        element.setAttribute("maxOccurs", "4")
            if (form, shape, limit) != ("source", "original", "original"):
                trial["documents"][root] = doc.toxml()
            if name.startswith("idL08"):
                attr = "myNS:col" if name == "idL088" else "col"
                for label, rows in (("one", [("1", "a")]), ("missing", [(None, "a")]),
                                    ("duplicate", [("1", "a"), ("1", "a")]),
                                    ("different-row", [("1", "a"), ("1", "b")]),
                                    ("different-col", [("1", "a"), ("2", "a")])):
                    parts = []
                    for col, value in rows:
                        use = "" if col is None else f' {attr}="{col}"'
                        parts.append(f"<myNS:t{use}><myNS:row>{value}</myNS:row></myNS:t>")
                    xml = '<myNS:root xmlns:myNS="myNS.tempuri.org">' + "".join(parts) + "</myNS:root>"
                    trial["cases"].append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
            yield trial


def validate(groups, trials):
    check(len(trials) == len({t["id"] for t in trials}) == 118, "variant inventory")
    for name in CASES:
        source, = [g for g in groups if g["id"] == PREFIX + name]
        target, = [g for g in trials if g["id"] == name + "/source/original/original"]
        check(target["documents"] == source["documents"] and
              target["cases"][0] == dict(source["cases"][0], expected="probe"), "original payload")
    for trial in trials:
        for xml in list(trial["documents"].values()) + [case["instance"] for case in trial["cases"]]:
            minidom.parseString(xml)


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "imported-repeated-wildcard/package-replay.json")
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
          {("Valid", "Valid"): 80, ("Valid", "Invalid"): 56, ("Unsupported", None): 60}, "audit totals")
    selected = [r for r in rows if r["id"] in {PREFIX + name for name in CASES}]
    check(len(selected) == 8 and all(r["scalarCompile"] == "Unsupported" for r in selected), "targets")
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
    check(offset == len(results) == 478, "control inventory")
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
    print("Verified 196 original results and 478 controls in both sessions, plus 118 scalar compiler traces.")
