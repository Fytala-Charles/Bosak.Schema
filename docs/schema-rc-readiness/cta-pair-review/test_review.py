"""Exercise CTA control generation without loading the signed replay directory."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture(name):
    if name == replay.NUMERIC:
        ns = f'xmlns:c2="{replay.NS}" targetNamespace="{replay.NS}" attributeFormDefault="qualified"'
        body = """
        <xs:complexType name="t">
          <xs:sequence><xs:element name="e" type="xs:decimal" maxOccurs="unbounded"/></xs:sequence>
          <xs:attribute name="min"><xs:simpleType/></xs:attribute>
        </xs:complexType>
        <xs:complexType name="treq"><xs:sequence>
          <xs:element name="e" type="xs:decimal" maxOccurs="unbounded"/>
        </xs:sequence></xs:complexType>
        <xs:element name="message" type="c2:t"><xs:alternative type="c2:treq" test="@c2:min=1"/></xs:element>
        <xs:element name="messages"><xs:complexType><xs:sequence>
          <xs:element ref="c2:message" maxOccurs="unbounded"/>
        </xs:sequence></xs:complexType></xs:element>"""
    else:
        ns = 'xmlns="abc" targetNamespace="abc" xpathDefaultNamespace="abc"'
        body = """
        <xs:element name="top"/>
        <xs:element name="a" type="aType">
          <xs:alternative type="aType_t" test="@switch='t'"/>
          <xs:alternative type="aType_f" test="@switch='f'"/>
        </xs:element>
        <xs:complexType name="aType"><xs:attribute name="switch"/><xs:attribute name="r"/></xs:complexType>
        <xs:complexType name="aType_t"><xs:complexContent><xs:restriction base="aType">
          <xs:attribute name="switch"/>
        </xs:restriction></xs:complexContent></xs:complexType>
        <xs:complexType name="aType_f"><xs:complexContent><xs:restriction base="aType">
          <xs:attribute name="switch"/><xs:attribute name="r" use="prohibited"/>
        </xs:restriction></xs:complexContent></xs:complexType>"""
    schema = f'<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema" {ns}>{body}</xs:schema>'
    cases = [dict(id=name + "/" + label, expected=label, instance="<root/>") for label in ("valid", "invalid")]
    return dict(id=name, rootUri="u", documents={"u": schema}, cases=cases, original=True)


class PairReview(unittest.TestCase):
    def setUp(self):
        self.source = [fixture(name) for name in replay.ORIGINAL]
        saved = deepcopy(self.source)
        self.groups = list(replay.variants(self.source))
        self.assertEqual(saved, self.source)

    def test_inventory(self):
        replay.validate_inputs(self.groups, self.source)
        self.assertEqual(2520, sum(len(g["cases"]) for g in self.groups))
        self.assertEqual(4, sum(c["expected"] != "probe" for g in self.groups for c in g["cases"]))
        for group in self.groups:
            if group["original"]:
                group["documents"]["u"] += " "
                with self.assertRaises(ValueError):
                    replay.validate_inputs(self.groups, self.source)
                group["documents"]["u"] = group["documents"]["u"][:-1]

    def test_dimensions(self):
        for group in self.groups:
            schema = ET.fromstring(group["documents"]["u"])
            parts = group["id"].split("/")
            alternatives = schema.findall(".//{*}alternative")
            if parts[0] == "reduced":
                if parts[1] == "cast":
                    self.assertIn(" cast as xs:boolean", alternatives[0].get("test"))
                continue
            wrapper, kind, option, mode = parts[:4]
            numeric = group["id"].endswith(replay.NUMERIC)
            self.assertEqual((1 if numeric else 2) if mode == "choose" else 0, len(alternatives))
            root = ET.fromstring(group["cases"][2]["instance"])
            if numeric:
                self.assertEqual("{" + replay.NS + "}" + ("message" if wrapper == "direct" else "messages"), root.tag)
                for child in schema.findall(".//{*}element[@name='e']"):
                    self.assertEqual("xs:" + kind.split("-")[0], child.get("type"))
                    self.assertEqual(not kind.endswith("-one"), child.get("maxOccurs") == "unbounded")
                self.assertEqual(option == "enum", schema.find(".//{*}simpleType") is not None)
            else:
                ns = "urn:abc" if kind == "absolute" else "abc"
                self.assertEqual(ns, schema.get("targetNamespace"))
                self.assertEqual("{" + ns + "}" + ("top" if wrapper == "wrapped" else "a"), root.tag)
                self.assertEqual({"target": "##targetNamespace", "no-default": None}.get(kind, ns),
                                 schema.get("xpathDefaultNamespace"))
                self.assertEqual(option == "prohibit", schema.find(".//{*}attribute[@use='prohibited']") is not None)

    def test_boolean_control(self):
        for name in replay.ORIGINAL:
            for mode, value in (("cast", "Invalid"), ("unused", "Valid"), ("fixed", "Invalid")):
                self.assertEqual(("Valid", value), replay.outcomes(f"reduced/{mode}/{name}", {"id": "true"}))
            self.assertEqual(("Valid", "Valid"), replay.outcomes("reduced/cast/" + name, {"id": "false"}))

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
