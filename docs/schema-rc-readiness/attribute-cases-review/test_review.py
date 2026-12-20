"""Check diagnostic projections independently of the signed audit."""
from copy import deepcopy
import unittest
from xml.dom import minidom

import replay


def schema(body):
    return f'<xsd:schema xmlns:xsd="{replay.XS}">{body}</xsd:schema>'


class Controls(unittest.TestCase):
    def test_choice_preserves_input_and_untyped_source(self):
        xml = schema('<xsd:complexType name="attRef"><xsd:attribute name="a"/></xsd:complexType>'
                     '<xsd:element name="doc"><xsd:complexType><xsd:choice>'
                     '<xsd:element name="elem" type="attRef"/></xsd:choice></xsd:complexType></xsd:element>')
        group = dict(id="sample/attF003", rootUri="root", documents={"root": xml},
                     cases=[dict(id="original", instance="<doc/>")])
        original = deepcopy(group)
        trials = list(replay.controls([group]))
        self.assertEqual(original, group)
        self.assertEqual(8, len(trials))
        self.assertEqual(original["documents"], trials[0]["documents"])
        for trial in trials:
            _, shape, types, owner = trial["id"].split("/")
            doc = minidom.parseString(trial["documents"]["root"])
            self.assertEqual(1, len(replay.elements(doc, shape)))
            attr, = replay.elements(doc, "attribute")
            self.assertEqual(types == "string", attr.hasAttribute("type"))
            child = replay.elements(doc, "element")[1]
            self.assertEqual(owner == "inline", not child.hasAttribute("type"))

    def test_redefine_retains_inherited_fixed_use(self):
        base = schema('<xsd:attributeGroup name="g"><xsd:attribute name="a" fixed="37"/></xsd:attributeGroup>')
        doc = minidom.parseString(schema(
            '<xsd:redefine schemaLocation="base"><xsd:attributeGroup name="g">'
            '<xsd:attributeGroup ref="g"/><xsd:attribute name="b"/></xsd:attributeGroup></xsd:redefine>'
            '<xsd:attributeGroup name="ext"><xsd:attributeGroup ref="g"/></xsd:attributeGroup>'
            '<xsd:complexType name="T"><xsd:attributeGroup ref="ext"/></xsd:complexType>'))
        replay.expand(doc, [base])
        replay.flatten(doc)
        self.assertFalse(replay.elements(doc, "attributeGroup"))
        a, b = replay.elements(doc, "attribute")
        self.assertEqual("37", a.getAttribute("fixed"))
        self.assertEqual("b", b.getAttribute("name"))

    def test_recursive_group_is_refused(self):
        doc = minidom.parseString(schema(
            '<xsd:attributeGroup name="g"><xsd:attributeGroup ref="g"/></xsd:attributeGroup>'
            '<xsd:complexType name="T"><xsd:attributeGroup ref="g"/></xsd:complexType>'))
        with self.assertRaisesRegex(ValueError, "recursion"):
            replay.flatten(doc)


if __name__ == "__main__":
    unittest.main()
