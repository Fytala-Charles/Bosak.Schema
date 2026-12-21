"""Reproduce the 33 unresolved cases on the recursive attribute path package."""
import argparse
from copy import deepcopy
from collections import Counter
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-68-review/replay.py"))
read, check, digest, verify, trace = (prior[k] for k in ("read", "check", "digest", "verify", "trace"))


def remaining(groups, rows):
    verify(groups, rows)
    check(len(groups) == len({g["id"] for g in groups}) == 178, "audit group inventory")
    check(Counter((r["scalarCompile"], r["scalarAssessment"]) for r in rows) ==
          {("Valid", "Valid"): 99, ("Valid", "Invalid"): 64, ("Unsupported", None): 33}, "audit totals")
    check(all(r["scalarAssessment"] is None or r["scalarAssessment"].lower() == r["expected"]
              for r in rows), "wrong verdict")
    ids = {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}
    selected = [g for g in groups if g["id"] in ids]
    check(len(ids) == len(selected) == 33 and all(len(g["cases"]) == 1 for g in selected), "group inventory")
    return selected


def controls(groups):
    by_name = {g["id"].split("/")[-1]: g for g in groups}

    def variant(name, label, edits, cases):
        group = deepcopy(by_name[name])
        group.update(id=label + "/" + group["id"], original=False)
        uri = group["rootUri"]
        schema = group["documents"][uri]
        for old, new in edits:
            check(schema.count(old) == 1, old)
            schema = schema.replace(old, new)
        group["documents"][uri] = schema
        group["cases"][0]["expected"] = "probe"
        for key, xml in cases.items():
            group["cases"].append(dict(id=key, instance=xml, expected="probe"))
        return group

    for kind in ("string", "anySimpleType", "implicit"):
        for note in ("metadata", "plain"):
            edits = []
            if kind != "implicit":
                edits.append(('name="attrTest"', f'name="attrTest" type="xs:{kind}"'))
            if note == "plain":
                edits.append((' foo:attr="testAttr"', ""))
            if not edits:
                continue
            yield variant("ctA049", kind + "-" + note, edits, {
                "absent": "<root/>", "empty": '<root attrTest=""/>',
                "unknown": '<root other="a"/>', "child": "<root><child/></root>"})

    remove = ('vc:typeUnavailable=" vc:list-of-QNames xs:integer "', "")
    for label, edits in (
        ("keep-x", [remove]), ("remove-x", [('<xs:attribute name="x" use="required" vc:typeUnavailable=" vc:list-of-QNames xs:integer "/>', "")]),
        ("typed", [remove, ('name="x"', 'name="x" type="xs:string"'), ('name="y"', 'name="y" type="xs:string"')]),
        ("no-sequence", [remove, ("<xs:sequence />", "")])):
        yield variant("vc013", label, edits, {
            "missing": "<temp/>", "empty": '<temp x=""/>', "both": '<temp x="abc" y="b"/>',
            "y-only": '<temp y="b"/>', "unknown": '<temp x="1" z="b"/>'})

    for limit in ("1", "2", "16", "17", "unbounded"):
        for kind in ("implicit", "string"):
            edits = []
            if limit != "unbounded":
                edits.append(('maxOccurs="unbounded"', f'maxOccurs="{limit}"'))
            if kind == "string":
                edits.append(('name="uid"', 'name="uid" type="xsd:string"'))
            if not edits:
                continue
            yield variant("QFE1700f3", kind + "-" + limit, edits, {
                "none": "<root/>", "one": "<root><uid/></root>", "two": "<root><uid/><uid/></root>",
                "nil": '<root xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"><uid xsi:nil="true"/></root>',
                "nil-text": '<root xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"><uid xsi:nil="true">x</uid></root>',
                "text": "<root><uid>x</uid></root>", "nested": "<root><uid><child/></uid></root>",
                "sixteen": "<root>" + "<uid/>" * 16 + "</root>",
                "seventeen": "<root>" + "<uid/>" * 17 + "</root>",
                "wrong": "<root><gid/></root>"})

    for label, edits in (
        ("no-mixed", [('mixed="1"', "")]),
        ("singleton", [('maxOccurs="unbounded"', 'maxOccurs="1"'),
                       ('name="a" minOccurs="0" maxOccurs="5"', 'name="a" minOccurs="0"'),
                       ('name="b" minOccurs="0" maxOccurs="5"', 'name="b" minOccurs="0"')])):
        yield variant("all003", label, edits, {
            "mixed": "<doc>text<a/></doc>", "repeated": "<doc><a/><a/></doc>", "unknown": "<doc><e/></doc>"})


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "recursive-attribute-paths/package-replay.json")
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
    selected = remaining(read(request), rows)
    trials = list(controls(selected))
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 20 and len(results) == 156, "control inventory")
    check(len({g["id"] for g in trials}) == len(trials), "duplicate control")
    check(len({(r["id"], r["caseId"]) for r in results}) == len(results), "duplicate observation")
    traces = trace(selected + trials, work)
    index = {r["id"]: r for r in rows + results}
    categories = {key: category for key, category, *_ in read(HERE.parent / "audit-97/CASES.json")["rows"]}
    original_ids = {g["id"] for g in selected}
    report = []
    for group, diagnostic in zip(selected + trials, traces, strict=True):
        name = group["id"]
        row = index[name]
        check(all(r["scalarCompile"] == row["scalarCompile"] for r in results if r["id"] == name),
              "inconsistent control compilation")
        check(diagnostic["id"] == name and diagnostic["outcome"] == row["scalarCompile"], "trace disagreement")
        if row["scalarCompile"] == "Unsupported":
            check(diagnostic["reason"] and diagnostic["phase"], "missing reason")
        if name in original_ids:
            diagnostic.update(case=row["caseId"], expected=row["expected"], category=categories[row["caseId"]])
        else:
            diagnostic["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in results if r["id"] == name}
        report.append(diagnostic)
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
    print("Verified both sessions on 196 originals and 156 controls, plus 33 scalar refusal traces.")
