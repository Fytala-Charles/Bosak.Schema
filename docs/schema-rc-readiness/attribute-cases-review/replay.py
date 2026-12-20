"""Replay ten attribute cases against the local key package."""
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
XS = "http://www.w3.org/2001/XMLSchema"
CHOICES = {"attF003", "attJ008", "attMa001", "attMb008", "attQ019"}
REDEFINED = {"attgC006", "attgC007", "attgC036", "attgC038"}
TARGETS = CHOICES | REDEFINED | {"attgD005"}


def probes(name):
    if name in ("attF003", "attJ008"):
        for root, child in (("", ""), ("x1='1' x2='2'", "bar='ok'"), ("x1='1' x2='2'", ""),
                            ("", "bar='ok'"), ("foo='x'", ""), ("bar='ok'", "bar='ok'")):
            yield f"<doc {root}><elem att1='a' att2='b' {child}/></doc>"
        yield "<doc><elem att1='a'/></doc>"
        yield "<doc x1='1' x2='2'><elem att1='a' bar='ok'/></doc>"
    elif name in CHOICES:
        attrs = {
            "attMa001": ["x:ga1='1' x:ga2='2'", "x:ga1='x'", "ga2='2'", "x:ga2='x'"],
            "attMb008": ["ca1='a' x:ca2='b'", "x:ca1='a'", "ca2='b'", "x:ca2='b'"],
            "attQ019": ["x:aga1='a' i:aga1='b'", "aga1='a'", "i:aga2='x'", "x:aga2='y'"],
        }
        for use in ["", *attrs[name], "other='x'"]:
            yield ('<x:doc xmlns:x="http://xsdtesting" xmlns:i="http://importedXSD">'
                   f'<x:elem {use}/></x:doc>')
    elif name in ("attgC006", "attgC007"):
        for use in ["", "attFix='37'", "attFix='038'", "attFix='+037'", "attFix='x'", "foo='x'", "age='8'",
                    "foo='x' attFix='37'", "age='8' attFix='37'"]:
            yield f"<doc><test {use}/></doc>"
    elif name in REDEFINED:
        for use in ["", "att='x'", "att4='x'", "att5='false'", "att5='x'", "foo1='x'", "extFoo='1'", "extFoo='x'"]:
            yield f"<doc {use}/>"
    else:
        for value, text in product(("0", "1", "99", "100", "x"), ("", "text")):
            yield f"<doc bar='{value}'>{text}</doc>"


def elements(node, tag):
    return list(node.getElementsByTagNameNS(XS, tag))


def expand(doc, documents):
    # These four catalogs extend their own previous group exactly once.
    groups = {g.getAttribute("name"): g for g in elements(doc, "attributeGroup")
              if g.parentNode == doc.documentElement}
    for xml in documents:
        for group in elements(minidom.parseString(xml), "attributeGroup"):
            if group.hasAttribute("name"):
                groups[group.getAttribute("name")] = group
    for directive in elements(doc, "redefine"):
        for group in elements(directive, "attributeGroup"):
            if not group.hasAttribute("name"):
                continue
            name = group.getAttribute("name")
            ref, = [r for r in elements(group, "attributeGroup") if r.getAttribute("ref") == name]
            for node in groups[name].childNodes:
                group.insertBefore(doc.importNode(node, True), ref)
            group.removeChild(ref)
            groups[name] = group
    for tag in ("include", "redefine", "attributeGroup"):
        for node in elements(doc, tag):
            if node.parentNode == doc.documentElement:
                node.parentNode.removeChild(node)
    for group in groups.values():
        doc.documentElement.appendChild(doc.importNode(group, True))


def flatten(doc):
    groups = {g.getAttribute("name"): g for g in elements(doc, "attributeGroup") if g.hasAttribute("name")}
    for group in groups.values():
        group.parentNode.removeChild(group)
    for _ in range(5):
        refs = elements(doc, "attributeGroup")
        if not refs:
            return
        for ref in refs:
            for node in groups[ref.getAttribute("ref")].childNodes:
                if node.localName in ("attribute", "attributeGroup"):
                    ref.parentNode.insertBefore(node.cloneNode(True), ref)
            ref.parentNode.removeChild(ref)
    raise ValueError("unexpected group recursion")


