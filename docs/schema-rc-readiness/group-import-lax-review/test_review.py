"""Exercise the control generator and result checks without external files."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture(name, schema, positive, negative):
    return dict(id=name, rootUri="u", documents={"u": schema}, cases=[
        dict(id=name + "/Positive", instance=positive, expected="valid"),
        dict(id=name + "/Negative", instance=negative, expected="invalid")])


def request():
    start = '<xsd:schema xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:test="targetNS0">'
    group = fixture(replay.GROUP, start +
                    '<xsd:import namespace="targetNS0" schemaLocation="targetNS00101m1.xsd"/>'
                    '<xsd:complexType name="A"><xsd:group ref="test:G1"/></xsd:complexType>'
                    '<xsd:element name="a" type="A" /></xsd:schema>',
                    '<test:a xmlns:test="targetNS1"><date>2000-02-29</date></test:a>', "<a/>")
    group["documents"]["dep"] = (start + '<xsd:group name="G1"><xsd:choice>'
                                 '<xsd:element name="c" type="xsd:int"/>'
                                 '<xsd:element name="date" type="xsd:date"/>'
                                 '</xsd:choice></xsd:group><xsd:complexType name="A"></xsd:complexType></xsd:schema>')
    wild = fixture(replay.WILD, start + '<xsd:element name="a"><xsd:complexType><xsd:sequence>'
                   '<xsd:any namespace="##any" processContents="lax"/>'
                   '</xsd:sequence></xsd:complexType></xsd:element></xsd:schema>',
                   '<test:a xmlns:test="psContents"><test:date>2000-02-29</test:date></test:a>',
                   '<test:a xmlns:test="psContents"><test:date>2000-02-29</date></test:a>')
    return [group, wild]


class Controls(unittest.TestCase):
    def setUp(self):
        source = request()
        self.trials = list(replay.variants(source))
        self.assertEqual(source, request())

    def test_inventory(self):
        replay.validate_inputs(self.trials)
        self.assertEqual(36, len(self.trials))
        self.assertEqual(372, sum(len(g["cases"]) for g in self.trials))
        for g in self.trials:
            if g["id"].endswith(replay.GROUP):
                mode, owner, form, _ = g["id"].split("/", 3)
                self.assertEqual(2 if mode in ("full", "minimal") else 1, len(g["documents"]))
                self.assertEqual(owner == "named", '<xsd:complexType name="A">' in g["documents"]["u"])
                child = ET.fromstring(g["cases"][0]["instance"])[0]
                self.assertEqual("{targetNS1}date" if form == "qualified" else "date", child.tag)

    def test_malformed_instance_scope(self):
        for index in (0, -1):
            trials = deepcopy(self.trials)
            trials[index]["cases"][1]["instance"] = "<a><b></a>" if index == 0 else "<a/>"
            with self.assertRaises(ValueError):
                replay.validate_inputs(trials)

    def test_expected_boundaries(self):
        case = dict(id="attribute", expected="valid")
        self.assertEqual(("Valid", "Unsupported"), replay.outcomes("root/skip/" + replay.WILD, case))
        self.assertEqual(("Valid", "Valid"), replay.outcomes("nested/implicit/" + replay.WILD, case))
        self.assertEqual(("Unsupported", None), replay.outcomes("root/explicit/" + replay.WILD, case))

    def test_detect_drift(self):
        rows = []
        for g in self.trials:
            for case in g["cases"]:
                status, result = replay.outcomes(g["id"], case)
                rows.append(dict(id=g["id"], caseId=case["id"], expected=case["expected"],
                                 scalarCompile=status, nodeCompile=status,
                                 scalarAssessment=result, nodeAssessment=result))
        replay.verify(self.trials, rows)
        for key in ("caseId", "scalarCompile", "nodeAssessment", "expected"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                replay.verify(self.trials, [dict(rows[0], **{key: "changed"}), *rows[1:]])
        with self.assertRaises(ValueError):
            replay.verify(self.trials, rows[:-1])


if __name__ == "__main__":
    unittest.main()
