"""Isolate default and conditional error handling for s3_12ii05."""
import argparse
from collections import Counter
from copy import deepcopy
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-29-review/replay.py"))
read, check, digest, verify, trace = (prior[k] for k in ("read", "check", "digest", "verify", "trace"))
KEY = "TypeAlternativeTests/s3_12ii05"


def controls(source):
    text = """<xs:alternative test="@type='text'" type="tns:stringTitleType" />"""
    error = """<xs:alternative test="@type='number'" type="xs:error" />"""
    named = error.replace("xs:error", "tns:stringTitleType")
    default = '<xs:alternative type="tns:titleType"/>'
    cases = [dict(id="original", instance=source["cases"][0]["instance"], expected="probe")]

    def add(label, content):
        xml = f'<t:root xmlns:t="http://xstest-tns">{content}</t:root>'
        cases.append(dict(id=label, instance=xml, expected="probe"))

    for label, attr in (("text", ' type="text"'), ("number", ' type="number"'),
                        ("other", ' type="other"'), ("absent", ""),
                        ("case", ' type="Number"'), ("spaces", ' type=" number "')):
        for count in range(7):
            add(f"{label}-{count}", f"<title{attr}>123</title>" * count)
    for count in range(1, 6):
        for index in range(count):
            items = ['<title type="text">abc</title>'] * count
            items[index] = '<title type="number">abc</title>'
            add(f"position-{count}-{index}", "".join(items))
    add("foreign", '<t:title type="number"/>')
    add("unknown", '<other type="text"/>')
    add("empty-number", '<title type="number"/>')
    for label, branches in (
        ("original", [text, error]),
        ("explicit", [text, error, default]),
        ("reverse", [error, text]),
        ("reverse-explicit", [error, text, default]),
        ("error-only", [error, default]),
        ("error-default", [text, '<xs:alternative type="xs:error"/>']),
        ("named", [text, named]),
        ("named-explicit", [text, named, default]),
        ("text-only", [text]),
        ("text-explicit", [text, default]),
        ("overlap-named-first", [named, error, default]),
        ("overlap-error-first", [error, named, default]),
    ):
        trial = deepcopy(source)
        trial.update(id=label, original=False, cases=cases)
        uri = trial["rootUri"]
        schema = trial["documents"][uri]
        check(schema.count(text) == schema.count(error) == 1, "source alternatives")
        trial["documents"][uri] = schema.replace(error, "").replace(text, "".join(branches))
        yield trial


def validate(report):
    check(len(report) == 13 and report[0]["id"] == KEY and report[0]["expected"] == "invalid",
          "original inventory")
    for row in report:
        label = row["id"]
        if label in ("named-explicit", "text-explicit"):
            reason = None
        elif label in (KEY, "original", "error-default", "named"):
            reason = "Expected the declared mixed type as default."
        elif label == "text-only":
            reason = "Expected a finite local mixed alternative table."
        else:
            reason = "Expected lexical type equality and a named target."
        check(row["outcome"] == ("Unsupported" if reason else "Valid") and row["reason"] == reason,
              label)
        if label == KEY:
            continue
        outcomes = row["assessments"]
        check(len(outcomes) == 61, label)
        for case, actual in outcomes.items():
            invalid = case in ("foreign", "unknown") or (
                not case.startswith("position-") and case.endswith(("-0", "-6")))
            expected = None if reason else ("Invalid" if invalid else "Valid")
            check(actual == expected, (label, case, actual))
    counts = Counter(v for row in report[1:] for v in row["assessments"].values())
    check(counts == {"Valid": 94, "Invalid": 28, None: 610}, "control totals")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "bounded-anytype-restriction/package-replay.json")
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
    verify(groups, rows)
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 104, "Invalid": 65, None: 27}, "inventory")
    selected = [g for g in groups if g["id"] == KEY]
    source, = selected
    trials = list(controls(source))
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 12 and len(results) == 732, "control inventory")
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
    print("Verified both sessions on 196 originals and 732 controls, plus 13 compilation traces.")
