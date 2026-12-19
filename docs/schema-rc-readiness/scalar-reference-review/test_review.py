"""Test the scalar identity controls independently of the frozen replay directory."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture(name):
    decimal = name == replay.DECIMAL
    prefix = "xs" if decimal else "xsd"
    if decimal:
        content = ('<xs:choice maxOccurs="unbounded"><xs:element name="key" type="xs:decimal"/>'
                   '<xs:element name="ref" type="xs:decimal"/></xs:choice>')
        extra = ""
        key, ref = "tn:key", "tn:ref"
    else:
        content = ('<xsd:sequence><xsd:element ref="uid" maxOccurs="unbounded"/>'
                   '<xsd:element name="kid" type="xsd:string" maxOccurs="unbounded"/></xsd:sequence>')
        extra = '<xsd:element name="uid" type="xsd:string"/>'
        key, ref = "kid", "uid"
    schema = f"""<{prefix}:schema xmlns:{prefix}="http://www.w3.org/2001/XMLSchema" xmlns:tn="foo">
        <{prefix}:element name="root"><{prefix}:complexType>{content}</{prefix}:complexType>
        <{prefix}:key name="k"><{prefix}:selector xpath=".//{key}"/><{prefix}:field xpath="."/></{prefix}:key>
        <{prefix}:keyref id="foo123" name="r" refer="k">
        <{prefix}:selector xpath=".//{ref}"/><{prefix}:field xpath="."/></{prefix}:keyref>
        </{prefix}:element>{extra}</{prefix}:schema>"""
    cases = [dict(id="negative", expected="invalid", instance="<root/>")]
    if decimal:
        cases.append(dict(id="positive", expected="valid", instance="<root/>"))
    return dict(id=name, rootUri="u", documents={"u": schema}, cases=cases)


class ScalarReview(unittest.TestCase):
    def setUp(self):
        self.source = [fixture(replay.DECIMAL), fixture(replay.STRING)]
        original = deepcopy(self.source)
        self.groups = list(replay.variants(self.source))
        self.assertEqual(self.source, original)

    def test_inventory(self):
        replay.validate_inputs(self.groups, self.source)
        self.assertEqual(554, sum(len(g["cases"]) for g in self.groups))
        original = next(g for g in self.groups if g["id"] == "unbounded/both/desc/" + replay.DECIMAL)
        original["documents"]["u"] += " "
        with self.assertRaises(ValueError):
            replay.validate_inputs(self.groups, self.source)

    def test_constraints(self):
        for group in self.groups:
            schema = ET.fromstring(group["documents"]["u"])
            parts = group["id"].split("/")
            key = schema.find(".//{*}key")
            ref = schema.find(".//{*}keyref")
            self.assertEqual("none" not in parts, key is not None)
            self.assertEqual("both" in parts or "no-id" in parts, ref is not None)
            if ref is not None and group["id"].endswith(replay.STRING):
                self.assertEqual("both" in parts, "id" in ref.attrib)
            for step in schema.findall(".//{*}selector"):
                self.assertEqual("direct" not in parts, step.get("xpath").startswith(".//"))

    def test_expected_values(self):
        for group in self.groups:
            cases = {c["id"]: c["expected"] for c in group["cases"]}
            if group["id"].startswith("union/"):
                self.assertEqual("invalid", cases["signed-zero"])
                self.assertEqual("valid", cases["scale"])
            elif group["id"].endswith(replay.DECIMAL):
                self.assertEqual("invalid", cases["bad-number"])
                self.assertEqual("invalid" if group["id"].startswith("1/") else "valid", cases["forward"])
            else:
                self.assertEqual("valid", cases["repeat"])
                self.assertEqual("invalid", cases["order"])
                self.assertEqual("invalid" if "/both/" in group["id"] or "/no-id/" in group["id"]
                                 else "valid", cases["numeric"])

    def test_detect_drift(self):
        rows = []
        for g in self.groups:
            for case in g["cases"]:
                status, result = replay.outcomes(g["id"], case)
                rows.append(dict(id=g["id"], caseId=case["id"], expected=case["expected"],
                                 scalarCompile=status, nodeCompile=status,
                                 scalarAssessment=result, nodeAssessment=result))
        replay.verify(self.groups, rows)
        for key in ("caseId", "scalarCompile", "nodeAssessment", "expected"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                replay.verify(self.groups, [dict(rows[0], **{key: "changed"}), *rows[1:]])
        with self.assertRaises(ValueError):
            replay.verify(self.groups, rows[:-1])


if __name__ == "__main__":
    unittest.main()
