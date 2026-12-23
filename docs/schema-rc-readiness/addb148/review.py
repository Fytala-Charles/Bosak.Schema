"""Isolate library metadata and numeric restrictions in addB148."""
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
KEY = "MS-Additional2006-07-15/addB148"


def controls(source):
    entry = source["rootUri"]
    library, = source["documents"].keys() - {entry}
    original = source["documents"][library]
    fixture = source["cases"][0]["instance"]
    types = {"address": "globalAddressTypeValues", "eight": "globalDate8Type",
             "twelve": "globalDateTime12Type", "six": "globalNumber6Type"}
    for mode in ("projected", "explicit"):
        for metadata in ("both", "language", "version", "none"):
            for base in ("positive", "integer"):
                schema = original
                if metadata in ("language", "none"):
                    schema = schema.replace(' version="1.0" element', ' element')
                if metadata in ("version", "none"):
                    schema = schema.replace(' xml:lang="EN"', '')
                if mode == "explicit":
                    schema = schema.replace("<schema ", '<schema targetNamespace="foo" ', 1)
                if base == "integer":
                    schema = schema.replace('base="positiveInteger"', 'base="integer"')
                for label, typename in types.items():
                    group = deepcopy(source)
                    group.update(id=f"{mode}/{metadata}/{base}/{label}", original=False)
                    group["documents"][library] = schema
                    group["documents"][entry] = group["documents"][entry].replace(types["address"], typename)
                    cases = {"fixture": fixture, "missing": '<root xmlns="foo"/>',
                             "unqualified": '<root xmlns="foo"><e xmlns="">MA</e></root>'}
                    for key, value in (("plain", "MA"), ("other", "PH"), ("bad", "XX"), ("case", "ma"),
                                       ("empty", ""), ("zero", "0"), ("negative", "-1"), ("one", "+001"),
                                       ("six", "123456"), ("seven", "1234567"), ("eight", "12345678"),
                                       ("nine", "123456789"), ("twelve", "123456789012"),
                                       ("thirteen", "1234567890123")):
                        cases[key] = f'<root xmlns="foo"><e>{value}</e></root>'
                    group["cases"] = [dict(id=k, instance=v, expected="probe") for k, v in cases.items()]
                    yield group


def typed_reads(trials, work):
    folder = work / "typed"
    folder.mkdir()
    shutil.copyfile(work / "Trace.csproj", folder / "Reads.csproj")
    shutil.copyfile(HERE / "Reads.cs", folder / "Reads.cs")
    for binary in work.glob("Bosak.*.dll"):
        shutil.copyfile(binary, folder / binary.name)
    subprocess.run(["dotnet", "build", "Reads.csproj", "-c", "Release", "--verbosity", "quiet"],
                   cwd=folder, check=True, timeout=120)
    host = folder / "bin/Release/net10.0"
    for binary in work.glob("Bosak.*.dll"):
        check(digest(binary) == digest(host / binary.name), "typed assembly mismatch")
    (folder / "input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", str(host / "Reads.dll"), "input.json", "values.json"],
                   cwd=folder, check=True, timeout=120)
    return read(folder / "values.json")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "chameleon-unions/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 112, "Invalid": 69, None: 15}, "inventory")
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
    check(len(trials) == 64 and len(results) == 1088, "control inventory")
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
    probes = []
    for group, row in zip(trials, report[len(selected):], strict=True):
        valid = [case for case in group["cases"] if row["assessments"][case["id"]] == "Valid"]
        if valid:
            probes.append(dict(group, cases=valid))
    values = typed_reads(probes, work)
    for row in report[len(selected):]:
        if row["outcome"] == "Valid":
            row["values"] = {key: values.pop(row["id"] + "/" + key)
                             for key, result in row["assessments"].items() if result == "Valid"}
    check(not values, "extra typed values")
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
    print("Verified 196 original cases and 1,088 diagnostic observations.")
