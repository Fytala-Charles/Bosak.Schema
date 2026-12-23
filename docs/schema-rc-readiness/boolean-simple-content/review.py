"""Isolate Boolean simple content and fixed values in valueconstraint00402m5."""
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
KEY = "ElemDecl/valueconstraint00402m5"


def controls(source):
    entry = source["rootUri"]
    original = source["documents"][entry]
    fixture = source["cases"][0]["instance"]
    for base in ("boolean", "string"):
        for attribute in ("implicit", "string", "absent"):
            for name, constraint in (("true", 'fixed="true"'), ("zero", 'fixed="0"'), ("free", ""),
                                     ("invalid", 'fixed="yes"'), ("default", 'default="true"')):
                schema = original.replace('base="xsd:boolean"', f'base="xsd:{base}"')
                tag = '<xsd:attribute name="certainty"/>'
                if attribute == "string":
                    schema = schema.replace(tag, '<xsd:attribute name="certainty" type="xsd:string"/>')
                elif attribute == "absent":
                    schema = schema.replace(tag, "")
                schema = schema.replace('fixed="true"', constraint)
                group = deepcopy(source)
                group.update(id=f"{base}/{attribute}/{name}", original=False)
                group["documents"][entry] = schema
                cases = {"fixture": fixture}
                for key, text in (("true", "true"), ("one", "1"), ("false", "false"), ("zero", "0"),
                                  ("bad", "yes"), ("empty", ""), ("space", "  "), ("padded", "  true "),
                                  ("child", "<child/>"), ("attributed", "1"), ("wrong", "true")):
                    attr = {"attributed": ' certainty="high"', "wrong": ' other="high"'}.get(key, "")
                    cases[key] = f'<E xmlns="ElemDecl/valueConstraint"{attr}>{text}</E>'
                group["cases"] = [dict(id=k, instance=v, expected="probe") for k, v in cases.items()]
                yield group


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "addb148/package-replay.json")
    request = work / "audit196.input.json"
    shutil.copyfile(payload / request.name, request)
    check(digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, receipt["dllSha256"]
        shutil.copyfile(source, work / name)
        check(digest(work / name) == expected, name)

    rows = compare(work, request.name, "audit.json")
    check(digest(work / "audit.json") == receipt["outputs"]["audit196"], "audit output")
    groups = read(request)
    verify(groups, rows)
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 113, "Invalid": 69, None: 14}, "inventory")
    return observe(groups, rows, work)


def compare(work, source, output):
    subprocess.run(["dotnet", "Compare.dll", source, output, "2026"], cwd=work, check=True, timeout=180)
    return read(work / output)


def observe(groups, rows, work):
    selected = [g for g in groups if g["id"] == KEY]
    check(len(selected) == 1 and all(len(g["cases"]) == 1 for g in selected), "fixture inventory")
    trials = []
    for source in selected:
        variants = list(controls(source))
        check(variants[0]["documents"] == source["documents"], "original reconstruction")
        check(variants[0]["cases"][0]["instance"] == source["cases"][0]["instance"], "original instance")
        check(len({tuple(g["documents"].values()) for g in variants}) == len(variants), "distinct schemas")
        trials.extend(variants)
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare(work, "controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 30 and len(results) == 360, "control inventory")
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
    print("Verified 196 original cases and 360 diagnostic observations.")
