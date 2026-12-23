"""Isolate imported notation declarations and enumeration binding in Notation/targetns00101m2."""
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
KEY = "Notation/targetns00101m2"
rename = runpy.run_path(str(HERE.parent / "relative-namespace-review/replay.py"))["rename"]
NOTATION = '<xsd:notation name="png" public="image/png"/>'
ELEMENT = '<xsd:element name="a" type="xsd:string" />'


def instances(source, mapping):
    yield dict(id="fixture", instance=rename(source["cases"][0]["instance"], mapping), expected="probe")
    for case, content in (
        ("empty", "<e:a/>"), ("text", "<e:a> 007 </e:a>"), ("child", "<e:a><x/></e:a>"),
        ("foreign-root", "<f:a>abc</f:a>"), ("local-root", "<a/>"),
        ("foreign", '<e:a type="f:png"/>'), ("entry", '<e:a type="e:png"/>'),
        ("alias", '<e:a type="alias:png"/>'), ("default", '<e:a xmlns="targetNS" type="png"/>'),
        ("bare", '<e:a type="png"/>'), ("absent-prefix", '<e:a type="u:png"/>'),
        ("case", '<e:a type="e:PNG"/>'), ("other", '<e:a type="e:gif"/>'),
        ("qualified", '<e:a e:type="e:png"/>'), ("spaces", '<e:a type="  e:png  "/>'),
    ):
        attrs = 'xmlns:e="targetNS" xmlns:f="tck_test" xmlns:alias="targetNS"'
        xml = content.replace("<e:a", "<e:a " + attrs, 1).replace("<f:a", "<f:a " + attrs, 1)
        yield dict(id=case, instance=rename(xml, mapping), expected="probe")


def controls(source):
    root = source["rootUri"]
    library, = set(source["documents"]) - {root}
    entry = source["documents"][root]
    lib = source["documents"][library]
    directive, = re.findall(r"<xsd:import [^>]*/>", entry)
    check(entry.count(ELEMENT) == lib.count(ELEMENT) == lib.count(NOTATION) == 1, "source shape")
    for mode, mapping in (("relative", {}), ("absolute", {"targetNS": "urn:entry", "tck_test": "urn:library"})):
        cases = list(instances(source, mapping))
        for owner in ("unused", "used"):
            xml = entry if owner == "unused" else entry.replace(ELEMENT, '<xsd:element name="a" type="Picture"/>')

            def trial(label, schema, imported=None):
                group = deepcopy(source)
                docs = {root: rename(schema, mapping)}
                if imported is not None:
                    docs[library] = rename(imported, mapping)
                group.update(id=f"{mode}/{owner}/{label}", documents=docs, original=False, cases=cases)
                return group

            yield trial("full", xml, lib)
            yield trial("notation", xml, lib.replace(ELEMENT, ""))
            yield trial("element", xml, lib.replace(NOTATION, ""))
            yield trial("empty", xml, lib.replace(ELEMENT, "").replace(NOTATION, ""))
            yield trial("missing", xml)
            yield trial("mismatch", xml, lib.replace('targetNamespace="tck_test"', 'targetNamespace="other"'))
            local = xml.replace(directive, NOTATION).replace("test:png", "png")
            yield trial("local", local)
            yield trial("foreign-name", xml.replace(directive, NOTATION))
            yield trial("undeclared", local.replace(NOTATION, ""))
            yield trial("duplicate", local.replace(NOTATION, NOTATION * 2))
            yield trial("no-id", local.replace(' public="image/png"', ""))
            yield trial("system", local.replace('public="image/png"', 'system="png.bin"'))
            yield trial("rebound", local.replace('value="png"', 'xmlns:test="targetNS" value="test:png"'))
            yield trial("unbound", local.replace('value="png"', 'value="u:png"'))


def validate(report):
    undeclared = ("Invalid", "compilation", "NOTATION enumeration must name a declared notation.")
    local = {
        "foreign-name": undeclared, "undeclared": undeclared,
        "duplicate": ("Invalid", "compilation", "Duplicate global notation."),
        "no-id": ("Invalid", "compilation", "Notation requires a public or system identifier."),
        "unbound": ("Invalid", "assembly", "Invalid binary or QName lexical form."),
    }
    relative = ("Unsupported", "assembly", "Only absolute namespace URIs without whitespace are admitted.")
    foreign = ("Unsupported", "assembly", "Foreign component is outside the closed import profile.")
    imports = {
        "relative": dict.fromkeys(("full", "notation", "element", "empty", "mismatch"), relative),
        "absolute": dict.fromkeys(("full", "notation", "element"), foreign),
    }
    imports["relative"]["missing"] = undeclared
    imports["absolute"].update(
        empty=undeclared,
        missing=("Unsupported", "assembly", "Schema document is absent from the closed catalog."),
        mismatch=("Invalid", "assembly", "Catalog source targetNamespace differs from its reference."),
    )
    for row in report:
        name = row["id"]
        if name == KEY:
            check(row["expected"] == "valid", name)
            mode, owner, label = "relative", "unused", "full"
        else:
            mode, owner, label = name.split("/")
        refusal = imports[mode].get(label, local.get(label))
        cases = row.get("assessments", {})
        check(len(cases) == (0 if name == KEY else 16), name)
        if refusal:
            check((row["outcome"], row["phase"], row["reason"]) == refusal, name)
            check(all(v is None for v in cases.values()), name)
            continue
        check(label in {"local", "system", "rebound"} and row["outcome"] == "Valid", name)
        if owner == "used":
            namespace = "targetNS" if mode == "relative" else "urn:entry"
            names = ("entry", "alias", "default", "spaces")
            check(row["values"] == [f"{case}/QName/{namespace}/png" for case in names], name)
            accepted = {"empty", *names}
            invalid = cases.keys() - accepted
        else:
            check(row["values"] == ["text/String/ 007 "], name)
            accepted = {"fixture", "empty", "text"}
            invalid = {"child", "foreign-root", "local-root"}
        check({k for k, v in cases.items() if v == "Valid"} == accepted, name)
        check({k for k, v in cases.items() if v == "Invalid"} == invalid, name)
        check(set(cases.values()) <= {"Valid", "Invalid", "Unsupported"}, name)
    check(sum(len(r.get("values", [])) for r in report) == 30, "typed reads")


def typed_reads(trials, work):
    folder = work / "typed"
    folder.mkdir()
    project = (work / "Trace.csproj").read_text(encoding="utf-8-sig")
    reference = '<ItemGroup><Reference Include="Bosak.XPath.Core"><HintPath>Bosak.XPath.Core.dll</HintPath></Reference></ItemGroup>'
    (folder / "Reads.csproj").write_text(project.replace("</Project>", reference + "</Project>"), encoding="utf-8")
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
    receipt = read(HERE.parent / "named-attribute-exclusions/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 108, "Invalid": 69, None: 19}, "inventory")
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
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 56 and len(results) == 896, "control inventory")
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
    print("Verified both sessions on 196 originals, 896 controls, 30 typed reads and 57 compilation traces.")
