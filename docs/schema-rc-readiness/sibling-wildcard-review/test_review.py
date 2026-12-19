"""Check the sibling wildcard transformations without the external payload."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture(name):
    ordered = name == replay.SEQUENCE
    particle = "sequence" if ordered else "all"
    minimum = "" if ordered else ' minOccurs="0"'
    schema = f"""<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
      <xs:element name="root" type="t"/>
      <xs:complexType name="t"><xs:{particle}>
        <xs:element ref="a"{minimum}/>
        <xs:element name="b" type="xs:string"{minimum}/>
        <xs:element name="c" type="xs:string"{minimum}/>
        <xs:any notQName="##definedSibling" processContents="skip"{minimum} maxOccurs="unbounded"/>
      </xs:{particle}></xs:complexType>
      <xs:element name="a" type="xs:string"/>
      <xs:element name="A" substitutionGroup="a"/>
    </xs:schema>"""
    return dict(id=name, rootUri="u", documents={"u": schema}, cases=[
        dict(id="positive", instance="<root><A/><b/><c/><d/><e/></root>", expected="valid"),
        dict(id="negative", instance="<root><a/><a/></root>", expected="invalid")])


class ReviewTests(unittest.TestCase):
    def setUp(self):
        source = [fixture(replay.SEQUENCE), fixture(replay.ALL)]
        original = deepcopy(source)
        self.groups = list(replay.variants(source))
        self.assertEqual(source, original)
        for group in original:
            trial, = [g for g in self.groups if g["id"] == "original/member/" + group["id"]]
            self.assertEqual(group["documents"], trial["documents"])
            self.assertEqual(group["cases"], trial["cases"][:2])

    def test_shapes(self):
        replay.validate_inputs(self.groups)
        for group in self.groups:
            mode, head, name = group["id"].split("/", 2)
            schema = ET.fromstring(group["documents"]["u"])
            self.assertEqual(head == "member", schema.find(".//*[@substitutionGroup]") is not None)
            self.assertEqual(head != "local", schema.find(".//*[@ref]") is not None)
            wildcard = schema.find(".//{*}any")
            if mode == "closed":
                self.assertIsNone(wildcard)
                continue
            self.assertIsNotNone(wildcard)
            if mode == "bounded":
                self.assertEqual("2", wildcard.get("maxOccurs"))
            if mode == "explicit":
                self.assertEqual(head == "member", "A" in wildcard.get("notQName").split())
            if mode == "disjoint":
                self.assertEqual("urn:other", wildcard.get("namespace"))
            if mode == "interleave":
                self.assertIsNotNone(schema.find(".//{*}openContent/{*}any"))

    def test_position_and_cardinality(self):
        for ordered in (True, False):
            for mode in replay.MODES:
                expected = {key: ok for key, _, ok in replay.probes(ordered, mode, "member")}
                self.assertFalse(expected["repeat-A"])
                self.assertFalse(expected["repeat-b"])
                self.assertEqual(mode != "closed", expected["foreign"])
                self.assertEqual(not ordered, expected["empty"])
                self.assertEqual(mode in ("original", "explicit", "interleave"), expected["three"])
                if ordered:
                    self.assertEqual(mode == "interleave", expected["early"])
                    self.assertEqual(mode in ("closed", "interleave"), expected["prefix"])

    def test_missing_source_fragment(self):
        with self.assertRaises(ValueError):
            replay.schema_variant("<xs:schema/>", "bounded", "member", True)

    def test_verifier(self):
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
