"""Isolate ORDER wrapper boundaries with and without inheritance."""
import argparse
from decimal import Decimal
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
    for buyer in ("none", "choice", "sequence"):
        for addresses in (False, True):
            for items in ("none", "selection", "pair", "base", "direct"):
                fields = ["email", "tax", "bill-amount", "currency"]
                if buyer != "none":
                    fields.append("buyer")
                if addresses:
                    fields.extend(["billing-address", "shipping-address"])
                if items != "none":
                    fields.append("items")
                for form in ("direct", "extension"):
                    for required in (False, True):
                        order = ET.fromstring(xml(types["ORDER"]))
                        extension = order.find(".//" + XS + "extension")
                        sequence = extension[0]
                        sequence[:] = [f for f in sequence if f.get("name") in fields]
                        if not required:
                            extension.remove(extension[1])
                        parts = [ET.Element(XS + "element", name="order", type="ORDER"), order]
                        if form == "direct":
                            order[:] = list(extension)
                        else:
                            parts.append(ET.Element(XS + "complexType", name="PO_BUSINESS_RULES"))
                        if buyer != "none":
                            person = ET.fromstring(xml(types["BUYER"]))
                            if buyer == "sequence":
                                person[:] = [person[0][0]]
                            parts.append(person)
                        if addresses:
                            parts.extend([types["ADDRESS"], types["GEOGRAPHIC_LOCATION"]])
                        parts.extend([types["EMAIL"], types["PRICE"]])
                        if items != "none":
                            collection = ET.fromstring(xml(types["POITEMS"]))
                            particle = collection[0][0]
                            if items != "selection":
                                particle.set("maxOccurs", "2")
                            if items in ("base", "direct"):
                                particle[:] = []
                            parts.extend([collection, types["ITEM"]])
                            if items == "direct":
                                # Inline the numeric base attributes and omit the extra named item type.
                                parts.pop()
                                del particle.attrib["type"]
                                inline = ET.SubElement(particle, XS + "complexType")
                                inline[:] = list(types["ITEM"])
                            if items in ("selection", "pair"):
                                parts.extend([types["SHORT_ITEM_DEFN"], types["LONG_ITEM_DEFN"]])
                        schema = ET.Element(XS + "schema")
                        schema[:] = parts
                        sample = ET.fromstring(xml(root))
                        sample[:] = [node for node in sample if node.tag in fields]
                        if not required:
                            del sample.attrib["id"]
                        if items in ("base", "direct"):
                            for item in sample.find("items"):
                                item[:] = []
                                item.text = None
                                item.attrib.pop("id", None)
                        cases = {"sample": xml(sample), "empty": "<order/>"}
                        if items in ("base", "direct"):
                            spaced = ET.fromstring(xml(sample))
                            spaced.find("items")[0].text = "  "
                            cases["spaced"] = xml(spaced)
                        for label in ("toggle-id", "missing-tax", "wrong-order", "bad-email", "negative",
                                      "bad-tax", "bad-bill", "company", "partial", "reverse", "zero", "third"):
                            doc = ET.fromstring(xml(sample))
                            if label == "toggle-id":
                                if required:
                                    del doc.attrib["id"]
                                else:
                                    doc.set("id", "100")
                            elif label == "missing-tax":
                                doc.remove(doc.find("tax"))
                            elif label == "wrong-order":
                                doc[-2:] = [doc[-1], doc[-2]]
                            elif label == "bad-email":
                                doc.find("email").text = "invalid"
                            elif label in ("negative", "bad-tax"):
                                doc.find("tax").text = "-1" if label == "negative" else "11.81"
                            elif label == "bad-bill":
                                doc.find("bill-amount").text = "119.91"
                            elif label == "company" and buyer != "none":
                                doc.find("buyer")[:] = [ET.fromstring("<Establishment>ACME</Establishment>")]
                            elif label == "partial" and addresses:
                                ET.SubElement(doc.find("shipping-address"), "city").text = "ABC"
                            elif label == "reverse" and items != "none":
                                doc.find("items")[:] = list(reversed(doc.find("items")))
                            elif label == "zero" and items != "none":
                                doc.find("items")[1].set("quantity", "0")
                            elif label == "third" and items != "none":
                                doc.find("items").append(doc.find("items")[1])
                            else:
                                continue
                            cases[label] = xml(doc)
                        key = f"{form}/{int(required)}/{buyer}/{int(addresses)}/{items}"
                        yield variant(key, {uri: xml(schema)}, cases)


    # Keep the two address instances while trimming optional schema fields.
    for count in (4, 5, 6):
        for middle in (False, True):
            order = ET.fromstring(xml(types["ORDER"]))
            ext = order[0][0]
            ext[0].remove(ext[0].find(XS + "element[@name='items']"))
            order[:] = list(ext)
            person = ET.fromstring(xml(types["BUYER"]))
            person[:] = [person[0][0]]
            if not middle:
                person[0].remove(person[0][1])
            address = ET.fromstring(xml(types["ADDRESS"]))
            address[0][:] = list(address[0])[:count]
            schema = ET.Element(XS + "schema")
            schema[:] = [ET.Element(XS + "element", name="order", type="ORDER"), order, person, address,
                         types["GEOGRAPHIC_LOCATION"], types["EMAIL"], types["PRICE"]]
            sample = ET.fromstring(xml(root))
            sample.remove(sample.find("items"))
            billing = sample.find("billing-address")
            billing[:] = list(billing)[:count]
            full = ET.fromstring(xml(sample))
            full.find("shipping-address")[:] = list(billing)
            if middle:
                full.find("buyer").insert(1, ET.fromstring("<middlName>M</middlName>"))
            if middle and count == 6:
                continue  # Already covered in the matrix.
            yield variant(f"capacity/{count}/{int(middle)}", {uri: xml(schema)},
                          {"sample": xml(sample), "full": xml(full)})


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
    receipt = read(HERE.parent / "item-selection/package-replay.json")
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
    check(len(trials) == 126 and len(results) == 1567, "control inventory")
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
    check(len(report) == 127, "inventory")
    check(report[0]["id"] == KEY and report[0]["outcome"] == "Unsupported" and
          report[0]["expected"] == "valid" and report[0]["reason"] == report[1]["reason"], "original refusal")
    check(Counter(row["outcome"] for row in report[1:]) == {"Valid": 21, "Unsupported": 105}, "catalogs")
    check(Counter(v for row in report[1:] for v in row["assessments"].values()) ==
          {None: 1339, "Valid": 78, "Invalid": 141, "Unsupported": 9}, "assessments")
    for trial, row in zip(trials, report[1:], strict=True):
        key = row["id"]
        if key.startswith("capacity/"):
            _, fields, middle = key.split("/")
            capacity = 6 + 2 * int(fields) + int(middle)
            check(row["outcome"] == ("Valid" if capacity <= 16 else "Unsupported"), key)
        if row["outcome"] != "Valid":
            continue
        for case in trial["cases"]:
            label = case["id"]
            valid = label in ("sample", "full", "partial", "reverse", "bad-tax", "bad-bill")
            unsupported = label == "toggle-id" and key.startswith("direct/0/")
            verdict = "Valid" if valid else "Unsupported" if unsupported else "Invalid"
            check(row["assessments"][label] == verdict, key + "/" + label)
            if valid:
                check(row["values"][label] == expected_values(ET.fromstring(case["instance"])), key + "/" + label)


def expected_values(root):
    attributes, leaves = [], []

    def walk(node, path):
        for name, value in node.attrib.items():
            typed = {"id": "String/" + value, "quantity": "Integer/" + value}.get(name)
            if name == "price":
                typed = f"Decimal/{Decimal(value).normalize():f}"
            check(typed is not None, name)
            attributes.append(path + "/@" + name + "/" + typed)
        if len(node):
            for index, child in enumerate(node):
                walk(child, (path + "/" if path else "") + str(index))
        elif node.tag not in ("item", "shipping-address", "billing-address"):
            typed = (f"Decimal/{Decimal(node.text).normalize():f}" if node.tag in ("tax", "bill-amount")
                     else "String/" + (node.text or ""))
            leaves.append(path + "/" + typed)

    walk(root, "")
    return sorted(attributes) + leaves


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
    print("Verified 196 original cases and 1,567 diagnostic observations.")
