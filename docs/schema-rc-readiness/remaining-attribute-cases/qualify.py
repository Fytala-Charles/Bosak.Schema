"""Replay six remaining attribute cases against the implicit choice package."""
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

import sys
from urllib.parse import urljoin

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parent / "attribute-cases-review"))
import replay as previous

prior, check, digest, read = previous.prior, previous.check, previous.digest, previous.read
XS, elements = previous.XS, previous.elements
TARGETS = previous.REDEFINED | {"attgD005", "attQ019"}


def remove(node):
    node.parentNode.removeChild(node)


def add(parent, tag, **attrs):
    node = parent.ownerDocument.createElementNS(XS, "xsd:" + tag)
    for key, value in attrs.items():
        node.setAttribute(key, value)
    parent.appendChild(node)
    return node


def mixed(doc, layout, model, owner, facet):
    if layout == "flat":
        previous.flatten(doc)
    root, = elements(doc, "element")
    t, = elements(root, "complexType")
    if owner == "named":
        t.setAttribute("name", "Container")
        doc.documentElement.appendChild(t)
        root.setAttribute("type", "Container")
    if model == "plain":
        t.removeAttribute("mixed")
    if model in ("empty-sequence", "optional", "required"):
        seq = add(t, "sequence")
        t.insertBefore(seq, t.firstChild)
        if model != "empty-sequence":
            add(seq, "element", name="marker", type="xsd:string", minOccurs="0" if model == "optional" else "1")
    if facet == "int":
        remove(elements(doc, "simpleType")[0])
        for a in elements(doc, "attribute"):
            if a.getAttribute("type") == "mySimpleType":
                a.setAttribute("type", "xsd:int")


def fixed_group(doc, deps, route, fixed, scope):
    directive, = elements(doc, "redefine")
    source, = deps.values()
    car, = [g for g in elements(source, "attributeGroup") if g.getAttribute("name") == "car"]
    if scope == "minimal":
        for node in list(source.documentElement.childNodes):
            if node.nodeType == node.ELEMENT_NODE and node != car:
                remove(node)
    if fixed == "plain":
        next(a for a in elements(car, "attribute") if a.getAttribute("name") == "attFix").removeAttribute("fixed")
    if route == "self":
        for a in elements(directive, "attribute"):
            remove(a)
    if route in ("include", "local"):
        # Move any added use into the base for a one-directive control.
        for a in elements(directive, "attribute"):
            car.appendChild(source.importNode(a, True))
        if route == "include":
            doc.renameNode(directive, XS, "xsd:include")
            for child in list(directive.childNodes):
                remove(child)
        else:
            remove(directive)
            doc.documentElement.appendChild(doc.importNode(car, True))
            deps.clear()


def composition(doc, deps, uri, route, extra):
    first, second = [n for n in doc.documentElement.childNodes if n.localName in ("include", "redefine")]
    key = urljoin(uri, first.getAttribute("schemaLocation"))
    library = deps[key]
    if extra == "reduced":
        for node in elements(library, "element") + elements(first, "attribute"):
            remove(node)
    if route in ("inline-first", "include-both"):
        for node in elements(first, "attribute"):
            elements(library, "attributeGroup")[0].appendChild(library.importNode(node, True))
    if route == "inline-first":
        remove(first)
        for node in library.documentElement.childNodes:
            if node.nodeType == node.ELEMENT_NODE:
                doc.documentElement.appendChild(doc.importNode(node, True))
        del deps[key]
    if route in ("include-both", "include-second"):
        # Attach the second group's extension to its consumer in the entry.
        refs = elements(second, "attributeGroup")
        owner, = elements(doc, "complexType")
        owner.appendChild(refs[-1].cloneNode(True))
        for directive in ([first, second] if route == "include-both" else [second]):
            doc.renameNode(directive, XS, "xsd:include")
            for child in list(directive.childNodes):
                remove(child)


def imported(doc, deps, layout, kind, compositor):
    library, = deps.values()
    if kind != "omitted":
        for a in elements(library, "attribute"):
            a.setAttribute("type", "xsd:" + kind)
    if layout in ("group", "typed-group"):
        if layout == "typed-group":
            for a in elements(doc, "attribute"):
                if a.hasAttribute("name"):
                    a.setAttribute("type", "xsd:string")
        group = add(library.documentElement, "attributeGroup", name="foreign")
        for a in elements(library, "attribute"):
            group.appendChild(a)
        local = elements(doc, "attributeGroup")[0]
        for ref in elements(local, "attribute"):
            if ref.hasAttribute("ref"):
                remove(ref)
        add(local, "attributeGroup", ref="imp:foreign")
    if layout in ("flat", "wildcard"):
        elements(doc, "attributeGroup")[1].setAttribute("ref", "attG")
        previous.flatten(doc)
        named, = [t for t in elements(doc, "complexType") if t.hasAttribute("name")]
        child = elements(doc, "element")[1]
        child.removeAttribute("type")
        named.removeAttribute("name")
        child.appendChild(named)
        if layout == "wildcard":
            for a in elements(named, "attribute"):
                remove(a)
            add(named, "anyAttribute", namespace="http://importedXSD", processContents="strict")
    if compositor == "sequence":
        doc.renameNode(elements(doc, "choice")[0], XS, "xsd:sequence")


