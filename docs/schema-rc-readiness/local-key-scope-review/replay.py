"""Replay idZ006 against the qualified mixed row package."""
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
TARGET = "MS-IdentityConstraint2006-07-15/idZ006"
XS = "http://www.w3.org/2001/XMLSchema"
KEYS = ("a", "bb", "cc", "bc")
LIMITS = {
    "original": ("unbounded", "11", "11", "11"),
    "single": ("1", "1", "1", "1"),
    "two": ("2", "2", "2", "2"),
    "four": ("4", "4", "4", "4"),
    "outer": ("unbounded", "1", "1", "1"),
    "groups": ("1", "11", "1", "1"),
    "rows": ("1", "1", "11", "1"),
    "nested": ("1", "1", "1", "11"),
}
ORIGINAL = "full/original/all"


def variants():
    for shape, limit, keys in product(("full", "shallow"), LIMITS, ("all", "none", *KEYS)):
        if shape == "shallow" and (keys == "bc" or limit == "nested"):
            continue
        yield shape, limit, keys
    for shape, keys in product(("optional", "two-c"), ("all", "none", *KEYS)):
        yield shape, "original", keys
    yield "five-level", "single", "none"
    # Hold the shallow path at four levels while bracketing the 64-node budget.
    yield "shallow", "65-nodes", "none"
    for count in (14, 15, 16):
        yield "shallow", str(count), "none"


def elements(doc, tag):
    return list(doc.getElementsByTagNameNS(XS, tag))


def types(doc):
    return {e.getAttribute("name"): e for e in elements(doc, "complexType")}


def particles(doc):
    table = types(doc)
    return [elements(table[name], "element")[0] for name in ("rType", "aType", "bsType", "bType")
            if elements(table[name], "element")]


def limits(label):
    if label == "65-nodes":
        return ("1", "4", "14", "1")
    return LIMITS[label] if label in LIMITS else ("1", "4", label, "1")


def probes():
    def owner(body):
        return f'<a att_a="a">{body}</a>'

    def group(body):
        return f"<bs>{body}</bs>"

    def row(value, body=""):
        return f'<b att_b="{value}">{body}</b>'

    def leaf(value):
        return f'<c att_c="{value}"/>'

    cs = "<cs>" + leaf("x") + "</cs>"
    pair = "<cs>" + leaf("x") * 2 + "</cs>"
    rows = group(row("x") + row("y"))
    yield "minimal", owner("")
    yield "no-a", ""
    yield "same-a", owner("") * 2
    yield "same-b-in-group", owner(group(row("x") * 2))
    yield "same-b-across-groups", owner(rows * 2)
    yield "same-b-across-owners", owner(rows) * 2
    yield "spaces", owner(group(row("x") + row(" x ")))
    yield "same-c-in-outer", owner(pair)
    yield "same-c-in-inner", owner(group(row("x", pair)))
    yield "same-c-across-inner", owner(group(row("x", cs * 2)))
    yield "same-c-across-paths", owner(group(row("x", cs)) + cs)
    yield "missing-a", "<a/>"
    yield "missing-b", owner(group("<b/>"))
    yield "missing-outer-c", owner("<cs><c/></cs>")
    yield "missing-inner-c", owner(group(row("x", "<cs><c/></cs>")))
    yield "wrong-order", owner(cs + rows)
    yield "eleven-b", owner(group("".join(row(i) for i in range(11))))
    yield "twelve-b", owner(group("".join(row(i) for i in range(12))))
    yield "eleven-groups", owner(group("") * 11)
    yield "twelve-groups", owner(group("") * 12)
    yield "eleven-inner", owner(group(row("x", cs * 11)))
    yield "twelve-inner", owner(group(row("x", cs * 12)))
    yield "many-owners", owner("") * 64
    yield "full-64", owner(group("".join(row(i) for i in range(14))) * 4 + cs)


