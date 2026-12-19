"""Check the frozen attribute group transformations and result checks."""
from copy import deepcopy
import unittest
from xml.dom import minidom

import replay


def fixture(name):
    entry = f"""<xsd:schema xmlns:xsd="{replay.XS}" xmlns:x="http://xsdtesting"
        targetNamespace="http://xsdtesting" elementFormDefault="qualified">
        <xsd:redefine schemaLocation="dep"><xsd:attributeGroup name="car">
        <xsd:attributeGroup ref="x:car"/></xsd:attributeGroup></xsd:redefine>
        <xsd:element name="doc"><xsd:complexType><xsd:choice><xsd:element name="elem"/>
        </xsd:choice></xsd:complexType></xsd:element></xsd:schema>"""
    dep = f"""<xsd:schema xmlns:xsd="{replay.XS}"><xsd:attributeGroup name="car">
        <xsd:attribute name="att" type="xsd:int" fixed="37"/></xsd:attributeGroup></xsd:schema>"""
    invalid = name.endswith("035")
    key = replay.PREFIX + name
    case = dict(id=key + "/" + name + (".i" if invalid else ".v"),
                instance="<doc/>", expected="invalid" if invalid else "valid")
    return dict(id=key, rootUri="u", documents={"u": entry, "dep": dep}, cases=[case])


class AttributeReviewTests(unittest.TestCase):
    def setUp(self):
        self.groups = [fixture("attgD035"), fixture("attgD036")]
        self.trials = list(replay.variants(self.groups))

    def test_inventory_and_originals(self):
        self.assertEqual(len(self.trials), 48)
        for group in self.groups:
            trial, = [g for g in self.trials if g["id"] == "original/fixed/choice/" + group["id"]]
            self.assertEqual(group["documents"], trial["documents"])
            self.assertEqual(group["cases"][0], trial["cases"][0])
            self.assertEqual(len(group["cases"]), 1)

    def test_transforms(self):
        for trial in self.trials:
            mode, constraint, compositor, _, _ = trial["id"].split("/")
            docs = trial["documents"]
            with self.subTest(trial=trial["id"]), minidom.parseString(docs["u"]) as doc:
                self.assertEqual(len(doc.getElementsByTagNameNS(replay.XS, compositor)), 1)
                self.assertEqual("dep" in docs, mode != "local")
                self.assertEqual('fixed="37"' in docs.get("dep", docs["u"]), constraint == "fixed")
                self.assertEqual('ref="x:extra"' in docs["u"], mode == "extended")
                self.assertEqual("targetNamespace" in docs.get("dep", ""), mode in ("namespace", "same"))
                self.assertEqual("elementFormDefault" in docs.get("dep", ""), mode == "same")

    def test_absence_and_qualification(self):
        for trial in self.trials:
            if trial["id"].startswith("local/fixed/sequence/"):
                outcomes = {c["id"].split("/")[-1]: replay.outcomes(trial["id"], c)[1] for c in trial["cases"]}
                self.assertEqual(outcomes["omitted"], "Unsupported")
                self.assertEqual(outcomes["qualified"], "Unsupported")
                self.assertEqual(outcomes["both"], "Invalid")
                self.assertEqual(outcomes["different"], "Invalid")
                self.assertEqual(outcomes["equivalent"], "Valid")

    def test_missing_constraint(self):
        groups = deepcopy(self.groups)
        groups[0]["documents"]["dep"] = groups[0]["documents"]["dep"].replace(' fixed="37"', "")
        with self.assertRaises(ValueError):
            list(replay.variants(groups))

    def test_result_drift(self):
        rows = []
        for trial in self.trials:
            for case in trial["cases"]:
                row = dict(id=trial["id"], caseId=case["id"], expected=case["expected"])
                for session in ("scalar", "node"):
                    row[session + "Compile"], row[session + "Assessment"] = replay.outcomes(trial["id"], case)
                rows.append(row)
        replay.verify(self.trials, rows)
        with self.assertRaises(ValueError):
            replay.verify(self.trials, rows[:-1])
        for change in ({"caseId": "unexpected"}, {"scalarCompile": "Valid"}, {"nodeAssessment": "Valid"}):
            with self.subTest(change=change), self.assertRaises(ValueError):
                replay.verify(self.trials, [dict(rows[0], **change), *rows[1:]])


if __name__ == "__main__":
    unittest.main()
