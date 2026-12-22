"""Isolate mixed title restrictions and inline defaults for s3_12v03."""
import argparse
from collections import Counter
from copy import deepcopy
import json
from pathlib import Path
import re
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-29-review/replay.py"))
read, check, digest, verify, trace = (prior[k] for k in ("read", "check", "digest", "verify", "trace"))
KEY = "TypeAlternativeTests/s3_12v03"


def controls(source):
    cases = [dict(id="original", instance=source["cases"][0]["instance"], expected="probe")]

    def add(label, content):
        xml = f'<t:root xmlns:t="http://xstest-tns">{content}</t:root>'
        cases.append(dict(id=label, instance=xml, expected="probe"))

    for label, attr in (("text", ' type="text"'), ("number", ' type="number"'),
                        ("other", ' type="other"'), ("absent", ""),
                        ("case", ' type="Number"'), ("spaces", ' type=" number "')):
        for count in range(7):
            for value in ("007", "abc"):
                add(f"{label}-{count}-{value}", f"<title{attr}>{value}</title>" * count)
    for count in range(1, 6):
        for index in range(count):
            items = ['<title type="text">abc</title>'] * count
            items[index] = '<title type="number">abc</title>'
            add(f"position-{count}-{index}", "".join(items))
    add("foreign", '<t:title type="number">12</t:title>')
    add("unknown", '<other type="text"/>')
    add("empty-number", '<title type="number"/>')
    add("decimal", '<title type="number">1.2</title>')
    add("extra", '<title type="text" extra="x"/>')

    uri = source["rootUri"]
    schema = source["documents"][uri]
    blocks = []
    for match in re.finditer(r"<xs:alternative\b.*?</xs:alternative>", schema, re.S):
        blocks.append(match.span())
    check(len(blocks) == 3, "original table")

    def variant(owner, metadata, content, default):
        trial = deepcopy(source)
        name = f"{owner}/{metadata}/{content}/{default}"
        trial.update(id=name, original=False, cases=cases)
        body = schema
        for index in (2, 1, 0):
            start, end = blocks[index]
            branch = schema[start:end]
            if index == 2 and default == "declared":
                branch = '<xs:alternative id="id4" type="tns:titleType"/>'
            if index < 2 and content != "mixed":
                kind = "integer" if index == 1 and content == "integer" else "string"
                branch = branch[:branch.index(">") + 1] + f"""
                    <xs:complexType><xs:simpleContent><xs:restriction base="tns:titleType">
                      <xs:simpleType><xs:restriction base="xs:{kind}"/></xs:simpleType>
                    </xs:restriction></xs:simpleContent></xs:complexType>
                  </xs:alternative>"""
            body = body[:start] + branch + body[end:]
        if owner == "typed":
            body = body.replace('name="title" maxOccurs', 'name="title" type="tns:titleType" maxOccurs')
        if metadata == "bare":
            body = re.sub(r' id="id[1-4]"', "", body)
        trial["documents"][uri] = body
        return trial

    for owner in ("original", "typed"):
        for metadata in ("ids", "bare"):
            for content in ("mixed", "string", "integer"):
                for default in ("inline", "declared"):
                    yield variant(owner, metadata, content, default)

    # Reintroduce one schema ID at a time into the admitted string control.
    for index in range(1, 5):
        trial = variant("typed", "ids", "string", "declared")
        trial["id"] = f"isolate/id{index}"
        body = re.sub(r' id="id[124]"', lambda m: m[0] if f"id{index}" in m[0] else "", trial["documents"][uri])
        if index == 3:
            body = body.replace("<xs:complexType><xs:simpleContent>",
                                '<xs:complexType id="id3"><xs:simpleContent>', 1)
        check(body.count(' id="') == 1, trial["id"])
        trial["documents"][uri] = body
        yield trial

    trial = variant("original", "bare", "string", "declared")
    trial["id"] = "isolate/anyType"
    trial["documents"][uri] = trial["documents"][uri].replace(
        'name="title" maxOccurs', 'name="title" type="xs:anyType" maxOccurs')
    yield trial

    trial = variant("typed", "bare", "mixed", "declared")
    trial["id"] = "isolate/complexContent"
    trial["documents"][uri] = trial["documents"][uri].replace('<xs:complexType mixed="true">', '<xs:complexType>')
    yield trial


def validate(report):
    check(len(report) == 31 and report[0]["id"] == KEY and report[0]["expected"] == "valid",
          "original inventory")
    for row in report:
        name = row["id"]
        if name in (KEY, "isolate/anyType") or name.startswith("original/"):
            reason = "Mixed content requires a supported sequence."
        elif name == "isolate/complexContent":
            reason = "Unexpected schema child structure."
        elif name.startswith(("typed/ids/", "typed/bare/mixed/", "isolate/id")):
            reason = "Unsupported schema attribute."
        elif name.endswith("/inline"):
            reason = "Expected one tested inline complex type."
        else:
            reason = None
        check(row["outcome"] == ("Unsupported" if reason else "Valid") and row["reason"] == reason, name)
        if name == KEY:
            continue
        numeric = name == "typed/bare/integer/declared"
        if not reason:
            number = "Integer/7" if numeric else "String/007"
            check(row["values"] == ["String/007", number, "String/007", "String/abc", "String/007"], name)
        check(len(row["assessments"]) == 105, name)
        for case, actual in row["assessments"].items():
            invalid = case in ("foreign", "unknown", "extra") or "-0-" in case or "-6-" in case
            if numeric:
                invalid |= (case in ("empty-number", "decimal") or case.startswith("position-") or
                            case.startswith("number-") and case.endswith("-abc"))
            expected = None if reason else ("Invalid" if invalid else "Valid")
            check(actual == expected, (name, case, actual))
    counts = Counter(v for row in report[1:] for v in row["assessments"].values())
    check(counts == {"Valid": 134, "Invalid": 76, None: 2940}, "control totals")


typed_reads = runpy.run_path(str(HERE.parent / "inline-title-review/replay.py"))["typed_reads"]


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "inline-title-alternatives/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 106, "Invalid": 67, None: 23}, "inventory")
    selected = [g for g in groups if g["id"] == KEY]
    source, = selected
    trials = list(controls(source))
    check(trials[0]["documents"] == source["documents"], "original reconstruction")
    check(len({g["documents"][source["rootUri"]] for g in trials}) == 30, "distinct schemas")
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 30 and len(results) == 3150, "control inventory")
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
    admitted = {r["id"] for r in report if r["outcome"] == "Valid"}
    typed = typed_reads([g for g in trials if g["id"] in admitted], work)
    check(typed.keys() == admitted, "typed inventory")
    for row in report:
        if row["id"] in typed:
            row["values"] = typed[row["id"]]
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
    print("Verified both sessions on 196 originals, 3,150 controls, 31 compilation traces and 10 typed reads.")
