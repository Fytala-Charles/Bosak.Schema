"""Exercise catalog transformations and review guards without the external package."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture():
    base = "https://example.test/"
    opening = f'<xsd:schema xmlns:xsd="{replay.prior["XS"]}"'
    close = "</xsd:schema>"

    def group(name, documents):
        return dict(id=name, original=True, rootUri=base + "root",
                    documents={base + key: xml for key, xml in documents.items()},
                    cases=[dict(id="sample", expected="valid", instance="<root/>")])

    wild = group(replay.WILD, {
        "root": opening + f""" targetNamespace="{replay.TARGET}">
          <xsd:import schemaLocation="local"/>
          <xsd:import namespace="{replay.XHTML}" schemaLocation="other"/>
          <xsd:element name="foo"><xsd:complexType><xsd:sequence>
            <xsd:any namespace="##local {replay.XHTML}" maxOccurs="10"/>
          </xsd:sequence></xsd:complexType></xsd:element>""" + close,
        "local": opening + '/>',
        "other": opening + f' targetNamespace="{replay.XHTML}"/>',
    })
    entry = opening + """><xsd:include schemaLocation="lib"/>
        <xsd:complexType name="testElem"><xsd:complexContent><xsd:extension base="foo">
          <xsd:attributeGroup ref="car"/>
        </xsd:extension></xsd:complexContent></xsd:complexType>
        <xsd:complexType name="foo"><xsd:attribute name="currency" type="xsd:string"/></xsd:complexType>""" + close
    library = opening + """><xsd:attributeGroup name="car">
        <xsd:attribute name="model"/><xsd:attribute name="attFix" type="xsd:int" fixed="37"/>
        </xsd:attributeGroup>"""
    extra = '<xsd:complexType name="Address1"/><xsd:complexType name="Address"/>'
    return [wild, group(replay.PAIR[0], {"root": entry, "lib": library + extra + close}),
            group(replay.PAIR[1], {"root": entry, "lib": library + close})]


class ReviewTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.groups = fixture()
        cls.trials = list(replay.controls(cls.groups))
        cls.index = {g["id"]: g for g in cls.trials}

    def test_inventory(self):
        replay.validate(self.groups, self.trials)
        self.assertEqual(self.groups, fixture())
        self.assertEqual(3800, sum(len(g["cases"]) for g in self.trials))

    def test_namespace_and_cardinality(self):
        trial = self.index["foreign/foreign/1/" + replay.WILD]
        self.assertEqual(2, len(trial["documents"]))
        doc = ET.fromstring(trial["documents"][trial["rootUri"]])
        particle = doc.find(".//{*}any")
        self.assertEqual(replay.XHTML, particle.get("namespace"))
        self.assertEqual("1", particle.get("maxOccurs"))
        cases = {c["id"]: ET.fromstring(c["instance"]) for c in trial["cases"]}
        self.assertEqual(11, len(cases["eleven"]))
        self.assertEqual(["bar", "{" + replay.XHTML + "}foo"] * 5, [e.tag for e in cases["ten"]])

    def test_derived_removal_and_flattening(self):
        trial = self.index["no-derived/string/flat/int/fixed/" + replay.PAIR[0]]
        lib = ET.fromstring(trial["documents"]["https://example.test/lib"])
        self.assertEqual(["Address"], [t.get("name") for t in lib.findall("{*}complexType")])
        model, fixed = lib.findall(".//{*}attribute")
        self.assertEqual("xsd:string", model.get("type"))
        self.assertEqual("37", fixed.get("fixed"))
        doc = ET.fromstring(trial["documents"][trial["rootUri"]])
        self.assertIsNone(doc.find(".//{*}extension"))
        self.assertEqual("currency", doc.find(".//{*}attribute").get("name"))
        self.assertEqual("car", doc.find(".//{*}attributeGroup").get("ref"))

    def test_plain_control(self):
        trial = self.index["full/implicit/extension/integer/plain/" + replay.PAIR[1]]
        lib = ET.fromstring(trial["documents"]["https://example.test/lib"])
        model, fixed = lib.findall(".//{*}attribute")
        self.assertIsNone(model.get("type"))
        self.assertEqual("xsd:integer", fixed.get("type"))
        self.assertIsNone(fixed.get("fixed"))

    def test_detects_missing_library_and_changed_original(self):
        damaged = deepcopy(self.trials)
        del damaged[0]["documents"]["https://example.test/local"]
        with self.assertRaisesRegex(ValueError, "catalog closure"):
            replay.validate(self.groups, damaged)
        damaged = deepcopy(self.trials)
        damaged[0]["cases"][0]["instance"] = "<changed/>"
        with self.assertRaisesRegex(ValueError, "original payload"):
            replay.validate(self.groups, damaged)


if __name__ == "__main__":
    unittest.main()
