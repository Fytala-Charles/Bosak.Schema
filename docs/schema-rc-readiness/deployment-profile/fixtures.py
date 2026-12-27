"""Materialize deterministic, local-only validation fixtures for independent processors."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import hashlib
import json
from pathlib import Path
from xml.etree import ElementTree as ET

BASE = Path(__file__).resolve().parents[1]
PRICE = """<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema"
    xmlns:p="urn:bosak:example:prices" targetNamespace="urn:bosak:example:prices"
    elementFormDefault="qualified">
  <xs:element name="price" type="p:PriceType"/>
  <xs:complexType name="PriceType">
    <xs:simpleContent>
      <xs:extension base="xs:decimal">
        <xs:attribute name="currency" type="xs:string" use="required"/>
      </xs:extension>
    </xs:simpleContent>
  </xs:complexType>
</xs:schema>"""


def fixtures():
    price = json.loads((BASE / "price-beta12/plan.json").read_bytes())
    quantity = json.loads((BASE / "xslt-beta12/plan.json").read_bytes())
    paths = json.loads((BASE / "path-latency/results.json").read_bytes())
    schemas = {"price.xsd": PRICE, "main.xsd": quantity["root"],
               "items.xsd": quantity["members"]["recursive"]}
    rows = []
    for case in price["cases"]:
        weight = {"valid": 60, "lexical": 2, "missingCurrency": 2, "child": 1}[case["id"]]
        rows.append(("price-" + case["id"], "price.xsd", case["xml"], case["expected"], weight))
    for steps, weight in ((3, 25), (4, 10)):
        xml, = {r["xml"] for r in paths["runs"] if r["steps"] == steps and r["enabled"]}
        root = ET.fromstring(xml)
        items = root.findall("./" + "bundle/" * (steps - 1) + "item")
        if len(list(root.iter())) != 18 or [n.text for n in items] != list(map(str, range(1, 15))):
            raise ValueError("Unexpected quantity tree")
        rows.append((f"depth-{steps}", "main.xsd", xml, "Valid", weight))
    for count in (17, 18, 128, 129, 4096, 65536):
        xml = "<quantity>" + "<item>123</item>" * count + "</quantity>"
        rows.append((f"width-{count}", "main.xsd", xml, "Valid", 0))
    return schemas, rows


def generate(folder):
    schemas, rows = fixtures()
    folder.mkdir(parents=True)
    digests = {}

    def write(name, text):
        data = text.encode("utf-8")
        ET.fromstring(data)
        (folder / name).write_bytes(data)
        digests[name] = hashlib.sha256(data).hexdigest()
        return len(data)

    for name, schema in schemas.items():
        write(name, schema)
    cases = []
    for name, schema, xml, expected, weight in rows:
        native = "Unsupported" if name.startswith("width-") and name != "width-17" else expected
        filename = name + ".xml"
        cases.append(dict(file=filename, schema=schema, bytes=write(filename, xml),
                          xsd=expected, nativeDefault="Unsupported" if name == "depth-4" else native,
                          nativeEnabled=native, percent=weight))
    if sum(c["percent"] for c in cases) != 100:
        raise ValueError("Unexpected mix")
    with (folder / "manifest.json").open("x", encoding="utf-8") as out:
        json.dump(dict(cases=cases, sha256=digests), out, indent=2)
        out.write("\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path)
    generate(parser.parse_args().folder)
