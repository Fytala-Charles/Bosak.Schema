"""Isolate chained imports and extension of qualified sequences in elemZ009."""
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
KEY = "MS-Element2006-07-15/elemZ009"
rename = runpy.run_path(str(HERE.parent / "relative-namespace-review/replay.py"))["rename"]


def instances(source, mapping, base, added):
    yield dict(id="fixture", instance=rename(source["cases"][0]["instance"], mapping), expected="probe")
    for case, children in (
        ("empty", ""), ("base", "<p:b/>"), ("added", "<q:a/>"),
        ("ordered", "<p:b/><q:a/>"), ("reverse", "<q:a/><p:b/>"),
        ("text", "<p:b> 007 </p:b><q:a>two</q:a>"),
        ("extra-base", "<p:b/><p:b/><q:a/>"), ("extra-added", "<p:b/><q:a/><q:a/>"),
        ("unqualified", "<b/><a/>"), ("entry", "<m:b/><m:a/>"),
        ("foreign", "<b:b/><a:a/>"), ("derived", "<a:b/><a:a/>"),
        ("nested", "<p:b><x/></p:b><q:a/>"), ("attribute", '<p:b v="1"/><q:a/>'),
        ("mixed", "<p:b/>content<q:a/>"), ("case", "<p:B/><q:a/>"),
        ("missing-owner", None), ("wrong-owner", "<p:b/><q:a/>"),
        ("repeat-owner", "<p:b/><q:a/>"),
    ):
        tag = "a:a" if case == "wrong-owner" else "m:a"
        owner = f"<{tag}>{children}</{tag}>" if children is not None else ""
        if case == "repeat-owner":
            owner *= 2
        xml = (f'<m:root xmlns:m="main" xmlns:a="a" xmlns:b="b" xmlns:p="{base}" xmlns:q="{added}">'
               f'{owner}</m:root>')
        yield dict(id=case, instance=rename(xml, mapping), expected="probe")


def controls(source):
    root = source["rootUri"]
    docs = source["documents"]
    mid, = [uri for uri in docs if uri.endswith("_a.xsd")]
    leaf, = [uri for uri in docs if uri.endswith("_b.xsd")]
    entry, derived, basis = docs[root], docs[mid], docs[leaf]
    import_a, = re.findall(r"<xsd:import [^>]*/>", entry)
    import_b, = re.findall(r"<xsd:import [^>]*/>", derived)
    type_a, = re.findall(r"<xsd:complexType .*?</xsd:complexType>", derived, re.S)
    type_b, = re.findall(r"<xsd:complexType .*?</xsd:complexType>", basis, re.S)
    flat = ('<xsd:complexType name="a"><xsd:sequence><xsd:element name="b"/>'
            '<xsd:element name="a"/></xsd:sequence></xsd:complexType>')
    local = entry.replace('type="a:a"', 'type="m:a"')
    shapes = {
        "chain": (docs, "b", "a"),
        "pair": ({root: entry, mid: derived.replace(import_b, type_b).replace('xmlns:b="b"', 'xmlns:b="a"')}, "a", "a"),
        "import-flat": ({root: entry, mid: derived.replace(import_b, "").replace(type_a, flat)}, "a", "a"),
        "import-base": ({root: local.replace(import_a, import_b + type_a.replace('base="b:b"', 'xmlns:b="b" base="b:b"')),
                         leaf: basis}, "b", "main"),
        "local": ({root: local.replace(import_a, type_b + type_a.replace('base="b:b"', 'base="m:b"'))}, "main", "main"),
        "abstract": ({root: local.replace(import_a, type_b.replace('name="b">', 'name="b" abstract="true">') +
                                        type_a.replace('base="b:b"', 'base="m:b"'))}, "main", "main"),
        "local-flat": ({root: local.replace(import_a, flat)}, "main", "main"),
    }

    def trial(label, documents, mapping, base, added):
        group = deepcopy(source)
        group.update(id=label, original=False, cases=list(instances(source, mapping, base, added)))
        group["documents"] = {uri: rename(xml, mapping) for uri, xml in documents.items()}
        return group

    for mode, mapping in (("relative", {}), ("absolute", {n: "urn:review:" + n for n in ("main", "a", "b")})):
        for shape, (documents, base, added) in shapes.items():
            for kind in ("implicit", "string"):
                variant = documents
                if kind == "string":
                    variant = {uri: re.sub(r'<xsd:element name="([ab])"/>', r'<xsd:element name="\1" type="xsd:string"/>', xml)
                               for uri, xml in documents.items()}
                    check(sum(doc.count('type="xsd:string"') for doc in variant.values()) == 2, shape)
                yield trial(f"{mode}/{shape}/{kind}", variant, mapping, base, added)
                if mode == "relative" and shape in {"local", "local-flat"}:
                    standalone = variant[root].replace('targetNamespace="main"', "").replace('elementFormDefault="qualified"', "")
                    standalone = standalone.replace('type="m:', 'type="').replace('base="m:', 'base="')
                    unqualified = trial(f"none/{shape}/{kind}", {root: standalone}, mapping, base, added)
                    for case in unqualified["cases"][1:]:
                        xml = case["instance"].replace("m:root", "root")
                        xml = xml.replace("<m:a>", "<a>").replace("</m:a>", "</a>")
                        if case["id"] == "unqualified":
                            xml = xml.replace("<b/><a/>", '<b xmlns=""/><a xmlns=""/>')
                        case["instance"] = re.sub(r"(</?)[pq]:", r"\1", xml)
                    yield unqualified
        for label, uri in (("middle", mid), ("base", leaf)):
            for change in ("missing", "mismatch"):
                variant = docs.copy()
                if change == "missing":
                    del variant[uri]
                else:
                    variant[uri] = re.sub('targetNamespace="[ab]"', 'targetNamespace="urn:other"', docs[uri])
                yield trial(f"{mode}/{label}/{change}", variant, mapping, "b", "a")