def variants(name):
    if name == "attQ019":
        return product(("choice", "sequence"), ("original", "string"),
                       ("original", "inline", "local", "imported", "unused"))
    if name in CHOICES:
        return product(("choice", "sequence"), (("original",) if name == "attMa001" else ("original", "string")), ("original", "inline"))
    if name in REDEFINED:
        return product(("source", "groups", "flat"), (("original",) if name in ("attgC036", "attgC038") else ("original", "string")), ("original",))
    return product(("groups", "flat"), ("facet", "int"), ("mixed", "empty"))


def controls(groups):
    for group in groups:
        name = group["id"].split("/")[-1]
        if name not in TARGETS:
            continue
        uri = group["rootUri"]
        for index, (shape, types, owner) in enumerate(variants(name)):
            trial = deepcopy(group)
            trial["id"] = "/".join((name, shape, types, owner))
            docs = trial["documents"]
            doc = minidom.parseString(docs[uri])
            if name in REDEFINED and shape != "source":
                expand(doc, [xml for key, xml in docs.items() if key != uri])
                trial["documents"] = docs = {uri: docs[uri]}
            if shape == "flat":
                flatten(doc)
            if shape == "sequence":
                choice, = elements(doc, "choice")
                doc.renameNode(choice, XS, "xsd:sequence")
            if owner in ("local", "imported", "unused"):
                for use in elements(doc, "attribute"):
                    if use.hasAttribute("ref") != (owner == "imported"):
                        use.parentNode.removeChild(use)
                if owner == "local":
                    directive, = elements(doc, "import")
                    directive.parentNode.removeChild(directive)
                    trial["documents"] = docs = {uri: docs[uri]}
            if owner == "inline":
                child, = [e for e in elements(doc, "element") if e.getAttribute("name") == "elem"]
                if child.hasAttribute("type"):
                    t, = [e for e in elements(doc, "complexType") if e.getAttribute("name") == "attRef"]
                    t.removeAttribute("name")
                    child.removeAttribute("type")
                    child.appendChild(t)
                else:
                    t, = elements(child, "complexType")
                    t.setAttribute("name", "attRef")
                    doc.documentElement.appendChild(t)
                    child.setAttribute("type", "x:attRef")
                    trial["id"] = trial["id"].replace("/inline", "/named")
            if owner == "empty":
                elements(doc, "complexType")[0].removeAttribute("mixed")
            if types == "int":
                t, = elements(doc, "simpleType")
                t.parentNode.removeChild(t)
                for use in elements(doc, "attribute"):
                    if use.getAttribute("type") == "mySimpleType":
                        use.setAttribute("type", "xsd:int")
            if index:
                docs[uri] = doc.toxml()
            if types == "string":
                for key, xml in list(docs.items()):
                    part = minidom.parseString(xml)
                    for use in elements(part, "attribute"):
                        if use.hasAttribute("name") and not use.hasAttribute("type"):
                            use.setAttribute("type", "xsd:string")
                    docs[key] = part.toxml()
            for i, xml in enumerate(probes(name)):
                trial["cases"].append(dict(id=f"probe-{i}", instance=xml, expected="probe", schemaExpected="valid"))
            yield trial


def validate(groups, trials):
    sources = {g["id"].split("/")[-1]: g for g in groups}
    check(len(trials) == len({t["id"] for t in trials}) == 74, "variant inventory")
    for name in TARGETS:
        selected = [t for t in trials if t["id"].startswith(name + "/")]
        check(len(selected) == len(list(variants(name))), name)
        check(selected[0]["documents"] == sources[name]["documents"], "source drift")
        for t in selected:
            check(t["cases"] == selected[0]["cases"] and t["cases"][0] == sources[name]["cases"][0],
                  "instance drift")
            for xml in t["documents"].values():
                minidom.parseString(xml)


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "local-key-scopes/package-replay.json")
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
          {("Valid", "Valid"): 86, ("Valid", "Invalid"): 58, ("Unsupported", None): 52}, "audit totals")
    selected = [r for r in rows if r["id"].split("/")[-1] in TARGETS]
    check(len(selected) == 10 and all(r["scalarCompile"] == "Unsupported" for r in selected), "targets")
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
    check(offset == len(results) == 630, "control inventory")
    check(sum(r["outcome"] == "Valid" for r in report) == 23, "compiled inventory")
    refused = [(r["id"], key) for r in report for key, value in r.get("assessments", {}).items()
               if value == "Unsupported"]
    check(len(refused) == 18 and all(name.startswith(("attgC006/", "attgC007/")) and
                                   key in ("probe-0", "probe-5", "probe-6") for name, key in refused),
          "fixed use refusal drift")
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
    print("Verified 196 original results and 630 controls in both sessions, plus 74 scalar compiler traces.")
