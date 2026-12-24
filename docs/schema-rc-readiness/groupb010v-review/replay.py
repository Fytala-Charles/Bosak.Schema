"""Isolate included groups, extension and wrapper handling in groupB010v."""
import argparse
from collections import Counter
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "particlesdb006-review/replay.py"))
read, check, digest, verify, trace, compare = (
    prior[k] for k in ("read", "check", "digest", "verify", "trace", "compare"))
KEY = "MS-Group2006-07-15/groupB010v"


def instances(source):
    yield dict(id="fixture", instance=source["cases"][0]["instance"], expected="probe")
    for label, children in (
        ("pair", "<r1/><a/>"), ("text", "<r1> 007 </r1><a>two</a>"),
        ("reverse", "<a/><r1/>"), ("base", "<r1/>"), ("group", "<a/>"),
        ("empty", ""), ("repeat", "<r1/><a/><a/>"), ("other", "<r1/><foo/>"),
        ("foreign", '<r1/><a xmlns="urn:other"/>'), ("nested", "<r1/><a><x/></a>"),
    ):
        elem = "<elem>" + children + "</elem>"
        yield dict(id="direct-" + label, instance=elem, expected="probe")
        yield dict(id="wrapped-" + label, instance="<doc>" + elem + "</doc>", expected="probe")
    for label, xml in (("empty-doc", "<doc/>"), ("flat-doc", "<doc><r1/><a/></doc>"),
                       ("twice", "<doc><elem><r1/><a/></elem><elem><r1/><a/></elem></doc>")):
        yield dict(id=label, instance=xml, expected="probe")


def controls(source):
    root = source["rootUri"]
    library, = source["documents"].keys() - {root}
    original = source["documents"][root]
    supplied = source["documents"][library]

    def fragment(xml, start, end):
        first = xml.index(start)
        return xml[first:xml.index(end, first) + len(end)]

    directive = '<xsd:include schemaLocation="groupB010.imp"/>'
    base = fragment(original, '<xsd:complexType name="complexType">', '</xsd:complexType>')
    wrapper = fragment(original, '<xsd:element name="doc">', '</xsd:element>')
    attributes = fragment(original, '<xsd:attributeGroup name="attG">', '</xsd:attributeGroup>')
    unused = fragment(original, '<xsd:group name="foo">', '</xsd:group>')
    content = fragment(original, '<xsd:complexContent>', '</xsd:complexContent>')
    group = fragment(supplied, '<xsd:group name="a">', '</xsd:group>')
    ref = '<xsd:group ref="a"/>'
    first = '<xsd:element name="r1"/>'
    last = '<xsd:element name="a"/>'
    cases = list(instances(source))

    def variant(key, xml, dep=None):
        documents = {root: xml}
        if dep is not None:
            documents[library] = dep
        return dict(source, id=key, original=False, documents=documents, cases=cases)

    def typed(xml):
        for leaf in (first, last):
            xml = xml.replace(leaf, leaf[:-2] + ' type="xsd:string"/>')
        return xml

    for mode in ("included", "local", "extension", "flat-included", "flat-local",
                  "flat", "flat-unused-base", "base-only", "named-included", "named-local", "named-extension"):
        shape = mode.removeprefix("named-")
        entry = original
        dep = supplied if shape in ("included", "flat-included") else None
        if dep is None:
            entry = entry.replace(directive, group if shape in ("local", "flat-local") else "")
        if shape == "extension":
            entry = entry.replace(ref, "<xsd:sequence>" + last + "</xsd:sequence>")
        if shape.startswith("flat"):
            tail = ref if shape in ("flat-included", "flat-local") else last
            entry = entry.replace(content, "<xsd:sequence>" + first + tail + "</xsd:sequence>")
            if shape != "flat-unused-base":
                entry = entry.replace(base, "")
        if shape == "base-only":
            elem = fragment(entry, '<xsd:element name="elem">', '</xsd:element>')
            entry = entry.replace(elem, '<xsd:element name="elem" type="complexType"/>')
        if mode.startswith("named-"):
            elem = fragment(entry, '<xsd:element name="elem">', '</xsd:element>')
            body = fragment(elem, '<xsd:complexType>', '</xsd:complexType>')
            named = body.replace('<xsd:complexType>', '<xsd:complexType name="Derived">')
            entry = entry.replace(elem, named + '<xsd:element name="elem" type="Derived"/>')
        if shape == "flat-included":
            flat = entry
        for extras in ("both", "attributes", "group", "neither"):
            xml = entry
            if extras in ("group", "neither"):
                xml = xml.replace(attributes, "")
            if extras in ("attributes", "neither"):
                xml = xml.replace(unused, "")
            for owner in ("doc", "direct"):
                schema = xml if owner == "doc" else xml.replace(wrapper, "")
                key = f"{mode}/{extras}/{owner}/"
                yield variant(key + "implicit", schema, dep)
                yield variant(key + "string", typed(schema), typed(dep) if dep else None)
                if mode == "named-extension":
                    for label, leaf in (("base-string", first), ("tail-string", last)):
                        yield variant(key + label, schema.replace(leaf, typed(leaf)))
    for key, entry in (("library", original), ("flat-library", flat)):
        yield variant(key + "/missing", entry)
        yield variant(key + "/renamed", entry, supplied.replace('group name="a"', 'group name="other"'))
        yield variant(key + "/duplicate", entry, supplied.replace(group, group * 2))
        yield variant(key + "/foreign", entry, supplied.replace('<xsd:schema ', '<xsd:schema targetNamespace="urn:other" '))