def validate(report):
    failures = {
        "relative/middle/missing": ("Unsupported", "compilation", "The local type must resolve to an admitted scalar type."),
        "absolute/middle/missing": ("Unsupported", "assembly", "Schema document is absent from the closed catalog."),
        "absolute/middle/mismatch": ("Invalid", "assembly", "Catalog source targetNamespace differs from its reference."),
    }
    for row in report:
        name = row["id"]
        if name == KEY:
            check(row["expected"] == "valid", name)
            mode, shape, kind = "relative", "chain", "implicit"
        else:
            mode, shape, kind = name.split("/")
        cases = row.get("assessments", {})
        check(len(cases) == (0 if name == KEY else 20), name)
        if shape == "local-flat" or name == "none/local/string":
            check(row["outcome"] == "Valid" and row["values"] == ["String/ 007 ", "String/two"], name)
            valid = {"ordered", "text", "unqualified" if mode == "none" else "entry"}
            unsupported = {"attribute", "nested"} if kind == "implicit" else {"attribute"}
            check({k for k, v in cases.items() if v == "Valid"} == valid, name)
            check({k for k, v in cases.items() if v == "Unsupported"} == unsupported, name)
            check(set(cases.values()) == {"Valid", "Invalid", "Unsupported"}, name)
            continue
        if name in failures:
            refusal = failures[name]
        elif shape in {"local", "abstract"}:
            reason = ("Product extension requires an abstract product base declaration." if shape == "local"
                      else "Product extension requires the inherited product layout.")
            refusal = "Unsupported", "compilation", reason
        else:
            reason = ("Only absolute namespace URIs without whitespace are admitted." if mode == "relative"
                      else "Foreign component is outside the closed import profile.")
            refusal = "Unsupported", "assembly", reason
        check((row["outcome"], row["phase"], row["reason"]) == refusal, name)
        check(all(value is None for value in cases.values()), name)
    check(sum(len(r.get("values", [])) for r in report) == 14, "typed reads")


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
    receipt = read(HERE.parent / "imported-notation/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 109, "Invalid": 69, None: 18}, "inventory")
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
    check(len(trials) == 40 and len(results) == 800, "control inventory")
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
    print("Verified both sessions on 196 originals, 800 controls, 14 typed reads and 41 compilation traces.")
