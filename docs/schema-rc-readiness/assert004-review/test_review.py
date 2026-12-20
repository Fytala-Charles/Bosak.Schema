"""Test assertion controls independently of the signed replay directory."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


class AssertionReview(unittest.TestCase):
    def setUp(self):
        schema = f"""<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="outer"><xs:complexType>
            <xs:sequence maxOccurs="unbounded"><xs:element ref="inner"/></xs:sequence>
            <xs:assert test="{replay.PARITY}" saxon:message="even" xmlns:saxon="http://saxon.sf.net/"/>
          </xs:complexType></xs:element>
          <xs:element name="inner"><xs:complexType>
            <xs:attribute name="x" use="required"/><xs:attribute name="y" use="optional"/>
            {replay.DESCENDANTS}
          </xs:complexType></xs:element>
        </xs:schema>"""
        cases = [dict(id=label, instance="<outer/>", expected=label) for label in ("valid", "invalid")]
        self.source = [dict(id=replay.TARGET, rootUri="u", documents={"u": schema}, cases=cases, original=True)]
        original = deepcopy(self.source)
        self.groups = list(replay.variants(self.source))
        self.assertEqual(original, self.source)

    def test_inventory(self):
        replay.validate_inputs(self.groups, self.source)
        self.assertEqual(1200, sum(len(group["cases"]) for group in self.groups))
        self.assertEqual(2, sum(c["expected"] != "probe" for g in self.groups for c in g["cases"]))
        original, = [g for g in self.groups if g["original"]]
        original["documents"]["u"] += " "
        with self.assertRaises(ValueError):
            replay.validate_inputs(self.groups, self.source)

    def test_dimensions(self):
        for group in self.groups:
            repeat, types, inner, outer, _ = group["id"].split("/", 4)
            schema = ET.fromstring(group["documents"]["u"])
            sequence = schema.find(".//{*}sequence")
            self.assertEqual(repeat == "group", sequence.get("maxOccurs") == "unbounded")
            self.assertEqual(repeat == "reference", sequence[0].get("maxOccurs") == "unbounded")
            for attr in schema.findall(".//{*}attribute"):
                self.assertEqual(types == "string", attr.get("type") == "xs:string")
            assertion = schema[0].find(".//{*}assert")
            self.assertEqual(inner == "count", schema[1].find(".//{*}assert") is not None)
            self.assertEqual(outer == "none", assertion is None)
            if assertion is not None:
                self.assertEqual(outer == "message", "{http://saxon.sf.net/}message" in assertion.attrib)
                self.assertEqual(outer == "eq", " eq " in assertion.get("test"))
                self.assertEqual(outer == "wrong-name", "count(other)" in assertion.get("test"))

    def test_owner_boundaries(self):
        probes = dict(replay.probes())
        for label, counts in (("four-each", [4, 4]), ("five-first", [5, 0]), ("five-last", [0, 5]),
                              ("sixteen", [16, 0]), ("seventeen", [16, 1])):
            self.assertEqual(counts, [len(owner.findall(".//b")) for owner in ET.fromstring(probes[label])])
        for condition, expected in (("count", "Invalid"), ("none", "Valid")):
            group = f"group/implicit/{condition}/none/{replay.TARGET}"
            self.assertEqual(("Valid", expected), replay.outcomes(group, {"id": "five-last"}))
            self.assertEqual(("Valid", "Unsupported"), replay.outcomes(group, {"id": "four"}))
            self.assertEqual(("Valid", "Valid"), replay.outcomes(group, {"id": "four-each"}))

    def test_drift(self):
        rows = []
        for g in self.groups:
            for case in g["cases"]:
                status, result = replay.outcomes(g["id"], case)
                rows.append(dict(id=g["id"], caseId=case["id"], expected=case["expected"],
                                 scalarCompile=status, nodeCompile=status,
                                 scalarAssessment=result, nodeAssessment=result))
        replay.verify(self.groups, rows)
        for key in ("id", "caseId", "expected", "scalarCompile", "nodeAssessment", "error"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                replay.verify(self.groups, [dict(rows[0], **{key: "changed"}), *rows[1:]])
        with self.assertRaises(ValueError):
            replay.verify(self.groups, rows[:-1])


if __name__ == "__main__":
    unittest.main()
