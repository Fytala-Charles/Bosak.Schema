"""Isolate purchase order extension, assertion and nested type boundaries."""
import argparse
from collections import Counter
import json
from pathlib import Path
import runpy
import shutil
import tempfile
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

    def variant(name, catalog, cases):
        return dict(source, id=name, original=False, documents=catalog, cases=[
            dict(id=k, instance=v, expected="probe") for k, v in cases.items()])

    def xml(element):
        return ET.tostring(element, encoding="unicode")

    def only(body):
        return {uri: '<xs:schema xmlns:xs="' + XS[1:-1] + '">' + body + '</xs:schema>'}

    order_cases = {"fixture": fixture, "missing-id": fixture.replace(' id="100"', ''),
                   "bad-tax": fixture.replace("10.81", "11.81"),
                   "bad-bill": fixture.replace("118.91", "119.91"),
                   "partial": fixture.replace("<shipping-address />",
                                              "<shipping-address><city>ABC</city></shipping-address>")}
    yield variant("fixture", documents, order_cases)
    types = {t.get("name"): t for doc in documents.values() for t in ET.fromstring(doc)
             if t.tag in (XS + "complexType", XS + "simpleType")}

    # Keep the original include or isolate the extension with one string child.
    for scope in ("included", "minimal"):
        for required in (True, False):
            for mask in range(8):
                schema = ET.fromstring(documents[uri])
                order = schema.find(XS + "complexType")
                extension = order.find(".//" + XS + "extension")
                if not required:
                    extension.remove(extension.find(XS + "attribute"))
                rules = schema.find(XS + "complexType[@name='PO_BUSINESS_RULES']")
                assertions = rules.findall(XS + "assert")
                check(len(assertions) == 3, "business rules")
                for i, assertion in enumerate(assertions):
                    if not mask & (1 << i):
                        rules.remove(assertion)
                if scope == "included":
                    catalog = {**documents, uri: xml(schema)}
                    cases = order_cases
                else:
                    sequence = extension.find(XS + "sequence")
                    sequence[:] = [sequence[-1]]
                    catalog = only(xml(schema.find(XS + "element")) + xml(order) + xml(rules))
                    cases = {"currency": '<order id="100"><currency>USD</currency></order>',
                             "missing-id": "<order><currency>USD</currency></order>", "empty": "<order/>"}
                yield variant(f"{scope}/{int(required)}/{mask}", catalog, cases)

    for name in ("buyer", "billing-address", "items", "email", "tax"):
        decl = types["ORDER"].find(".//" + XS + "element[@name='" + name + "']")
        original = xml(root.find(name)).strip()
        cases = {"sample": original, "empty": f"<{name}/>", "unexpected": f"<{name}><x/></{name}>"}
        if name == "buyer":
            cases.update(company="<buyer><Establishment>ACME</Establishment></buyer>",
                         incomplete="<buyer><fName>Jimmy</fName></buyer>")
        elif name == "billing-address":
            cases.update(short="<billing-address><city>AB</city></billing-address>",
                         partial="<billing-address><city>ABC</city></billing-address>")
        elif name == "items":
            cases.update(short='<items><item id="105" price="20"/></items>',
                         long='<items><item price="20"><description>Book</description></item></items>',
                         negative='<items><item id="105" price="-1"/></items>')
        elif name == "email":
            cases.update(malformed="<email>invalid</email>")
        else:
            cases.update(negative="<tax>-1</tax>")
        deps = {"buyer": ["BUYER"], "billing-address": ["ADDRESS", "GEOGRAPHIC_LOCATION"],
                "items": ["POITEMS", "ITEM", "SHORT_ITEM_DEFN", "LONG_ITEM_DEFN", "PRICE"],
                "tax": ["PRICE"], "email": ["EMAIL"]}[name]
        yield variant(name, only(xml(decl) + "".join(xml(types[k]) for k in deps)), cases)
        if name == "buyer":
            buyer = ET.fromstring(xml(types["BUYER"]))
            buyer[:] = [buyer[0][0]]
            yield variant("buyer/sequence", only(xml(decl) + xml(buyer)), cases)
        if name == "items":
            items = ET.fromstring(xml(types["POITEMS"]))
            item = items[0][0]
            item[:] = []
            for kind in ("ITEM", "SHORT_ITEM_DEFN", "LONG_ITEM_DEFN"):
                item.set("type", kind)
                body = xml(decl) + xml(items) + xml(types["ITEM"]) + xml(types["PRICE"])
                if kind != "ITEM":
                    body += xml(types[kind])
                yield variant("items/" + kind, only(body), cases)

    for required in (True, False):
        for mask in range(8):
            body = '<xs:element name="order" type="ORDER"/><xs:complexType name="ORDER">'
            body += '<xs:sequence><xs:element name="currency" type="xs:string"/></xs:sequence>'
            if required:
                body += '<xs:attribute name="id" type="xs:string" use="required"/>'
            body += "".join(xml(a) for i, a in enumerate(types["PO_BUSINESS_RULES"]) if mask & (1 << i))
            yield variant(f"direct/{int(required)}/{mask}", only(body + "</xs:complexType>"),
                          {"currency": '<order id="100"><currency>USD</currency></order>',
                           "missing-id": "<order><currency>USD</currency></order>", "empty": "<order/>"})


    # Separate expression length from grammar and keep the original price paths.
    address = types["PO_BUSINESS_RULES"][0].get("test")
    compact = " ".join(address.split())
    check((len(address), len(compact)) == (524, 380), "address lengths")
    for label, test in (("original", address), ("compact", compact), ("none", None)):
        body = xml(types["ADDRESS"]) + xml(types["GEOGRAPHIC_LOCATION"])
        body += '<xs:element name="order" type="ORDER"/><xs:complexType name="ORDER"><xs:sequence>'
        body += "".join(xml(t) for t in types["ORDER"].iter(XS + "element") if t.get("type") == "ADDRESS")
        body += "</xs:sequence>"
        if test:
            body += xml(ET.Element(XS + "assert", test=test))
        yield variant("addresses/" + label, only(body + "</xs:complexType>"), {
            "sample": "<order>" + xml(root.find("billing-address")) + "<shipping-address/></order>",
            "empty": "<order><billing-address/><shipping-address/></order>",
            "partial": "<order><billing-address/><shipping-address><city>ABC</city></shipping-address></order>"})

    for mask in range(4):
        body = '<xs:element name="order" type="ORDER"/><xs:complexType name="ORDER"><xs:sequence>'
        body += '<xs:element name="items" type="ITEMS"/><xs:element name="tax" type="xs:decimal"/>'
        body += '<xs:element name="bill-amount" type="xs:decimal"/></xs:sequence>'
        body += "".join(xml(a) for i, a in enumerate(types["PO_BUSINESS_RULES"][1:]) if mask & (1 << i))
        body += ('</xs:complexType><xs:complexType name="ITEMS"><xs:sequence>'
                 '<xs:element name="item" type="ITEM" maxOccurs="2"/></xs:sequence></xs:complexType>'
                 '<xs:complexType name="ITEM"><xs:attribute name="price" type="xs:decimal"/></xs:complexType>')
        sample = ('<order><items><item price="88.10"/><item price="20"/></items>'
                  '<tax>10.81</tax><bill-amount>118.91</bill-amount></order>')
        yield variant(f"amounts/{mask}", only(body), {
            "sample": sample, "bad-tax": sample.replace("10.81", "11.81"),
            "bad-bill": sample.replace("118.91", "119.91")})

    for kind in ("ITEM", "SHORT_ITEM_DEFN", "LONG_ITEM_DEFN"):
        body = f'<xs:element name="item" type="{kind}"/>' + xml(types["PRICE"]) + xml(types["ITEM"])
        if kind != "ITEM":
            body += xml(types[kind])
        yield variant("single/" + kind, only(body), {
            "plain": '<item price="20" quantity="2"/>', "short": xml(root.find("items")[1]),
            "long": xml(root.find("items")[0]), "negative": '<item price="-1"/>',
            "zero": '<item quantity="0"/>'})


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "open022/package-replay.json")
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
    check(len(trials) == 68 and len(results) == 264, "control inventory")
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
        if trial["id"] not in ("buyer/sequence", "billing-address", "direct/0/0", "direct/1/0"):
            continue
        cases = [c for c in trial["cases"] if row["assessments"][c["id"]] == "Valid"]
        if cases:
            probes.append(dict(trial, cases=cases))
    values = prior["typed_reads"](probes, work)
    for row in report[1:]:
        if row["id"] in {probe["id"] for probe in probes}:
            row["values"] = {case: values.pop(row["id"] + "/" + case)
                             for case, verdict in row["assessments"].items()
                             if verdict == "Valid"}
    check(not values, "extra values")
    validate(report)
    return report


