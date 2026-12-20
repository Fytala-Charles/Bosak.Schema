"""Replay idF029 against the qualified nested reference package."""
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
TARGET = "MS-IdentityConstraint2006-07-15/idF029"
XS = "http://www.w3.org/2001/XMLSchema"
SHAPES = ("relative", "absolute", "local-ref", "local-inline")
LIMITS = ("unbounded", "4")
FIELDS = ("single", "repeat")
RULES = ("unique", "none")


def controls(groups):
    group, = [g for g in groups if g["id"] == TARGET]
    for shape, limit, field, rule in product(SHAPES, LIMITS, FIELDS, RULES):
        trial = deepcopy(group)
        trial["id"] = "/".join((shape, limit, field, rule))
        root = trial["rootUri"]
        files = trial["documents"]
        doc = minidom.parseString(files[root])
        case, = trial["cases"]
        case["expected"] = "probe"
        ns = "urn:import" if shape == "absolute" else "importNS"
        name = "import:r"
        owner, child = [e for e in doc.getElementsByTagNameNS(XS, "element") if e.hasAttribute("ref")]
        owner.setAttribute("maxOccurs", limit)
        if shape == "absolute":
            for uri in files:
                files[uri] = files[uri].replace("importNS", ns)
            case["instance"] = case["instance"].replace("importNS", ns)
        if shape.startswith("local-"):
            name = "r"
            other, = [uri for uri in files if uri != root]
            library = minidom.parseString(files.pop(other))
            declaration, = library.getElementsByTagNameNS(XS, "element")
            local = doc.importNode(declaration, True)
            link, = doc.getElementsByTagNameNS(XS, "import")
            doc.documentElement.removeChild(link)
            if shape == "local-ref":
                doc.documentElement.appendChild(local)
                child.setAttribute("ref", name)
            else:
                child.parentNode.replaceChild(local, child)
                child = local
            doc.getElementsByTagNameNS(XS, "field")[0].setAttribute("xpath", name)
            case["instance"] = case["instance"].replace("import:r", name)
        if field == "repeat":
            child.setAttribute("maxOccurs", "unbounded")
        if rule == "none":
            unique, = doc.getElementsByTagNameNS(XS, "unique")
            unique.parentNode.removeChild(unique)
        if (limit, field, rule) != ("unbounded", "single", "unique") or shape.startswith("local-"):
            files[root] = doc.toxml().replace("importNS", ns)

        def row(value, attr="1"):
            return f'<t val="{attr}"><{name}>{value}</{name}></t>'

        items = {
            "one": row("a"),
            "duplicate": row("a") + row("a", "2"),
            "spaces": row("a") + row(" a "),
            "distinct": row("a") + row("b"),
            "missing": "<t/>",
            "multiple": f"<t><{name}>a</{name}><{name}>b</{name}></t>",
            "wrong-namespace": '<t><r xmlns="urn:other">a</r></t>',
            "five": "".join(row(i) for i in range(5)),
            "sixteen": "".join(row(i) for i in range(16)),
            "seventeen": "".join(row(i) for i in range(17)),
        }
        for label, body in items.items():
            xml = f'<root xmlns:import="{ns}">{body}</root>'
            trial["cases"].append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
        yield trial


def validate(groups, trials):
    group, = [g for g in groups if g["id"] == TARGET]
    check({t["id"] for t in trials} == {"/".join(x) for x in product(SHAPES, LIMITS, FIELDS, RULES)}
          and len(trials) == 32, "variant inventory")
    for t in trials:
        shape, limit, field, rule = t["id"].split("/")
        files = t["documents"]
        imported = shape in ("relative", "absolute")
        check(len(files) == (2 if imported else 1), "catalog size")
        if imported and (limit, field, rule) == ("unbounded", "single", "unique"):
            ns = "urn:import" if shape == "absolute" else "importNS"
            original, = group["cases"]
            check(files == {k: v.replace("importNS", ns) for k, v in group["documents"].items()}
                  and t["cases"][0] == dict(original, expected="probe",
                                            instance=original["instance"].replace("importNS", ns)), "source drift")
        doc = minidom.parseString(files[t["rootUri"]])
        check(len(doc.getElementsByTagNameNS(XS, "unique")) == int(rule == "unique"), "rule drift")
        check(len(t["cases"]) == 11, "probe inventory")
        for case in t["cases"]:
            minidom.parseString(case["instance"])


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "nested-qualified-keyref/package-replay.json")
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
          {("Valid", "Valid"): 83, ("Valid", "Invalid"): 58, ("Unsupported", None): 55}, "audit totals")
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
    check(offset == len(results) == 352, "control inventory")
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
    print("Verified 196 original results and 352 controls in both sessions, plus 32 scalar compiler traces.")
