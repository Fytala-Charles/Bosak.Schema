"""Replay idG019 against the qualified imported uniqueness package."""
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
TARGET = "MS-IdentityConstraint2006-07-15/idG019"
XS = "http://www.w3.org/2001/XMLSchema"
ORIGINAL = "redefine/required/mixed/nested/unbounded"


def variants():
    for mode, base, content, rule, limit in product(
            ("redefine", "extension", "flat"), ("required", "optional"),
            ("mixed", "empty", "simple", "scalar"), ("nested", "leaf", "none"), ("unbounded", "4")):
        if content != "scalar" or rule == "none":
            yield mode, base, content, rule, limit


def nodes(doc, name):
    return list(doc.getElementsByTagNameNS(XS, name))


def controls(groups):
    group, = [g for g in groups if g["id"] == TARGET]
    for variant in variants():
        mode, base, content, rule, limit = variant
        trial = deepcopy(group)
        trial["id"] = "/".join(variant)
        root = trial["rootUri"]
        files = trial["documents"]
        other, = [uri for uri in files if uri != root]
        doc = minidom.parseString(files[root])
        library = minidom.parseString(files[other])
        basis, = nodes(library, "complexType")
        if base == "optional":
            nodes(basis, "element")[0].setAttribute("minOccurs", "0")
        redefine, = nodes(doc, "redefine")
        derived = nodes(redefine, "complexType")[0]
        child, = nodes(derived, "element")
        inline, = nodes(child, "complexType")
        if content == "scalar":
            child.removeChild(inline)
            child.setAttribute("type", "xsd:string")
        elif content != "mixed":
            inline.removeAttribute("mixed")
            if content == "simple":
                simple = doc.createElementNS(XS, "xsd:simpleContent")
                extension = doc.createElementNS(XS, "xsd:extension")
                extension.setAttribute("base", "xsd:string")
                extension.appendChild(nodes(inline, "attribute")[0])
                simple.appendChild(extension)
                inline.appendChild(simple)
        if mode != "redefine":
            files.pop(other)
            original = doc.importNode(basis, True)
            if mode == "extension":
                original.setAttribute("name", "basis")
                nodes(derived, "extension")[0].setAttribute("base", "basis")
                doc.documentElement.insertBefore(derived, redefine)
            else:
                nodes(original, "sequence")[0].appendChild(child)
            doc.documentElement.replaceChild(original, redefine)
        elif base == "optional":
            files[other] = library.toxml()
        key, = nodes(doc, "key")
        if rule == "none":
            key.parentNode.removeChild(key)
        elif rule == "leaf":
            nodes(key, "selector")[0].setAttribute("xpath", ".//c")
        owner, = [e for e in nodes(doc, "element") if e.hasAttribute("ref")]
        owner.setAttribute("maxOccurs", limit)
        if trial["id"] != ORIGINAL:
            files[root] = doc.toxml()

        def row(value, text="x", prefix="<r>r</r>"):
            attribute = "" if value is None or content == "scalar" else f' val="{value}"'
            return f"<t>{prefix}<c{attribute}>{text}</c></t>"

        case, = trial["cases"]
        case["expected"] = "probe"
        items = {
            "empty-text": row("a", ""),
            "text": row("a"),
            "duplicate": row("a", "") + row("a", ""),
            "distinct": row("a", "") + row("b", ""),
            "spaces": row("a", "") + row(" a ", ""),
            "missing-attribute": row(None, ""),
            "missing-base": row("a", "", ""),
            "wrong-order": "<t><c/><r>r</r></t>",
            "missing-child": "<t><r>r</r></t>",
            "extra-child": row("a", "<unexpected/>"),
            "five": "".join(row(i, "") for i in range(5)),
            "eight": "".join(row(i, "") for i in range(8)),
            "nine": "".join(row(i, "") for i in range(9)),
        }
        for label, body in items.items():
            trial["cases"].append(dict(id=label, instance=f"<root>{body}</root>",
                                       expected="probe", schemaExpected="valid"))
        yield trial


def validate(groups, trials):
    group, = [g for g in groups if g["id"] == TARGET]
    check(len(trials) == 120 and {t["id"] for t in trials} == {"/".join(v) for v in variants()},
          "schema inventory")
    for trial in trials:
        mode, base, content, rule, limit = trial["id"].split("/")
        files = trial["documents"]
        if trial["id"] == ORIGINAL:
            check(files == group["documents"] and trial["cases"][0] == dict(group["cases"][0], expected="probe"),
                  "original payload")
        root = minidom.parseString(files[trial["rootUri"]])
        check(len(files) == 1 + (mode == "redefine") and len(nodes(root, "redefine")) == (mode == "redefine"),
              "composition drift")
        docs = [minidom.parseString(xml) for xml in files.values()]
        elements = [e for doc in docs for e in nodes(doc, "element")]
        inherited, = [e for e in elements if e.getAttribute("name") == "r"]
        check(inherited.getAttribute("minOccurs") == ("0" if base == "optional" else ""), "base drift")
        owner, = [e for e in elements if e.getAttribute("ref") == "t"]
        check(owner.getAttribute("maxOccurs") == limit, "occurrence drift")
        check([s.getAttribute("xpath") for s in nodes(root, "selector")] ==
              {"none": [], "leaf": [".//c"], "nested": [".//t/c"]}[rule], "selector drift")
        check([f.getAttribute("xpath") for f in nodes(root, "field")] ==
              ([] if rule == "none" else ["@val"]), "field drift")
        child, = [e for e in elements if e.getAttribute("name") == "c"]
        check((child.getAttribute("type") == "xsd:string") == (content == "scalar")
              and len(nodes(child, "attribute")) == int(content != "scalar")
              and len(nodes(child, "simpleContent")) == int(content == "simple")
              and any(n.getAttribute("mixed") == "true" for n in nodes(child, "complexType")) ==
              (content == "mixed"), "content drift")
        check([e.getAttribute("base") for e in nodes(root, "extension")
               if e.parentNode.localName == "complexContent"] ==
              {"redefine": ["tabletype"], "extension": ["basis"], "flat": []}[mode], "base link drift")
        check(len(trial["cases"]) == len({case["id"] for case in trial["cases"]}) == 14, "probe inventory")
        for case in trial["cases"]:
            minidom.parseString(case["instance"])


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "imported-string-unique/package-replay.json")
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
          {("Valid", "Valid"): 84, ("Valid", "Invalid"): 58, ("Unsupported", None): 54}, "audit totals")
    selected = [r for r in rows if r["id"] == TARGET]
    check(len(selected) == 1 and all(r["scalarCompile"] == "Unsupported" for r in selected), "targets")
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
    check(offset == len(results) == 1680, "control inventory")
    check(Counter(r["phase"] for r in report) == {"assembly": 74, "compilation": 37, None: 9},
          "trace inventory")
    for item in report:
        if item["outcome"] == "Valid":
            check(item["id"].endswith("/none/4") and item["assessments"]["duplicate"] == "Valid"
                  and item["assessments"]["missing-attribute"] == "Valid", "keyless control drift")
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
    print("Verified 196 original results and 1680 controls in both sessions, plus 120 scalar compiler traces.")