def validate(report):
    check(len(report) == 69 and report[0]["id"] == KEY, "report inventory")
    records = {r["id"]: r for r in report[1:]}
    check(report[0]["expected"] == "valid" and report[0]["outcome"] == "Unsupported"
          and report[0]["reason"] == records["fixture"]["reason"], "original refusal")
    check(Counter(r["outcome"] for r in report[1:]) == {"Valid": 9, "Unsupported": 59}, "compilation")
    check(Counter(v for r in report[1:] for v in r["assessments"].values()) ==
          {None: 229, "Valid": 15, "Invalid": 19, "Unsupported": 1}, "assessments")
    for required in (0, 1):
        for scope in ("included", "minimal"):
            reasons = {records[f"{scope}/{required}/{mask}"]["reason"] for mask in range(8)}
            check(len(reasons) == 1 and None not in reasons, "extension refusal drift")
    for key in ("addresses/compact", "amounts/1", "amounts/2", "amounts/3"):
        check(records[key]["reason"] == "Structural assertion grammar is outside the profile.", key)
    values = [items for r in report[1:] for items in r.get("values", {}).values()]
    check(len(values) == 6 and sum(map(len, values)) == 11, "typed reads")
    check(records["buyer/sequence"]["values"]["sample"] == ["String/Jimmy", "String/Nice"], "buyer")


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
    print("Verified 196 original cases and 264 diagnostic observations.")