def controls(groups):
    group, = [g for g in groups if g["id"] == TARGET]
    for shape, limit, keys in variants():
        trial = deepcopy(group)
        trial["id"] = f"{shape}/{limit}/{keys}"
        uri = trial["rootUri"]
        doc = minidom.parseString(trial["documents"][uri])
        for node, maximum in zip(particles(doc), limits(limit), strict=True):
            node.setAttribute("maxOccurs", maximum)
        if shape == "shallow":
            seq, = elements(types(doc)["bType"], "sequence")
            seq.parentNode.removeChild(seq)
        if shape == "five-level":
            child = particles(doc)[3]
            child.setAttribute("name", "c")
            child.setAttribute("type", "cType")
        if shape == "optional":
            for attribute in elements(doc, "attribute"):
                attribute.removeAttribute("use")
        if shape == "two-c" or limit == "65-nodes":
            elements(types(doc)["csType"], "element")[0].setAttribute("maxOccurs", "2")
        for key in elements(doc, "key"):
            if keys not in ("all", key.getAttribute("name")):
                key.parentNode.removeChild(key)
        if trial["id"] != ORIGINAL:
            trial["documents"][uri] = doc.toxml()
        trial["cases"][0]["expected"] = "probe"
        for label, body in probes():
            trial["cases"].append(dict(id=label, instance=f"<root>{body}</root>",
                                       expected="probe", schemaExpected="valid"))
        yield trial


def validate(groups, trials):
    group, = [g for g in groups if g["id"] == TARGET]
    check(len(trials) == 100 and {t["id"] for t in trials} == {"/".join(v) for v in variants()},
          "schema inventory")
    for trial in trials:
        shape, limit, keys = trial["id"].split("/")
        if trial["id"] == ORIGINAL:
            check(trial["documents"] == group["documents"] and
                  trial["cases"][0] == dict(group["cases"][0], expected="probe"), "original payload")
        doc = minidom.parseString(trial["documents"][trial["rootUri"]])
        table = types(doc)
        expected = set(KEYS) if keys == "all" else set() if keys == "none" else {keys}
        if shape == "shallow":
            expected.discard("bc")
        check({e.getAttribute("name") for e in elements(doc, "key")} == expected, "key drift")
        for key in elements(doc, "key"):
            name = key.getAttribute("name")
            owner, selector = {"a": ("a", "a"), "bb": ("bs", "b"), "cc": ("cs", "c"), "bc": ("cs", "c")}[name]
            check(key.parentNode.getAttribute("name") == owner and
                  elements(key, "selector")[0].getAttribute("xpath") == selector and
                  elements(key, "field")[0].getAttribute("xpath") == "@att_" + selector, "key binding drift")
            check(key.parentNode.parentNode.parentNode.getAttribute("name") ==
                  {"a": "rType", "bb": "aType", "cc": "aType", "bc": "bType"}[name], "scope drift")
        check(bool(elements(table["bType"], "sequence")) == (shape != "shallow"), "depth drift")
        if shape != "shallow":
            check(particles(doc)[3].getAttribute("type") == ("cType" if shape == "five-level" else "csType"),
                  "nested path drift")
        check(tuple(e.getAttribute("maxOccurs") for e in particles(doc)) ==
              limits(limit)[:3 if shape == "shallow" else 4], "limit drift")
        check(elements(table["csType"], "element")[0].getAttribute("maxOccurs") ==
              ("2" if shape == "two-c" or limit == "65-nodes" else "1"), "leaf drift")
        check(all(a.getAttribute("use") == ("" if shape == "optional" else "required")
                  for a in elements(doc, "attribute")), "attribute drift")
        check(len(trial["cases"]) == len({case["id"] for case in trial["cases"]}) == 25, "probe inventory")
        for case in trial["cases"]:
            minidom.parseString(case["instance"])


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "redefined-mixed-key/package-replay.json")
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
          {("Valid", "Valid"): 85, ("Valid", "Invalid"): 58, ("Unsupported", None): 53}, "audit totals")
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
    check(offset == len(results) == 2500, "control inventory")
    compiled = {r["id"]: r["assessments"] for r in report if r["outcome"] == "Valid"}
    check(set(compiled) == {f"shallow/{label}/none" for label in ("single", "two", "groups", "rows", "14")},
          "compilation drift")
    check(compiled["shallow/14/none"]["full-64"] == "Valid", "64-element boundary")
    check(compiled["shallow/two/none"]["same-b-in-group"] == "Valid", "keyless duplicate control")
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
    print("Verified 196 original results and 2500 controls in both sessions, plus 100 scalar compiler traces.")
