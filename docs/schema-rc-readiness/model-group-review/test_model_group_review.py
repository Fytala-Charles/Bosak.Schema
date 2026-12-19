"""Regression checks for the model group diagnostic."""
from copy import deepcopy
import unittest
from xml.dom import minidom

import replay

SCHEMA = f"""<xsd:schema xmlns:xsd="{replay.XS}" xmlns:t="urn:test">
<xsd:group name="G"><xsd:choice><xsd:element name="a"/><xsd:element name="b"/></xsd:choice></xsd:group>
<xsd:element name="doc"><xsd:complexType><xsd:group ref="t:G" minOccurs="2" maxOccurs="4"/>
</xsd:complexType></xsd:element></xsd:schema>"""


class GroupReviewTests(unittest.TestCase):
    def test_inline_keeps_reference_bounds(self):
        with minidom.parseString(replay.transform(SCHEMA, "inline")) as doc:
            self.assertFalse(doc.getElementsByTagNameNS(replay.XS, "group"))
            choice, = doc.getElementsByTagNameNS(replay.XS, "choice")
            self.assertEqual(("2", "4"), (choice.getAttribute("minOccurs"), choice.getAttribute("maxOccurs")))

    def test_unused_preserves_definition(self):
        with minidom.parseString(replay.transform(SCHEMA, "unused")) as doc:
            group, = doc.getElementsByTagNameNS(replay.XS, "group")
            self.assertEqual("G", group.getAttribute("name"))
            self.assertEqual(2, len(doc.getElementsByTagNameNS(replay.XS, "choice")))

    def test_single_typed_changes_only_members_and_occurrence(self):
        with minidom.parseString(replay.transform(SCHEMA, "single-typed")) as doc:
            choice, = doc.getElementsByTagNameNS(replay.XS, "choice")
            self.assertFalse(choice.hasAttributes())
            self.assertEqual(["", "xsd:string", "xsd:string"],
                             [n.getAttribute("type") for n in doc.getElementsByTagNameNS(replay.XS, "element")])

    def test_variants_keep_original_and_adjust_single_expectation(self):
        group = dict(id="sample/particlesEc033", rootUri="u", documents={"u": SCHEMA},
                     cases=[dict(id="case", expected="valid")])
        original = deepcopy(group)
        variants = list(replay.variants([group]))
        self.assertEqual(original, group)
        self.assertEqual(SCHEMA, variants[0]["documents"]["u"])
        self.assertEqual(["valid"] * 4 + ["invalid"] * 2, [v["cases"][0]["expected"] for v in variants])

    def test_mismatched_reference_fails(self):
        with self.assertRaises(ValueError):
            replay.transform(SCHEMA.replace("t:G", "t:H"), "inline")

    def test_result_drift_fails(self):
        cases = [dict(id=str(n), expected="valid") for n in range(38)]
        group = dict(id="original/sample/particlesEc033", cases=cases)
        rows = [dict(id=group["id"], caseId=case["id"], expected="valid",
                     scalarCompile="Unsupported", nodeCompile="Unsupported",
                     scalarAssessment=None, nodeAssessment=None) for case in cases]
        replay.verify([group], rows)
        with self.assertRaises(ValueError):
            replay.verify([group], rows[:-1])
        for change in ({"caseId": "unexpected"}, {"scalarCompile": "Valid"}, {"nodeAssessment": "Valid"}):
            with self.subTest(change=change), self.assertRaises(ValueError):
                replay.verify([group], [dict(rows[0], **change), *rows[1:]])


if __name__ == "__main__":
    unittest.main()
