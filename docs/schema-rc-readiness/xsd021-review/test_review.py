"""Exercise the xsd021 diagnostics without the external replay payload."""
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture():
    uri = "https://example.test/xsd021.xsd"
    imports = ''.join(f'<import namespace="{n}" schemaLocation="{n}.xsd"/>' for n in ("bar", "zot"))
    children = ''.join(f'<element name="{n}"><complexType><anyAttribute namespace="bar"/>'
                       '</complexType></element>' for n in replay.BRANCHES)
    documents = {uri: f'<schema targetNamespace="foo">{imports}<element name="root">'
                 f'<complexType><choice maxOccurs="unbounded">{children}</choice></complexType></element></schema>'}
    for n in ("bar", "zot"):
        documents[replay.urljoin(uri, n + ".xsd")] = f'<schema targetNamespace="{n}"/>'
    return [dict(id=replay.TARGET, rootUri=uri, documents=documents, original=True,
                 cases=[dict(id=name, instance="<root/>", expected=status)
                        for name, status in (("n00", "invalid"), ("v00", "valid"))])]


class Review(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.source = fixture()
        cls.groups = list(replay.variants(cls.source))
        cls.rows = []
        for group in cls.groups:
            for index, case in enumerate(group["cases"]):
                compile_status, assessment = replay.outcomes(group["id"], index)
                cls.rows.append(dict(id=group["id"], caseId=case["id"], expected=case["expected"],
                                     scalarCompile=compile_status, nodeCompile=compile_status,
                                     scalarAssessment=assessment, nodeAssessment=assessment))

    def test_inventory(self):
        replay.validate_inputs(self.groups, self.source)
        self.assertEqual(self.source, fixture())
        self.assertEqual(2, sum(c["expected"] != "probe" for g in self.groups for c in g["cases"]))
        self.assertEqual(51 * 14, sum(r["scalarCompile"] == "Valid" for r in self.rows))
        replay.verify(self.groups, self.rows)

    def test_import_mapping(self):
        group = next(g for g in self.groups if g["id"].startswith("imports/bar/root-skipBar/"))
        doc = ET.fromstring(group["documents"][group["rootUri"]])
        self.assertEqual("foo", doc.get("targetNamespace"))
        self.assertEqual("urn:bar", doc.find(".//anyAttribute").get("namespace"))
        case = next(c for c in group["cases"] if c["id"] == "bar")
        self.assertEqual("2", ET.fromstring(case["instance"]).get("{urn:bar}b"))
        self.assertEqual(2, len(group["documents"]))

    def test_missing_import(self):
        groups = replay.deepcopy(self.groups)
        del groups[1]["documents"]["https://example.test/bar.xsd"]
        with self.assertRaisesRegex(ValueError, "catalog closure"):
            replay.validate_inputs(groups, self.source)

    def test_detect_drift(self):
        for key in ("caseId", "scalarCompile", "nodeAssessment"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                replay.verify(self.groups, [dict(self.rows[0], **{key: "changed"}), *self.rows[1:]])
        with self.assertRaisesRegex(ValueError, "row inventory"):
            replay.verify(self.groups, self.rows[:-1])


if __name__ == "__main__":
    unittest.main()
