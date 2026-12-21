"""Reproduce the 29 unresolved cases on the mixed all package."""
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
          {("Valid", "Valid"): 102, ("Valid", "Invalid"): 65, ("Unsupported", None): 29}, "audit totals")
    check(all(r["scalarAssessment"] is None or r["scalarAssessment"].lower() == r["expected"]
              for r in rows), "wrong verdict")
    ids = {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}
    selected = [g for g in groups if g["id"] in ids]
    check(len(ids) == len(selected) == 29 and all(len(g["cases"]) == 1 for g in selected), "group inventory")
    return selected


def controls(groups):
    by_name = {g["id"].split("/")[-1]: g for g in groups}

    def variant(name, label, edits, cases):
        source = by_name[name]
        group = deepcopy(source)
        group.update(id=label + "/" + source["id"], original=False, cases=[])
        uri = group["rootUri"]
        schema = group["documents"][uri]
        for old, new in edits:
            check(schema.count(old) == 1, old)
            schema = schema.replace(old, new)
        group["documents"][uri] = schema
        for key, xml in cases.items():
            group["cases"].append(dict(id=key, instance=xml, expected="probe"))
        return group

    group_bounds = ' minOccurs="0" maxOccurs="unbounded"'
    child = '<element name="element" type="string"/>'
    for mode, edits in (
        ("singleton", [(group_bounds, "")]),
        ("optional", [(group_bounds, ' minOccurs="0"')]),
        ("bounded", [(group_bounds, ' minOccurs="0" maxOccurs="4"')]),
        ("child", [(group_bounds, ""), (child, child[:-2] + group_bounds + "/>")]),
        ("no-attribute", [('<attribute name="version" type="decimal"/>', "")]),
    ):
        cases = {}
        for label, attr in (("absent", ""), ("decimal", ' version="1.0"'), ("bad", ' version="oops"')):
            for count in (0, 1, 2, 4, 5, 15, 16):
                content = "<element>x</element>tail" * count
                cases[f"{label}-{count}"] = f'<root xmlns="a"{attr}>start{content}</root>'
        if mode == "child":
            cases["original"] = by_name["s3_4_1v11"]["cases"][0]["instance"]
            for count in range(3, 15):
                if count in (4, 5):
                    continue
                items = "<element>v</element>" * count
                cases[f"decimal-{count}"] = f'<root xmlns="a" version="1.0">{items}</root>'
            for label, content in (
                ("wrong", "<other/>"), ("unqualified", '<element xmlns=""/>'),
                ("foreign", '<element xmlns="urn:other"/>'), ("blank", "<element/>"),
                ("interleaved", "x<element>1</element><!--gap-->y<element>2</element>z"),
            ):
                cases[label] = f'<root xmlns="a">{content}</root>'
        yield variant("s3_4_1v11", mode, edits, cases)

    for scope in ("plain", "qualified"):
        for maximum in (1, 2, 5):
            if scope == "plain" and maximum == 2:
                continue
            edits = [(f'name="e{i}" maxOccurs="2"', f'name="e{i}" maxOccurs="{maximum}"') for i in (1, 2)]
            ns = ""
            if scope == "qualified":
                ns = ' xmlns="urn:review"'
                edits.append(("<xsd:schema ", '<xsd:schema targetNamespace="urn:review" elementFormDefault="qualified"' + ns + " "))
            cases = {}
            for first in (0, 1, 2, 3, 5, 6):
                for second in (0, 1, 2, 3, 5, 6):
                    content = "<e1/>" * first + "<e2/>" * second
                    cases[f"{first}-{second}"] = f"<doc{ns}>{content}</doc>"
            cases["reverse"] = f"<doc{ns}><e2/><e1/></doc>"
            cases["unknown"] = f"<doc{ns}><e1/><other/></doc>"
            trial = variant("particlesIc006", f"{scope}-{maximum}", edits, cases)
            if scope == "qualified":
                library, = [u for u in trial["documents"] if u != trial["rootUri"]]
                trial["documents"][library] = trial["documents"][library].replace(
                    "<xsd:schema ", '<xsd:schema elementFormDefault="qualified" ')
            yield trial

    error = """<xs:alternative test="@type='number'" type="xs:error" />"""
    fallback = '<xs:alternative type="tns:titleType"/>'
    for mode, replacement in (("fallback", fallback), ("append", error + fallback), ("single", "")):
        cases = {}
        for label, attr in (("text", ' type="text"'), ("number", ' type="number"'),
                            ("other", ' type="other"'), ("absent", "")):
            for count in (0, 1, 5, 6):
                content = f"<title{attr}>123</title>" * count
                cases[f"{label}-{count}"] = f'<t:root xmlns:t="http://xstest-tns">{content}</t:root>'
        yield variant("s3_12ii05", mode, [(error, replacement)], cases)

    for mode, edits in (
        ("use-only", [(' inheritable="true"', "")]),
        ("declaration-only", [(' inheritable="false"', "")]),
        ("neither", [(' inheritable="true"', ""), (' inheritable="false"', "")]),
        ("local", [('<xs:attribute ref="lang" inheritable="false"/>',
                    '<xs:attribute name="lang" type="xs:language" inheritable="false"/>'),
                   ('<xs:attribute name="lang" type="xs:language" inheritable="true"/>', "")]),
    ):
        cases = {}
        for label, attr in (("de", ' lang="de"'), ("fr", ' lang="fr"'), ("absent", "")):
            for child in ("de", "fr", "en", "other"):
                cases[f"{label}-{child}"] = f"<doc{attr}><chap><{child}/></chap></doc>"
        yield variant("cta0012", mode, edits, cases)


def validate(report):
    previous = read(HERE.parent / "remaining-33-review/review.json")
    resolved = {"All/all003", "VC/vc013", "MS-ComplexType2006-07-15/ctA049",
                "MS-Element2006-07-15/QFE1700f3"}
    originals = [r for r in previous if "case" in r and r["id"] not in resolved]
    check(len(originals) == 29 and report[:29] == originals, "original refusal drift")
    controls_by_id = {r["id"]: r for r in report[29:]}
    counts = Counter(v for r in controls_by_id.values() for v in r["assessments"].values())
    check(counts == {"Valid": 36, "Invalid": 74, "Unsupported": 2, None: 295}, "control totals")
    moved = controls_by_id["child/PopenContent/s3_4_1v11"]["assessments"]
    check(len(moved) == 37 and all(f"decimal-{n}" in moved for n in range(17)), "count inventory")
    for label, outcome in moved.items():
        if label.startswith("bad-") or label in ("wrong", "unqualified", "foreign"):
            expected = "Invalid"
        elif label in ("decimal-16", "absent-16"):
            expected = "Unsupported"
        else:
            expected = "Valid"
        check(outcome == expected, label)
    for name, valid in (
        ("singleton/PopenContent/s3_4_1v11", {"absent-1", "decimal-1"}),
        ("qualified-1/MS-Particles2006-07-15/particlesIc006", {"1-1"}),
        ("fallback/TypeAlternativeTests/s3_12ii05",
         {f"{label}-{n}" for label in ("text", "number", "other", "absent") for n in (1, 5)}),
    ):
        outcomes = controls_by_id[name]["assessments"]
        check({k for k, v in outcomes.items() if v == "Valid"} == valid and
              set(outcomes.values()) == {"Valid", "Invalid"}, name)


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "mixed-all-members/package-replay.json")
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
    check(len(trials) == 17 and len(results) == 407, "control inventory")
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
    validate(report)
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
    print("Verified both sessions on 196 originals and 407 controls, plus 29 scalar refusal traces.")
