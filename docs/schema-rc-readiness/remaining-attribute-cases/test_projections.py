"""Exercise catalog transformations without the external audit payload."""
import unittest
from xml.dom import minidom

import qualify as q


def schema(body):
    return minidom.parseString(f'<xsd:schema xmlns:xsd="{q.XS}">{body}</xsd:schema>')


class ProjectionTests(unittest.TestCase):
    def test_optional_marker_precedes_attribute_uses(self):
        doc = schema('<xsd:element name="doc"><xsd:complexType mixed="true">'
                     '<xsd:attribute name="bar" type="xsd:int"/></xsd:complexType></xsd:element>')
        q.mixed(doc, "groups", "optional", "named", "facet")
        owner, = q.elements(doc, "complexType")
        self.assertEqual(["sequence", "attribute"], [n.localName for n in owner.childNodes])
        self.assertEqual("true", owner.getAttribute("mixed"))
        self.assertEqual("0", q.elements(owner, "element")[0].getAttribute("minOccurs"))
        self.assertEqual("Container", q.elements(doc, "element")[0].getAttribute("type"))

    def test_include_preserves_base_and_extension(self):
        doc = schema('<xsd:redefine schemaLocation="base"><xsd:attributeGroup name="car">'
                     '<xsd:attributeGroup ref="car"/><xsd:attribute name="foo"/>'
                     '</xsd:attributeGroup></xsd:redefine>')
        base = schema('<xsd:attributeGroup name="car"><xsd:attribute name="attFix" fixed="37"/>'
                      '</xsd:attributeGroup>')
        q.fixed_group(doc, {"base": base}, "include", "fixed", "full")
        self.assertEqual("base", q.elements(doc, "include")[0].getAttribute("schemaLocation"))
        self.assertFalse(q.elements(doc, "redefine"))
        first, second = q.elements(base, "attribute")
        self.assertEqual("37", first.getAttribute("fixed"))
        self.assertEqual("foo", second.getAttribute("name"))

    def test_missing_dependency_is_rejected(self):
        groups = [dict(id="sample/" + name, documents={"root": '<xsd:schema xmlns:xsd="' + q.XS +
                       '"><xsd:include schemaLocation="absent"/></xsd:schema>'}, cases=[dict(id="case")])
                  for name in q.TARGETS]
        trials = [dict(group, id="/".join((group["id"].split("/")[-1], *variant)))
                  for group in groups for variant in q.variants(group["id"].split("/")[-1])]
        with self.assertRaisesRegex(ValueError, "missing dependency"):
            q.validate(groups, trials)


if __name__ == "__main__":
    unittest.main()
