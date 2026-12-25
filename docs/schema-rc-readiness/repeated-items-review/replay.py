"""Isolate ITEM occurrence limits and attribute selection."""
import argparse
from decimal import Decimal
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
    long, short = map(xml, root.findall("items/item"))
    plain = '<item price="088.10" quantity="+02"/>'
    cases = {"sample": xml(root.find("items"))}
    for label, content in (
        ("empty", ""), ("plain", plain), ("long", long), ("short", short),
        ("reverse", short + long), ("id-empty", '<item id=""/>'),
        ("id-description", '<item id="x"><description/></item>'),
        ("negative", '<item price="-1"/>'), ("zero", '<item quantity="0"/>'),
        ("foreign", '<item xmlns="urn:other"/>'), ("blank", "<item><description/></item>"),
        ("distinct", plain + '<item price="3.50" quantity="4"/>'),
        ("distinct-short", short + '<item id=" 007 " price="3.50" quantity="4"/>'),
        ("distinct-long", long + '<item price="3.50" quantity="4"><description> Book </description></item>'),
        ("bad-last", plain + '<item price="-1"/>'),
    ):
        cases[label] = "<items>" + content + "</items>"
    for kind, body in (("plain", plain), ("short", short), ("long", long)):
        for count in (2, 3, 16, 17):
            cases[f"{kind}-{count}"] = "<items>" + body * count + "</items>"

    for owner in ("named", "inline"):
        for maximum in ("1", "2", "16", "unbounded"):
            for kind in ("alternatives", "id-only", "default-only", "base", "short", "long",
                         "flat-short", "flat-long"):
                wrapper = ET.fromstring(xml(types["POITEMS"]))
                item = wrapper[0][0]
                if maximum == "1":
                    del item.attrib["maxOccurs"]
                else:
                    item.set("maxOccurs", maximum)
                base = types["ITEM"]
                declarations = [base]
                if kind in ("alternatives", "id-only", "default-only"):
                    if kind != "default-only":
                        declarations.append(types["SHORT_ITEM_DEFN"])
                    if kind != "id-only":
                        declarations.append(types["LONG_ITEM_DEFN"])
                    if kind == "id-only":
                        item.remove(item[1])
                    if kind == "default-only":
                        item.remove(item[0])
                else:
                    item[:] = []
                    if kind != "base":
                        derived = types["SHORT_ITEM_DEFN" if kind.endswith("short") else "LONG_ITEM_DEFN"]
                        item.set("type", derived.get("name"))
                        if kind.startswith("flat"):
                            flat = ET.Element(XS + "complexType", name=derived.get("name"))
                            extra = derived.find(".//" + XS + "extension")[0]
                            flat[:] = [*base, extra] if kind.endswith("short") else [extra, *base]
                            declarations = [flat]
                        else:
                            declarations.append(derived)
                entry = ET.Element(XS + "element", name="items")
                if owner == "named":
                    entry.set("type", "POITEMS")
                    declarations.insert(0, wrapper)
                else:
                    del wrapper.attrib["name"]
                    entry.append(wrapper)
                schema = ET.Element(XS + "schema")
                schema[:] = [entry, *declarations, types["PRICE"]]
                yield variant(f"{owner}/{maximum}/{kind}", {uri: xml(schema)}, cases)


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
    values = {}
    for index, trial in enumerate(trials):
        output = f"values-{index}.json"
        (folder / "input.json").write_text(json.dumps([trial]), encoding="utf-8")
        subprocess.run(["dotnet", str(host / "Reads.dll"), "input.json", output],
                       cwd=folder, check=True, timeout=120)
        batch = read(folder / output)
        check(set(batch) == {trial["id"] + "/" + c["id"] for c in trial["cases"]}, trial["id"])
        values.update(batch)
    return values


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "item-description/package-replay.json")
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
    check(len(trials) == 65 and len(results) == 1793, "control inventory")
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
    validate(report, trials)
    return report


def validate(report, trials):
    check(len(report) == 66, "inventory")
    check(report[0]["id"] == KEY and report[0]["expected"] == "valid" and
          report[0]["outcome"] == "Unsupported" and report[0]["reason"] == report[1]["reason"],
          "original order refusal")
    for trial, row in zip(trials[1:], report[2:], strict=True):
        owner, limit, kind = trial["id"].split("/")
        if limit == "unbounded" or kind not in ("base", "flat-short", "flat-long"):
            check(row["outcome"] == "Unsupported" and row["phase"] == "compilation", trial["id"])
            continue
        check(row["outcome"] == "Valid", trial["id"])
        for case in trial["cases"]:
            children = list(ET.fromstring(case["instance"]))
            valid = 1 <= len(children) <= int(limit)
            attributes, descriptions = [], []
            for index, child in enumerate(children):
                valid &= child.tag == "item" and ("id" not in child.attrib or kind == "flat-short")
                valid &= len(child) == int(kind == "flat-long")
                for name, value in child.attrib.items():
                    if name == "quantity":
                        valid &= int(value) > 0
                        typed = f"Integer/{int(value)}"
                    elif name == "price":
                        price = Decimal(value)
                        valid &= price >= 0
                        typed = f"Decimal/{price.normalize():f}"
                    else:
                        check(name == "id", name)
                        typed = "String/" + value
                    attributes.append(f"{index}/@{name}/{typed}")
                if len(child):
                    check(child[0].tag == "description", "unexpected child")
                    descriptions.append(f"{index}/description/String/{child[0].text or ''}")
            key = trial["id"] + "/" + case["id"]
            check(row["assessments"][case["id"]] == ("Valid" if valid else "Invalid"), key)
            if valid:
                check(row["values"][case["id"]] == sorted(attributes) + descriptions, key)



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
    print("Verified 196 original cases and 1,793 diagnostic observations.")
