"""Isolate repeated local self-field uniqueness in fields00203m5."""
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
KEY = "IdConstrDefs/fields00203m5"
NS = "IdConstrDefs/fields"
XS = "http://www.w3.org/2001/XMLSchema"


def instances(source, mode):
    yield dict(id="fixture", instance=source["cases"][0]["instance"], expected="probe")
    root = "root" if mode == "local" else "test:root"
    tag = "test:number" if mode == "qualified" else "number"

    def child(value, kind="string", name=tag):
        attr = f' xsi:type="xsd:{kind}"' if kind else ""
        return f'<{name}{attr}>{value}</{name}>'

    one = child("3.0")
    plain = child("3.0", None)
    for name, body in (
        ("empty", ""), ("one", one), ("duplicate", one * 2), ("distinct", one + child("4.0")),
        ("lexical", one + child("3.00")), ("space", one + child(" 3.0 ")),
        ("case", child("A") + child("a")), ("empty-pair", child("") * 2),
        ("nonadjacent", one + child("4.0") + one), ("plain", plain),
        ("plain-pair", plain * 2), ("plain-distinct", plain + child("4.0", None)),
        ("mixed", plain + one), ("decimals", child("3.0", "decimal") + child("3.00", "decimal")),
        ("mixed-types", one + child("3.0", "decimal")), ("nested", child("<inner/>")),
        ("wrong-namespace", child("3.0", name="number" if mode == "qualified" else "test:number")),
        ("integer", child("3", None)), ("equal-integers", child("3", None) + child("+03", None)),
        ("distinct-integers", child("3", None) + child("4", None)),
        ("typed-integers", child("3", "integer") + child("+03", "integer")),
        ("wrong-name", child("3.0", name="other")), ("many", "".join(child(str(i)) for i in range(10))),
    ):
        xml = (f'<{root} xmlns:test="{NS}" xmlns:xsd="{XS}" '
               f'xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">{body}</{root}>')
        yield dict(id=name, instance=xml, expected="probe")


def controls(source):
    entry = source["rootUri"]
    original = source["documents"][entry]
    for mode in ("original", "local", "qualified"):
        for occurs in ("sequence", "child", "single"):
            for kind in ("anySimpleType", "string", "integer"):
                for selector in ("step", "bare", "none"):
                    schema = original.replace("xsd:anySimpleType", "xsd:" + kind)
                    if mode == "local":
                        schema = schema.replace(f'xmlns="{NS}"', "").replace(f'targetNamespace="{NS}"', "")
                    if mode == "qualified":
                        schema = schema.replace("<xsd:schema", f'<xsd:schema xmlns:t="{NS}" elementFormDefault="qualified"')
                    if occurs != "sequence":
                        schema = schema.replace('sequence maxOccurs="unbounded"', 'sequence')
                    if occurs == "child":
                        schema = schema.replace('name="number"', 'name="number" maxOccurs="unbounded"')
                    if selector == "none":
                        schema = schema[:schema.index("<xsd:unique")] + schema[schema.index("</xsd:unique>") + len("</xsd:unique>"):]
                    else:
                        path = ("./" if selector == "step" else "") + ("t:" if mode == "qualified" else "") + "number"
                        schema = schema.replace('xpath="./number"', f'xpath="{path}"')
                    group = deepcopy(source)
                    group.update(id=f"{mode}/{occurs}/{kind}/{selector}", original=False,
                                 cases=list(instances(source, mode)))
                    group["documents"][entry] = schema
                    yield group


def root_controls(source):
    for kind in ("anySimpleType", "string"):
        entry = source["rootUri"]
        schema = (f'<xsd:schema xmlns:xsd="{XS}" targetNamespace="{NS}">'
                  f'<xsd:element name="number" type="xsd:{kind}"/></xsd:schema>')
        cases = []
        for label in ("plain", "string", "decimal", "unknown"):
            attr = "" if label == "plain" else f' xsi:type="xsd:{label}"'
            xml = (f'<number xmlns="{NS}" xmlns:xsd="{XS}" '
                   f'xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance"{attr}>3.0</number>')
            cases.append(dict(id=label, instance=xml, expected="probe"))
        yield dict(source, id=f"root/{kind}", original=False, documents={entry: schema}, cases=cases)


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
    receipt = read(HERE.parent / "boolean-simple-content/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 114, "Invalid": 69, None: 13}, "inventory")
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
    trials.extend(root_controls(selected[0]))
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare(work, "controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 83 and len(results) == 1952, "control inventory")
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
        if valid and not group["id"].startswith("root/"):
            probes.append(dict(group, cases=valid))
    values = typed_reads(probes, work)
    for row in report[len(selected):]:
        if row["outcome"] == "Valid" and not row["id"].startswith("root/"):
            row["values"] = {key: values.pop(row["id"] + "/" + key)
                             for key, result in row["assessments"].items() if result == "Valid"}
    check(not values, "extra typed values")
    validate(report)
    return report


def validate(report):
    original, *matrix, any_simple, string = report
    check(original["id"] == KEY and original["expected"] == "invalid" and
          original["outcome"] == "Unsupported" and original["phase"] == "assembly" and
          original["reason"] == "Identity constraint path must name a prefixed child.", "fixture")
    rows = {r["id"]: r for r in matrix}
    check(len(matrix) == len(rows) == 81, "matrix")
    check(Counter(r["phase"] for r in matrix) == {"assembly": 45, "compilation": 22, None: 14}, "phases")
    check(Counter(v for r in matrix for v in r["assessments"].values()) ==
          {None: 1608, "Invalid": 260, "Valid": 76}, "child assessments")
    check(sum(len(items) for r in matrix for items in r.get("values", {}).values()) == 153, "item inventory")
    for kind in ("anySimpleType", "string", "integer"):
        for selector in ("step", "bare"):
            check(rows[f"original/sequence/{kind}/{selector}"]["reason"] == original["reason"], "selector")
    check(rows["original/sequence/string/none"]["reason"] == "Unsupported schema attribute.", "sequence")
    check(rows["original/child/anySimpleType/none"]["reason"] ==
          "The local type must resolve to an admitted scalar type.", "local type")
    strings = rows["original/child/string/none"]["values"]
    check(strings["fixture"] == strings["duplicate"] == ["String/3.0", "String/3.0"], "unconstrained duplicate")
    check(strings["space"] == ["String/3.0", "String/ 3.0 "] and
          strings["lexical"] == ["String/3.0", "String/3.00"], "string preservation")
    unique = rows["qualified/child/integer/bare"]
    free = rows["qualified/child/integer/none"]
    check(unique["assessments"]["equal-integers"] == "Invalid" and
          free["values"]["equal-integers"] == ["Integer/3", "Integer/3"] and
          unique["values"]["distinct-integers"] == ["Integer/3", "Integer/4"], "integer uniqueness")
    check(any_simple["id"] == "root/anySimpleType" and any_simple["assessments"] ==
          dict(plain="Valid", string="Unsupported", decimal="Unsupported", unknown="Unsupported"), "anySimpleType")
    check(string["id"] == "root/string" and string["assessments"] ==
          dict(plain="Valid", string="Valid", decimal="Invalid", unknown="Invalid"), "string type")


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
    print("Verified 196 original cases and 1,952 diagnostic observations.")