def variants(name):
    if name == "attgD005":
        return product(("groups", "flat"), ("mixed", "empty-sequence", "optional", "required", "plain"),
                       ("inline", "named"), ("facet", "int"))
    if name == "attQ019":
        return product(("source", "flat", "group", "typed-group", "wildcard"), ("omitted", "string", "integer"),
                       ("choice", "sequence"))
    if name in ("attgC006", "attgC007"):
        return ((route, fixed, scope) for route, fixed, scope in product(
            ("source", "self", "include", "local"), ("fixed", "plain"), ("full", "minimal"))
            if (name == "attgC007" and scope == "full") or
            (name == "attgC006" and route != "self" and (route != "local" or scope == "full")))
    routes = ("source", "inline-first", "include-both")
    return product(routes + (("include-second",) if name == "attgC038" else ()), ("full", "reduced"))


def probes(name):
    yield from previous.probes(name)
    if name == "attgD005":
        for body in ("", "word", "a<!--keep-->b", "<marker/>", "a<marker/>b", "<other/>"):
            yield f"<doc>{body}</doc>"
        for attr in ("foo", "att3", "att1", "unknown"):
            yield f"<doc {attr}='bad'>text</doc>"
    if name == "attQ019":
        for attrs in ("i:aga1='1'", "i:aga1='bad'", "i:aga1='1' i:aga2='2'", "i:other='1'"):
            yield ('<x:doc xmlns:x="http://xsdtesting" xmlns:i="http://importedXSD">'
                   f'<x:elem {attrs}/></x:doc>')


def controls(groups):
    for group in groups:
        name = group["id"].split("/")[-1]
        if name not in TARGETS:
            continue
        uri = group["rootUri"]
        for index, variant in enumerate(variants(name)):
            trial = deepcopy(group)
            trial["id"] = "/".join((name, *variant))
            if index:
                doc = minidom.parseString(group["documents"][uri])
                deps = {k: minidom.parseString(v) for k, v in group["documents"].items() if k != uri}
                if name == "attgD005":
                    mixed(doc, *variant)
                elif name == "attQ019":
                    imported(doc, deps, *variant)
                elif name in ("attgC006", "attgC007"):
                    fixed_group(doc, deps, *variant)
                else:
                    composition(doc, deps, uri, *variant)
                trial["documents"] = {uri: doc.toxml(), **{k: d.toxml() for k, d in deps.items()}}
            for i, xml in enumerate(probes(name)):
                trial["cases"].append(dict(id=f"probe-{i}", instance=xml, expected="probe", schemaExpected="valid"))
            yield trial


def validate(groups, trials):
    sources = {g["id"].split("/")[-1]: g for g in groups}
    check(len(trials) == len({t["id"] for t in trials}) == 102, "schema inventory")
    for name in TARGETS:
        selected = [t for t in trials if t["id"].startswith(name + "/")]
        check(len(selected) == len(list(variants(name))), name)
        check(selected[0]["documents"] == sources[name]["documents"], "source drift")
        for t in selected:
            check(t["cases"] == selected[0]["cases"] and t["cases"][0] == sources[name]["cases"][0],
                  "instance drift")
            for uri, xml in t["documents"].items():
                doc = minidom.parseString(xml)
                for tag in ("include", "redefine", "import"):
                    for ref in elements(doc, tag):
                        check(urljoin(uri, ref.getAttribute("schemaLocation")) in t["documents"], "missing dependency")


def run(payload, library, work, rebuilt=None):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "implicit-choice-attributes/package-replay.json")
    request = work / "audit196.input.json"
    shutil.copyfile(payload / request.name, request)
    check(digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, (rebuilt or receipt)["dllSha256"]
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
          {("Valid", "Valid"): 88, ("Valid", "Invalid"): 60, ("Unsupported", None): 48}, "audit totals")
    selected = [r for r in rows if r["id"].split("/")[-1] in TARGETS]
    check(len(selected) == 6 and all(r["scalarCompile"] == "Unsupported" for r in selected), "targets")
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
    check(offset == len(results) == 1476, "inventory")
    check(sum(r["outcome"] == "Valid" for r in report) == 45, "compiled inventory")
    for trial, item in zip(trials, report, strict=True):
        if trial["id"].split("/")[1:] == list(next(iter(variants(trial["id"].split("/")[0])))):
            check(item["outcome"] == "Unsupported", trial["id"])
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
    print("Verified 196 original results and 1,476 controls in both sessions, plus 102 scalar compiler traces.")
