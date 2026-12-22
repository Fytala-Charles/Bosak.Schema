"""Isolate namespace, occurrence and derivation checks for particlesIc006."""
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
KEY = "MS-Particles2006-07-15/particlesIc006"


def controls(source):
    for scope in ("plain", "qualified"):
        ns = ' xmlns="urn:review"' if scope == "qualified" else ""
        cases = []
        for a in range(7):
            for b in range(7):
                content = "<e1/>" * a + "<e2/>" * b
                cases.append(dict(id=f"{a}-{b}", instance=f"<doc{ns}>{content}</doc>", expected="probe"))
        for label, content in (
            ("reverse", "<e2/><e1/>"), ("interleaved", "<e1/><e2/><e1/>"),
            ("unknown", "<e1/><other/>"), ("foreign", '<e1 xmlns="urn:other"/><e2/>'),
            ("text", "<e1>x</e1><e2>y</e2>"),
        ):
            cases.append(dict(id=label, instance=f"<doc{ns}>{content}</doc>", expected="probe"))

        for first, second in ((1, 1), (2, 1), (1, 2), (2, 2), (5, 5), (2, 3), (3, 2)):
            for mode in ("restriction", "direct", "narrow-base", "second-only"):
                trial = deepcopy(source)
                trial.update(id=f"{scope}/{mode}/{first}-{second}", original=False, cases=cases)
                uri = trial["rootUri"]
                docs = trial["documents"]
                library, = [u for u in docs if u != uri]
                schema = docs[uri]
                if ns:
                    schema = schema.replace("<xsd:schema ", '<xsd:schema targetNamespace="urn:review"'
                                            ' elementFormDefault="qualified"' + ns + " ")
                    docs[library] = docs[library].replace("<xsd:schema ", '<xsd:schema elementFormDefault="qualified" ')
                for i, maximum in enumerate((first, second), 1):
                    old = f'name="e{i}" maxOccurs="2"'
                    check(schema.count(old) == 1, old)
                    schema = schema.replace(old, f'name="e{i}" maxOccurs="{maximum}"')
                if mode == "direct":
                    del docs[library]
                    for tag in ('<xsd:include schemaLocation="particlesIc006.imp"/>', '<xsd:complexContent>',
                                '</xsd:complexContent>', '<xsd:restriction base="base">', '</xsd:restriction>'):
                        check(schema.count(tag) == 1, tag)
                        schema = schema.replace(tag, "")
                if mode == "narrow-base":
                    docs[library] = docs[library].replace('maxOccurs="5"', 'maxOccurs="1"')
                    check(docs[library].count('maxOccurs="1"') == 2, library)
                if mode == "second-only":
                    old = 'name="e2" maxOccurs="5"'
                    check(docs[library].count(old) == 1, library)
                    docs[library] = docs[library].replace(old, 'name="e2" maxOccurs="1"')
                docs[uri] = schema
                yield trial


def validate(report):
    check(len(report) == 57 and report[0]["id"] == KEY and report[0]["outcome"] == "Unsupported",
          "original refusal")
    for row in report[1:]:
        scope, mode, bounds = row["id"].split("/")
        first, second = map(int, bounds.split("-"))
        if mode == "direct":
            expected = "Valid"
        elif scope == "plain":
            expected = "Unsupported"
        elif mode == "narrow-base" and max(first, second) > 1:
            expected = "Invalid"
        elif mode == "second-only" and first == 1 and second > 1:
            expected = "Invalid"
        else:
            expected = "Valid" if bounds == "1-1" else "Unsupported"
        check(row["outcome"] == expected, row["id"])
        valid = {f"{a}-{b}" for a in range(1, first + 1) for b in range(1, second + 1)} | {"text"}
        for label, outcome in row["assessments"].items():
            verdict = ("Valid" if label in valid else "Invalid") if expected == "Valid" else None
            check(outcome == verdict, (row["id"], label, outcome))
        row["counts"] = dict(Counter(v or "notAssessed" for v in row.pop("assessments").values()))


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "mixed-singleton-sequence/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 103, "Invalid": 65, None: 28}, "inventory")
    selected = [g for g in groups if g["id"] == KEY]
    source, = selected
    trials = list(controls(source))
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 56 and len(results) == 3024, "control inventory")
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
    print("Verified both sessions on 196 originals and 3,024 controls, plus 57 compilation traces.")
