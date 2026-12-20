"""Check the inventory guards and diagnostic transformations without external artifacts."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture():
    groups = []
    rows = []
    for i in range(196):
        name = "g" + str(min(i, 177))
        if i < 178:
            groups.append(dict(id=name, cases=[]))
        expected = "valid" if i < 145 else "invalid"
        case = dict(id=str(i), expected=expected)
        groups[-1]["cases"].append(case)
        status = "Unsupported" if i < 68 else "Valid"
        assessment = None if i < 68 else expected.capitalize()
        rows.append(dict(id=name, caseId=str(i), expected=expected,
                         scalarCompile=status, nodeCompile=status,
                         scalarAssessment=assessment, nodeAssessment=assessment))
    return groups, rows


def sample(key, xml):
    return dict(id="sample/" + key, rootUri="entry", documents={"entry": xml}, original=True,
                cases=[dict(id="original", expected="valid", instance="<foo/>")])


class ReviewTests(unittest.TestCase):
    def test_inventory(self):
        groups, rows = fixture()
        self.assertEqual(68, len(replay.remaining(groups, rows)))
        with self.assertRaisesRegex(ValueError, "row inventory"):
            replay.remaining(groups, rows[:-1])

    def test_case_identity_and_parity(self):
        groups, rows = fixture()
        for key in ("id", "caseId", "expected", "nodeCompile", "nodeAssessment", "error"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                replay.remaining(groups, [dict(rows[0], **{key: "changed"}), *rows[1:]])

    def test_wrong_verdict_with_unchanged_totals(self):
        groups, rows = fixture()
        for session in ("scalar", "node"):
            rows[68][session + "Assessment"] = "Invalid"
            rows[-1][session + "Assessment"] = "Valid"
        with self.assertRaisesRegex(ValueError, "wrong verdict"):
            replay.remaining(groups, rows)

    def test_wildcard_reference(self):
        group = sample("wildG021", f"""<s:schema xmlns:s="{replay.XS}" targetNamespace="urn:owner">
          <s:element name="foo"><s:complexType><s:sequence>
            <s:any namespace="##targetNamespace"/>
          </s:sequence></s:complexType></s:element><s:element name="bar"/>
        </s:schema>""")
        before = deepcopy(group)
        variants = list(replay.controls([group]))
        self.assertEqual(before, group)
        self.assertEqual(7, len(variants))
        self.assertEqual(group["documents"], variants[0]["documents"])
        self.assertTrue(all(len(g["cases"]) == 9 and all(c["expected"] == "probe" for c in g["cases"])
                            for g in variants))
        ref = ET.fromstring(variants[-1]["documents"]["entry"]).find(".//{*}sequence/{*}element")
        self.assertEqual("t:bar", ref.get("ref"))
        self.assertIn('xmlns:t="urn:owner"', variants[-1]["documents"]["entry"])

    def test_attribute_controls_preserve_declared_types(self):
        group = sample("attF003", f"""<s:schema xmlns:s="{replay.XS}">
          <s:attribute name="a"/><s:attribute name="b" type="s:int"/>
          <s:attribute name="c"><s:simpleType/></s:attribute>
        </s:schema>""")
        before = deepcopy(group)
        variants = list(replay.controls([group]))
        self.assertEqual(before, group)
        for g, kind in zip(variants, ("string", "anySimpleType"), strict=True):
            doc = ET.fromstring(g["documents"]["entry"])
            self.assertEqual(["s:" + kind, "s:int", None], [child.get("type") for child in doc])


if __name__ == "__main__":
    unittest.main()
