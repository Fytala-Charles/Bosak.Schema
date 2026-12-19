"""Check the nested choice diagnostic controls and result verifier."""
from copy import deepcopy
import unittest
from xml.dom import minidom

import replay


def fixture():
    schema = f"""<xsd:schema xmlns:xsd="{replay.XS}" xmlns="particles" targetNamespace="particles">
        <xsd:group name="G1"><xsd:choice>
          <xsd:choice><xsd:element name="date" type="xsd:date"/>
            <xsd:element name="marked" type="xsd:boolean"/></xsd:choice>
          <xsd:choice><xsd:element name="num" type="xsd:int"/></xsd:choice>
        </xsd:choice></xsd:group>
        <xsd:element name="a"><xsd:complexType><xsd:group ref="G1"/></xsd:complexType></xsd:element>
        </xsd:schema>"""
    cases = []
    for key, content, expected in (("Positive", "<date>2002-04-25</date>", "valid"),
                                   ("Negative", "<marked>true</marked><num>123</num>", "invalid")):
        xml = f'<test:a xmlns:test="particles">{content}</test:a>'
        cases.append(dict(id=replay.TARGET + "/" + key, instance=xml, expected=expected))
    return dict(id=replay.TARGET, rootUri="u", documents={"u": schema}, cases=cases)


class NestedReviewTests(unittest.TestCase):
    def setUp(self):
        self.group = fixture()
        self.by_id = {g["id"]: g for g in replay.variants([self.group])}

    def test_inventory_and_original(self):
        self.assertEqual(16, len(self.by_id))
        self.assertEqual(fixture(), self.group)
        first = self.by_id["named/nested/relative/typed"]
        self.assertEqual(self.group["documents"], first["documents"])
        self.assertEqual(self.group["cases"], first["cases"][:2])

    def test_independent_shapes_and_types(self):
        for name, group in self.by_id.items():
            placement, shape, namespace, types = name.split("/")
            with self.subTest(name=name), minidom.parseString(group["documents"]["u"]) as doc:
                self.assertEqual(2 if placement == "named" else 0, len(doc.getElementsByTagNameNS(replay.XS, "group")))
                choices = doc.getElementsByTagNameNS(replay.XS, "choice")
                self.assertEqual(1 if shape == "flat" else 3, len(choices))
                leaves = choices[0].getElementsByTagNameNS(replay.XS, "element")
                self.assertEqual(["date", "marked", "num"], [e.getAttribute("name") for e in leaves])
                expected = ["xsd:string"] * 3 if types == "strings" else ["xsd:date", "xsd:boolean", "xsd:int"]
                self.assertEqual(expected, [e.getAttribute("type") for e in leaves])
                uri = "particles" if namespace == "relative" else "urn:particles"
                self.assertEqual(uri, doc.documentElement.getAttribute("targetNamespace"))
                self.assertEqual(uri, doc.documentElement.getAttribute("xmlns"))
                for case in group["cases"]:
                    with minidom.parseString(case["instance"]) as xml:
                        self.assertEqual(uri, xml.documentElement.namespaceURI)

    def test_string_controls_change_only_lexical_expectations(self):
        typed = self.by_id["inline/flat/relative/typed"]["cases"]
        strings = self.by_id["inline/flat/relative/strings"]["cases"]
        self.assertEqual(["bad-date", "bad-boolean", "overflow"],
                         [a["id"].split("/")[-1] for a, b in zip(typed, strings, strict=True) if a != b])

    def test_reference_mismatch(self):
        bad = deepcopy(self.group)
        bad["documents"]["u"] = bad["documents"]["u"].replace('ref="G1"', 'ref="G2"')
        with self.assertRaises(ValueError):
            list(replay.variants([bad]))

    def test_missing_and_changed_results(self):
        trials = list(self.by_id.values())
        rows = []
        for trial in trials:
            admitted = trial["id"].startswith("inline/flat/")
            for case in trial["cases"]:
                row = dict(id=trial["id"], caseId=case["id"], expected=case["expected"])
                for session in ("scalar", "node"):
                    row[session + "Compile"] = "Valid" if admitted else "Unsupported"
                    row[session + "Assessment"] = case["expected"].capitalize() if admitted else None
                rows.append(row)
        replay.verify(trials, rows)
        with self.assertRaises(ValueError):
            replay.verify(trials, rows[:-1])
        for change in ({"caseId": "unexpected"}, {"scalarCompile": "Valid"}, {"nodeAssessment": "Valid"}):
            with self.subTest(change=change), self.assertRaises(ValueError):
                replay.verify(trials, [dict(rows[0], **change), *rows[1:]])


if __name__ == "__main__":
    unittest.main()
