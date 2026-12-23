"""Isolate imported global declarations and QName matching in particlesDb006."""
import argparse
from collections import Counter
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-29-review/replay.py"))
read, check, digest, verify, trace = (prior[k] for k in ("read", "check", "digest", "verify", "trace"))
KEY = "MS-Particles2006-07-15/particlesDb006"
ENTRY = "http://xsdtesting"
LIB = "http://importedXSD"


def instances(source):
    yield dict(id="fixture", instance=source["cases"][0]["instance"], expected="probe")
    first, second, foreign = "<x:elem1/>", "<x:elem2/>", "<a:elem1/>"
    for label, children in (
        ("entry", first + second), ("foreign", foreign + second),
        ("alias", "<p:elem1/><p:elem2/>"), ("rebound", f'<x:elem1 xmlns:x="{LIB}"/>' + second),
        ("unqualified", "<elem1/>" + second), ("other", "<b:elem1/>" + second),
        ("foreign-second", first + "<a:elem2/>"), ("reverse", second + first),
        ("missing-first", second), ("missing-second", first), ("foreign-only", foreign),
        ("empty", ""), ("repeat", first + first + second), ("extra", first + second + "<x:foo/>"),
        ("text", "<x:elem1> 007 </x:elem1><x:elem2>two</x:elem2>"),
        ("nested", "<x:elem1><child/></x:elem1>" + second),
        ("two-foreign", foreign * 2), ("case", "<x:Elem1/>" + second), ("both", foreign + first + second),
        ("foreign-text", "<a:elem1> 007 </a:elem1><x:elem2>two</x:elem2>"),
    ):
        xml = f'<x:doc xmlns:x="{ENTRY}" xmlns:p="{ENTRY}" xmlns:a="{LIB}" xmlns:b="urn:other">{children}</x:doc>'
        yield dict(id=label, instance=xml, expected="probe")


    for label, children in (("empty", ""), ("a1", "<x:a1/>"), ("a2", "<x:a2/>"),
                            ("both", "<x:a1/><x:a2/>"), ("twice", "<x:a2/><x:a2/>"),
                            ("foreign", "<a:a1/>")):
        xml = f'<x:foo xmlns:x="{ENTRY}" xmlns:a="{LIB}">{children}</x:foo>'
        yield dict(id="choice-" + label, instance=xml, expected="probe")


