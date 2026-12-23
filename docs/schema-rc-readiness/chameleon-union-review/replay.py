"""Isolate chameleon unions in stZ071 and stZ074."""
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
KEYS = {f"MS-SimpleType2006-07-15/stZ{n}" for n in ("071", "074")}


def controls(source):
    name = source["id"].split("/")[-1]
    root = source["rootUri"]
    library, = source["documents"].keys() - {root}
    entry = source["documents"][root]
    original = source["documents"][library]
    union = "tLNClassEnum" if name == "stZ071" else "UnionOfList"
    variants = [("original", union, original)]

    def simple(label, body):
        return f'<xs:simpleType name="{label}">{body}</xs:simpleType>'

    def restriction(base, facets=""):
        return simple("Item", f'<xs:restriction base="xs:{base}">{facets}</xs:restriction>')

    def variant(label, typename, types):
        variants.append((label, typename, '<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">' +
                         types + '</xs:schema>'))

    text = restriction("string")
    token = restriction("Name")
    for base, types in (("string", text), ("name", token)):
        variant(base, "Item", types)
    variant("builtin-union", "Choice", simple("Choice", '<xs:union memberTypes="xs:int xs:string"/>'))
    if name == "stZ071":
        start = original.index('<xs:simpleType name="unionT">')
        end = original.index('<xs:simpleType name="tExtensionLNClassEnum">')
        reachable = original[:start] + original[end:]
        variants.extend([("reachable", union, reachable),
                         ("reachable-string", union, reachable.replace("xs:Name", "xs:string")),
                         ("unused-inline", "unionT", original)])
        for label, facets in (("length", '<xs:minLength value="1"/>'),
                              ("pattern", r'<xs:pattern value="\p{Lu}+"/>'),
                              ("enum", '<xs:enumeration value="LLNO"/>')):
            for base in ("Name", "string"):
                variant(label + "-" + base, "Item", restriction(base, facets))
        for order, members in (("forward", "Item xs:int"), ("reverse", "xs:int Item")):
            variant(order, "Choice", simple("Choice", f'<xs:union memberTypes="{members}"/>') + text)
    else:
        variants.append(("original-string", union, original.replace("xs:Name", "xs:string")))
        sequence = simple("Seq", '<xs:list itemType="Item"/>')
        subset = simple("Subset", '<xs:restriction base="Seq"><xs:enumeration value="abc"/></xs:restriction>')
        variant("builtin-list", "Seq", simple("Seq", '<xs:list itemType="xs:string"/>'))
        for base in ("Name", "string"):
            items = restriction(base, '<xs:maxLength value="4"/>')
            variant("length-" + base, "Item", items)
            variant("list-" + base, "Seq", sequence + items)
            variant("subset-" + base, "Subset", sequence + items + subset)
            for order, members in (("forward", "Seq Subset"), ("reverse", "Subset Seq")):
                choice = simple("Choice", f'<xs:union memberTypes="{members}"/>')
                variant(order + "-" + base, "Choice", choice + sequence + items + subset)

    for label, typename, template in variants:
        for mode in ("include", "explicit", "aligned"):
            schema = template
            group = deepcopy(source)
            group.update(id=f"{name}/{label}/{mode}", original=False)
            group["documents"][root] = entry.replace(f'type="{union}"', f'type="{typename}"')
            if mode == "aligned":
                schema = schema.replace("<xs:schema ", '<xs:schema elementFormDefault="qualified" ', 1)
            if mode != "include":
                schema = schema.replace("<xs:schema ", '<xs:schema targetNamespace="a" xmlns="a" ', 1)
            group["documents"][library] = schema
            cases = [("fixture", source["cases"][0]["instance"]), ("wrong-ns", "<root>abc</root>")]
            for key, value in (("empty", ""), ("upper", "ABCD"), ("lower", "abcd"), ("long", "ABCDE"),
                               ("mixed", "aBc"), ("digit", "123"), ("list", "abc def"),
                               ("bad-list", "abc 123"), ("space", "  abc  "), ("unicode", "\u00c9")):
                cases.append((key, f'<root xmlns="a">{value}</root>'))
            group["cases"] = [dict(id=k, instance=v, expected="probe") for k, v in cases]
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
    receipt = read(HERE.parent / "chained-complex-imports/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 110, "Invalid": 69, None: 17}, "inventory")
    selected = [g for g in groups if g["id"] in KEYS]
    check(len(selected) == 2 and all(len(g["cases"]) == 1 for g in selected), "fixture inventory")
    trials = []
    for source in selected:
        variants = list(controls(source))
        check(variants[0]["documents"] == source["documents"], "original reconstruction")
        check(variants[0]["cases"][0]["instance"] == source["cases"][0]["instance"], "original instance")
        check(len({tuple(g["documents"].values()) for g in variants}) == len(variants), "distinct schemas")
        trials.extend(variants)
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 93 and len(results) == 1116, "control inventory")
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
    for row in report:
        if row["outcome"] == "Valid":
            row["values"] = {key: values.pop(row["id"] + "/" + key)
                             for key, result in row["assessments"].items() if result == "Valid"}
    check(not values, "extra typed values")
    validate(report)
    return report


def validate(report):
    rows = {r["id"]: r for r in report}
    check(len(rows) == len(report) == 95, "trace inventory")
    for key in KEYS:
        check(rows[key]["phase"] == "assembly" and rows[key]["expected"] == "valid", key)
        check(rows[key]["reason"] == "Chameleon types require a named scalar restriction base.", key)
    for mode, valid in (("aligned", 31), ("explicit", 0), ("include", 6)):
        group = [r for r in report if r["id"].endswith("/" + mode)]
        check(len(group) == 31 and sum(r["outcome"] == "Valid" for r in group) == valid, mode)
        for row in group:
            if mode == "explicit":
                check(row["reason"] == "Per-source form/assertion contexts differ.", row["id"])
            if row["outcome"] == "Valid":
                check(row["assessments"]["wrong-ns"] == "Invalid", row["id"])
    check(Counter(v for r in report for v in r.get("assessments", {}).values()) ==
          {"Valid": 268, "Invalid": 176, None: 672}, "control totals")
    check(sum(len(r.get("values", {})) for r in report) == 268, "typed reads")
    scalar = rows["stZ071/original/aligned"]["values"]
    check(scalar["fixture"] == ["String/LLNO"] and scalar["unicode"] == ["String/\u00c9"], "name")
    check(rows["stZ071/forward/aligned"]["values"]["digit"] == ["String/123"], "string first")
    check(rows["stZ071/reverse/aligned"]["values"]["digit"] == ["Integer/123"], "integer first")
    items = rows["stZ074/original/aligned"]["values"]
    check(items["fixture"] == items["space"] == ["String/abc"] and items["empty"] == [], "list")
    check(items["list"] == ["String/abc", "String/def"] and "bad-list" not in items, "list items")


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
    print("Verified both sessions on 196 originals, 1,116 controls, 268 typed reads and 95 compilation traces.")