def typed_reads(trials, work):
    folder = work / "typed"
    folder.mkdir()
    shutil.copyfile(work / "Trace.csproj", folder / "Reads.csproj")
    shutil.copyfile(HERE / "Reads.cs", folder / "Reads.cs")
    for binary in work.glob("Bosak.*.dll"):
        shutil.copyfile(binary, folder / binary.name)
    subprocess.run(["dotnet", "build", "Reads.csproj", "-c", "Release", "--verbosity", "quiet"],
                   cwd=folder, check=True, timeout=300)
    host = folder / "bin/Release/net10.0"
    for binary in work.glob("Bosak.*.dll"):
        check(digest(binary) == digest(host / binary.name), "typed assembly mismatch")
    (folder / "input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", str(host / "Reads.dll"), "input.json", "values.json"],
                   cwd=folder, check=True, timeout=300)
    return read(folder / "values.json")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "named-sequence-wildcard/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 115, "Invalid": 71, None: 10}, "inventory")
    return observe(groups, rows, work)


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
    check(len(trials) == 200 and len(results) == 4800, "control inventory")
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
    for trial, row in zip(trials, report[1:], strict=True):
        cases = [case for case in trial["cases"] if row["assessments"][case["id"]] == "Valid"]
        if cases:
            probes.append(dict(trial, cases=cases))
    values = typed_reads(probes, work)
    for row in report[1:]:
        if row["outcome"] == "Valid":
            row["values"] = {case: values.pop(row["id"] + "/" + case)
                             for case, verdict in row["assessments"].items() if verdict == "Valid"}
    check(not values, "extra values")
    validate(report)
    return report


def validate(report):
    fixture, *trials = report
    sequence = "Expected an element-only sequence and root attributes."
    check(fixture["id"] == KEY and fixture["expected"] == "valid" and
          fixture["outcome"] == "Unsupported" and fixture["phase"] == "compilation" and
          fixture["reason"] == sequence, "original refusal")
    check(Counter(r["outcome"] for r in trials) == {"Valid": 88, "Unsupported": 108, "Invalid": 4},
          "schema inventory")
    for row in trials:
        key = row["id"]
        parts = key.split("/")
        phase, outcome, reason = "compilation", "Unsupported", sequence
        if len(parts) == 2:
            shape, fault = parts
            if fault == "foreign":
                phase, outcome = "assembly", "Invalid"
                reason = "Catalog source targetNamespace differs from its reference."
            elif fault == "duplicate":
                outcome, reason = "Invalid", "Duplicate model group definition."
            elif shape == "flat-library":
                reason = "Unresolved closed model group."
        else:
            shape, extras, owner, leaves = parts
            if shape.startswith("flat") or shape == "base-only" or (
                    shape == "named-extension" and leaves == "string"):
                outcome, phase, reason = "Valid", None, None
            elif shape == "named-extension":
                reason = "Product extension requires an abstract product base declaration."
            elif shape == "extension" and extras in ("attributes", "neither") and (
                    owner == "direct" and leaves == "string"):
                reason = "Expected sequence, admitted attributes then zero to eight assertions."
        check((row["phase"], row["outcome"], row["reason"]) == (phase, outcome, reason), key)
        results = row["assessments"]
        check(len(results) == 24, key)
        if outcome != "Valid":
            check(all(v is None for v in results.values()) and "values" not in row, key)
            continue
        expected = dict.fromkeys(results, "Invalid")
        values = {}
        for prefix in (("direct-", "wrapped-") if owner == "doc" else ("direct-",)):
            if shape == "base-only":
                values[prefix + "base"] = ["String/"]
            else:
                values[prefix + "pair"] = ["String/", "String/"]
                values[prefix + "text"] = ["String/ 007 ", "String/two"]
                if leaves == "implicit":
                    expected[prefix + "nested"] = "Unsupported"
                if owner == "doc":
                    values["fixture"] = ["String/", "String/"]
        expected.update(dict.fromkeys(values, "Valid"))
        check(results == expected and row["values"] == values, key)
    check(sum(len(r.get("values", {})) for r in trials) == 276 and
          sum(len(v) for r in trials for v in r.get("values", {}).values()) == 528, "typed reads")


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
    print("Verified 196 original cases and 4,800 diagnostic observations.")