def controls(source):
    root = source["rootUri"]
    library, = source["documents"].keys() - {root}
    original = source["documents"][root]
    supplied = source["documents"][library]
    directive = f'<xsd:import namespace="{LIB}" schemaLocation="particlesDb006.imp"/>'
    choice = original[original.index('<xsd:complexType name="A">'):original.index('<xsd:element name="foo"')]
    foo = '<xsd:element name="foo"/>'
    global_one = '<xsd:element name="elem1"/>'
    ref = '<xsd:element ref="x:elem1"/>'
    check(all(original.count(s) == 1 for s in (directive, choice, foo, ref)), "fixture fragments")

    def variant(name, entry, dependency=supplied):
        documents = {root: entry}
        if dependency is not None:
            documents[library] = dependency
        return dict(source, id=name, original=False, documents=documents, cases=list(instances(source)))

    for abstract in ("explicit", "implicit"):
        for unused in ("both", "choice", "foo", "neither"):
            entry = original
            if abstract == "implicit":
                entry = entry.replace(' abstract="false"', "")
            if unused in ("foo", "neither"):
                entry = entry.replace(choice, "")
            if unused in ("choice", "neither"):
                entry = entry.replace(foo, "")
            label = f"{abstract}/{unused}/"
            yield variant(label + "same", entry)
            yield variant(label + "different", entry, supplied.replace('"elem1"', '"other"'))
            yield variant(label + "empty", entry, supplied.replace(global_one, ""))
            yield variant(label + "missing", entry, None)
            yield variant(label + "local", entry.replace(directive, ""), None)

    minimal = original.replace(choice, "").replace(foo, "").replace(' abstract="false"', "")
    local = minimal.replace(directive, "")
    for name, binding in (("alias", ENTRY), ("foreign", LIB), ("wrong", "urn:other"), ("unbound", None)):
        prefix = f' xmlns:q="{binding}"' if binding else ""
        replacement = f'<xsd:element{prefix} ref="q:elem1"/>'
        yield variant("reference/" + name, minimal.replace(ref, replacement))
        yield variant("local/" + name, local.replace(ref, replacement), None)
    yield variant("library/mismatch", minimal, supplied.replace(LIB, "urn:wrong"))
    yield variant("library/duplicate", minimal, supplied.replace(global_one, global_one * 2))
    yield variant("library/additional", minimal, supplied.replace(global_one, global_one + foo))
    yield variant("library/typed", minimal, supplied.replace(global_one, '<xsd:element name="elem1" type="xsd:string"/>'))
    for mode, namespace in (("local", ENTRY), ("imported", LIB)):
        for kind in ("singleton", "pair"):
            second = '<xsd:element ref="x:elem2"/>' if kind == "pair" else ""
            definition = (f'<xsd:complexType name="T"><xsd:sequence><xsd:element xmlns:r="{namespace}" '
                          f'ref="r:elem1"/>{second}</xsd:sequence></xsd:complexType>')
            entry = minimal[:minimal.index('<xsd:element name="doc">')] + definition + '<xsd:element name="doc" type="x:T"/>'
            if mode == "local":
                entry = entry.replace(directive, "") + global_one
            if second:
                entry += '<xsd:element name="elem2"/>'
            yield variant(f"named/{mode}/{kind}", entry + "</xsd:schema>", supplied if mode == "imported" else None)

    for mode, dep in (("same", supplied), ("empty", supplied.replace(global_one, "")), ("local", None)):
        for branch in ("nullable", "required", "optional-group"):
            for owner in ("unused", "exposed"):
                if owner == "unused" and branch == "nullable":
                    continue  # Already covered by explicit/both.
                entry = original if dep is not None else original.replace(directive, "")
                if branch != "nullable":
                    entry = entry.replace('minOccurs="0"', 'minOccurs="1"')
                if branch == "optional-group":
                    entry = entry.replace("<xsd:choice>", '<xsd:choice minOccurs="0">')
                if owner == "exposed":
                    entry = entry.replace(foo, '<xsd:element name="foo" type="x:A"/>')
                yield variant(f"choice/{mode}/{branch}/{owner}", entry, dep)


    for count in (1, 2):
        for other, extra in (("none", ""), ("same", global_one), ("unrelated", foo)):
            if count == 1 and not extra:
                continue  # Already covered by named/imported/singleton.
            reference = f'<xsd:element xmlns:r="{LIB}" ref="r:elem1"/>'
            entry = (minimal[:minimal.index('<xsd:element name="doc">')] +
                     f'<xsd:complexType name="T"><xsd:sequence>{reference * count}</xsd:sequence></xsd:complexType>' +
                     '<xsd:element name="doc" type="x:T"/>' + extra + "</xsd:schema>")
            yield variant(f"named/repeated-{count}/{other}", entry)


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
    receipt = read(HERE.parent / "local-string-unique/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 114, "Invalid": 70, None: 12}, "inventory")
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
    check(len(trials) == 76 and len(results) == 2052, "control inventory")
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
    for group, row in zip(trials, report[1:], strict=True):
        valid = [case for case in group["cases"] if not case["id"].startswith("choice-")
                 and row["assessments"][case["id"]] == "Valid"]
        if valid:
            probes.append(dict(group, cases=valid))
    values = typed_reads(probes, work)
    for row in report[1:]:
        if row["outcome"] == "Valid":
            row["values"] = {key: values.pop(row["id"] + "/" + key)
                             for key, result in row["assessments"].items()
                             if result == "Valid" and not key.startswith("choice-")}
    check(not values, "extra typed values")
    validate(report)
    return report


def validate(report):
    fixture, *trials = report
    rows = {r["id"]: r for r in trials}
    check(len(rows) == len(trials) == 76, "control inventory")
    foreign = "Foreign component is outside the closed import profile."
    nullable = "Nullable alternatives are outside the first phase."
    check(fixture["id"] == KEY and fixture["expected"] == "invalid" and
          fixture["outcome"] == "Unsupported" and fixture["phase"] == "assembly" and
          fixture["reason"] == foreign, "original refusal")
    check(Counter((r["phase"], r["outcome"]) for r in trials) == {
        ("assembly", "Unsupported"): 42, ("assembly", "Invalid"): 1,
        ("compilation", "Unsupported"): 12, ("compilation", "Invalid"): 1, (None, "Valid"): 20
    }, "schema outcomes")
    check(Counter(v for r in trials for v in r["assessments"].values()) ==
          {None: 1512, "Valid": 114, "Invalid": 407, "Unsupported": 19}, "assessment inventory")
    values = [items for r in trials for items in r.get("values", {}).values()]
    check(len(values) == 56 and sum(map(len, values)) == 110, "typed reads")
    pair = rows["implicit/neither/local"]
    check(pair["values"] == {"entry": ["String/", "String/"], "alias": ["String/", "String/"],
                             "text": ["String/ 007 ", "String/two"]}, "ordered pair")
    check(all(pair["assessments"][case] == "Invalid" for case in
              ("fixture", "foreign", "rebound", "other", "unqualified", "reverse", "missing-first",
               "missing-second", "repeat", "extra", "case")), "QName or order drift")
    for abstract in ("explicit", "implicit"):
        for unused in ("both", "choice", "foo", "neither"):
            prefix = f"{abstract}/{unused}/"
            for name in ("same", "different"):
                check(rows[prefix + name]["reason"] == foreign, prefix + name)
            check(rows[prefix + "missing"]["reason"] == "Schema document is absent from the closed catalog.", prefix)
            for name in ("empty", "local"):
                row = rows[prefix + name]
                if unused in ("both", "choice"):
                    check(row["reason"] == nullable, row["id"])
                else:
                    check(row["values"] == pair["values"] and row["assessments"]["fixture"] == "Invalid", row["id"])
    for mode in ("empty", "local"):
        for branch in ("required", "optional-group"):
            row = rows[f"choice/{mode}/{branch}/exposed"]
            valid = {k for k, v in row["assessments"].items() if k.startswith("choice-") and v == "Valid"}
            check(valid == ({"choice-a1", "choice-a2"} |
                            ({"choice-empty"} if branch == "optional-group" else set())), row["id"])
    check(rows["named/imported/singleton"]["values"] == {"foreign-only": ["String/"]}, "import singleton")
    check(rows["named/local/singleton"]["values"] == {"missing-second": ["String/"]}, "local singleton")
    check(all(r["reason"] == foreign for r in trials if r["id"].startswith("named/repeated-")), "import bounds")
    check(rows["local/alias"]["values"] == pair["values"], "reference alias")
    check(rows["local/unbound"]["outcome"] == rows["library/mismatch"]["outcome"] == "Invalid", "invalid catalogs")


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
    print("Verified 196 original cases and 2,052 diagnostic observations.")
