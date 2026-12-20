"""Check wild064 controls without requiring the signed payload."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


class WildcardReview(unittest.TestCase):
    def setUp(self):
        schema = f"""<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:complexType name="zing"><xs:sequence>
            {replay.FIRST}{replay.SECOND}{replay.ANY}
          </xs:sequence></xs:complexType>
          {replay.ROOT}{replay.HEAD}{replay.MEMBER}
        </xs:schema>"""
        cases = [dict(id=label, instance="<doc></doc>", expected=label) for label in ("valid", "invalid")]
        self.source = [dict(id=replay.TARGET, rootUri="u", documents={"u": schema}, cases=cases, original=True)]
        original = deepcopy(self.source)
        self.groups = list(replay.variants(self.source))
        self.assertEqual(original, self.source)

    def test_inventory(self):
        replay.validate_inputs(self.groups, self.source)
        self.assertEqual(814, sum(len(group["cases"]) for group in self.groups))
        self.assertEqual(2, sum(c["expected"] != "probe" for g in self.groups for c in g["cases"]))
        original, = [g for g in self.groups if g["original"]]
        original["documents"]["u"] += " "
        with self.assertRaises(ValueError):
            replay.validate_inputs(self.groups, self.source)

    def test_particle_and_global_scope(self):
        for group in self.groups:
            owner, model, globals_, _ = group["id"].split("/", 3)
            schema = ET.fromstring(group["documents"]["u"])
            sequence = schema.find(".//{*}sequence")
            count = 1 if model.startswith("single-") else 2 if model == "closed" else 3
            self.assertEqual(count, len(sequence))
            self.assertEqual(model not in ("closed", "explicit"), sequence.find("{*}any") is not None)
            self.assertEqual(owner == "named", schema.find("{*}complexType") is not None)
            self.assertEqual(owner == "qualified", "targetNamespace" in schema.attrib)
            head = schema.find("{*}element[@name='e']")
            self.assertEqual(globals_ == "none", head is None)
            if head is not None:
                self.assertEqual("xs:integer" if globals_ == "equal" else "xs:decimal", head.get("type"))
            member = schema.find("{*}element[@name='g']")
            self.assertEqual(globals_ in ("none", "head"), member is None)
            if member is not None:
                self.assertEqual(globals_ != "independent", "substitutionGroup" in member.attrib)

    def test_direct_and_wildcard_values(self):
        self.assertEqual(("Valid", "Invalid"), replay.outcomes("named/closed/original/x", {"id": "global-g-128"}))
        self.assertEqual(("Valid", "Valid"), replay.outcomes("qualified/single-any/none/x", {"id": "overflow"}))
        self.assertEqual(("Unsupported", None), replay.outcomes("named/local/original/x", {"id": "member"}))

    def test_reject_drift(self):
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
