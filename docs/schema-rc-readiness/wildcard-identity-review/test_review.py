"""Check the investigation independently of the signed replay payload."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture(name, body):
    xml = f'<xs:schema xmlns:xs="{replay.XS[1:-1]}" xmlns:xsd="{replay.XS[1:-1]}">{body}</xs:schema>'
    return dict(id=name, rootUri="u", documents={"u": xml}, cases=[
        dict(id="negative", expected="invalid", instance="<a/>"),
        dict(id="positive", expected="valid", instance="<a><equiv/><equiv/></a>")])


class ReviewTests(unittest.TestCase):
    def setUp(self):
        self.request = [
            fixture(replay.WILD, '<xsd:anyAttribute namespace="ns_test1 ns_test2"/>'
                    '<xsd:attribute name="date" type="xsd:date"/>'),
            fixture(replay.ZONE, '<xs:element type="xs:dayTimeDuration"/>'
                    '<xs:element type="xs:dayTimeDuration" maxOccurs="unbounded"/>'
                    '<xs:key name="t"/><xs:keyref name="r"></xs:keyref>')]
        original = deepcopy(self.request)
        self.groups = list(replay.variants(self.request))
        self.assertEqual(original, self.request)

    def test_namespace_matrix(self):
        groups = [g for g in self.groups if g["id"].endswith(replay.WILD)]
        self.assertEqual(10, len(groups))
        for group in groups:
            style, size, has_global, _ = group["id"].split("/", 3)
            root = ET.fromstring(group["documents"]["u"])
            self.assertEqual(int(has_global), len(root.findall(replay.XS + "attribute")))
            tokens = root[0].get("namespace").split()
            self.assertEqual(int(size), len(tokens))
            self.assertEqual(style == "absolute", all(t.startswith("urn:") for t in tokens))
            second = next(c for c in group["cases"] if c["id"] == "second")
            self.assertEqual("valid" if size == "2" else "invalid", second["expected"])

    def test_identity_matrix(self):
        groups = [g for g in self.groups if g["id"].endswith(replay.ZONE)]
        self.assertEqual(27, len(groups))
        for group in groups:
            kind, constraint, occurs, _ = group["id"].split("/", 3)
            root = ET.fromstring(group["documents"]["u"])
            self.assertEqual("xs:" + kind, root[1].get("type"))
            self.assertEqual(occurs, root[1].get("maxOccurs"))
            self.assertEqual(constraint != "none", root.find(replay.XS + "key") is not None)
            self.assertEqual(constraint == "both", root.find(replay.XS + "keyref") is not None)
            equal = next(c for c in group["cases"] if c["id"] == "equal")
            self.assertEqual("invalid" if occurs == "1" else "valid", equal["expected"])

    def test_verifier(self):
        rows = []
        for g in self.groups:
            for c in g["cases"]:
                compile_status, result = replay.outcomes(g["id"], c)
                rows.append(dict(id=g["id"], caseId=c["id"], expected=c["expected"],
                                 scalarCompile=compile_status, nodeCompile=compile_status,
                                 scalarAssessment=result, nodeAssessment=result))
        replay.verify(self.groups, rows)
        for key in ("caseId", "scalarCompile", "nodeAssessment", "expected"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                replay.verify(self.groups, [dict(rows[0], **{key: "changed"}), *rows[1:]])
        with self.assertRaises(ValueError):
            replay.verify(self.groups, rows[:-1])

    def test_missing_occurrence(self):
        self.request[1]["documents"]["u"] = self.request[1]["documents"]["u"].replace("unbounded", "2")
        with self.assertRaisesRegex(ValueError, "occurrence inventory"):
            list(replay.variants(self.request))


if __name__ == "__main__":
    unittest.main()
