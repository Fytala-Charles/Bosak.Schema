"""Isolate ITEM attribute inheritance and description extensions."""
import argparse
from collections import Counter
import json
from pathlib import Path
import runpy
import shutil
import tempfile
import subprocess
import xml.etree.ElementTree as ET

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "particlesdb006-review/replay.py"))
read, check, digest, verify, trace, compare = (
    prior[k] for k in ("read", "check", "digest", "verify", "trace", "compare"))
KEY = "Assert/assert_019"
XS = "{http://www.w3.org/2001/XMLSchema}"
ET.register_namespace("xs", XS[1:-1])


def controls(source):
    uri = source["rootUri"]
    documents = source["documents"]
    fixture = source["cases"][0]["instance"]
    root = ET.fromstring(fixture)
    types = {t.get("name"): t for doc in documents.values() for t in ET.fromstring(doc)
             if t.tag in (XS + "complexType", XS + "simpleType")}

    def xml(element):
        return ET.tostring(element, encoding="unicode").strip()

    def variant(name, catalog, cases):
        return dict(source, id=name, original=False, documents=catalog, cases=[
            dict(id=k, instance=v, expected="probe") for k, v in cases.items()])

    yield variant("fixture", documents, {"fixture": fixture})
    items = root.findall("items/item")
    check(len(items) == 2, "item inventory")
    cases = {"long": xml(items[0]), "short": xml(items[1])}
    for label, attributes in (
        ("empty", ""), ("quantity", 'quantity="1"'), ("price", 'price="0"'),
        ("pair", 'price="088.10" quantity="+02"'), ("zero", 'quantity="0"'),
        ("negative", 'price="-1"'), ("fraction", 'quantity="1.5"'), ("bad", 'price="abc"'),
        ("id", 'id=" 007 "'), ("other", 'other="x"'),
    ):
        for suffix, content in (("", ""), ("-description", "<description> Book </description>")):
            cases[label + suffix] = f"<item {attributes}>{content}</item>"
    cases.update(blank="<item><description/></item>",
                 duplicate="<item><description/><description/></item>",
                 foreign="<item><description xmlns='urn:other'/></item>",
                 nested="<item><description><x/></description></item>",
                 text="<item>Book</item>")
    for profile, fields in (("empty", ""), ("quantity", "q"), ("price", "p"),
                            ("both", "qp"), ("decimal", "qd"), ("strings", "ss")):
        base = ET.fromstring(xml(types["ITEM"]))
        if fields == "ss":
            for attribute in base:
                attribute.set("type", "xs:string")
        else:
            if "d" in fields:
                base[1].set("type", "xs:decimal")
            base[:] = [a for a in base if a.get("name")[0] in fields or
                       a.get("name") == "price" and "d" in fields]
        for kind in ("base", "short", "long", "flat-short", "flat-long"):
            components = [base]
            if kind != "base":
                derived = types["SHORT_ITEM_DEFN" if kind.endswith("short") else "LONG_ITEM_DEFN"]
                if kind.startswith("flat"):
                    flat = ET.Element(XS + "complexType", name=derived.get("name"))
                    extra = derived.find(".//" + XS + "extension")[0]
                    flat[:] = [*base, extra] if kind.endswith("short") else [extra, *base]
                    components = [flat]
                else:
                    components.append(derived)
            name = components[-1].get("name")
            if "p" in fields:
                components.append(types["PRICE"])
            schema = (f'<xs:schema xmlns:xs="{XS[1:-1]}"><xs:element name="item" type="{name}"/>'
                      + "".join(map(xml, components)) + "</xs:schema>")
            yield variant(f"{profile}/{kind}", {uri: schema}, cases)


def typed_reads(trials, work):
    folder = work / "typed"
    folder.mkdir()
    project = ET.parse(work / "Trace.csproj")
    group = ET.SubElement(project.getroot(), "ItemGroup")
    core = ET.SubElement(group, "Reference", Include="Bosak.XPath.Core")
    ET.SubElement(core, "HintPath").text = "Bosak.XPath.Core.dll"
    project.write(folder / "Reads.csproj", encoding="utf-8")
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
    receipt = read(HERE.parent / "buyer-choice/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 118, "Invalid": 72, None: 6}, "inventory")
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
    check(len(trials) == 31 and len(results) == 811, "control inventory")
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
        cases = [c for c in trial["cases"] if row["assessments"][c["id"]] == "Valid"]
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
    check(len(report) == 32, "inventory")
    check(report[0]["id"] == KEY and report[0]["expected"] == "valid" and
          report[0]["outcome"] == "Unsupported" and report[0]["reason"] == report[1]["reason"],
          "original order refusal")
    records = {r["id"]: r for r in report[1:]}
    for profile in ("empty", "quantity", "price", "both", "decimal", "strings"):
        for shape in ("base", "flat-short", "flat-long"):
            check(records[f"{profile}/{shape}"]["outcome"] == "Valid", profile + "/" + shape)
        for shape, reason in (
            ("short", "Expected sequence, admitted attributes then zero to eight assertions."),
            ("long", "Product extension requires an abstract product base declaration."),
        ):
            row = records[f"{profile}/{shape}"]
            check(row["outcome"] == "Unsupported" and row["phase"] == "compilation" and
                  row["reason"] == reason, row["id"])
    check(Counter(v for row in records.values() for v in row["assessments"].values()) ==
          {None: 325, "Valid": 84, "Invalid": 362, "Unsupported": 40}, "assessment inventory")
    exports = [values for row in records.values() for values in row.get("values", {}).values()]
    check(len(exports) == 84 and Counter(v.split("/")[0] for values in exports for v in values) ==
          {"price": 36, "quantity": 33, "id": 9, "String": 31}, "typed inventory")
    short = records["both/flat-short"]["values"]
    long = records["both/flat-long"]["values"]
    check(short["short"] == ["id/String/105", "price/Decimal/20", "quantity/Integer/2"], "short item")
    check(long["long"] == ["price/Decimal/88.1", "quantity/Integer/1",
                            "String/Inside Java Virtual Machine: Sun Press (James Gosling)"], "long item")
    check(short["id"] == ["id/String/ 007 "] and long["blank"] == ["String/"] and
          long["pair-description"] == ["price/Decimal/88.1", "quantity/Integer/2", "String/ Book "],
          "typed normalization")
    for shape, suffix in (("base", ""), ("flat-short", ""), ("flat-long", "-description")):
        full = records["both/" + shape]["assessments"]
        check(all(full[c + suffix] == "Invalid" for c in ("zero", "fraction", "negative", "bad")), shape)
        check(records["decimal/" + shape]["assessments"]["negative" + suffix] == "Valid", "price facet")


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
    print("Verified 196 original cases and 811 diagnostic observations.")
