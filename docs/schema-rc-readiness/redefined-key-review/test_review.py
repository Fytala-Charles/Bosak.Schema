"""Check variant generation and refusal of altered controls without a .NET host."""
from copy import deepcopy
import unittest

import replay


def fixture():
    root = "https://example.test/entry.xsd"
    opening = f'<xsd:schema xmlns:xsd="{replay.XS}">'
    entry = opening + """
      <xsd:redefine schemaLocation="base.xsd">
        <xsd:complexType name="tabletype"><xsd:complexContent>
          <xsd:extension base="tabletype"><xsd:sequence>
            <xsd:element name="c"><xsd:complexType mixed="true">
              <xsd:attribute name="val" type="xsd:string"/>
            </xsd:complexType></xsd:element>
          </xsd:sequence></xsd:extension>
        </xsd:complexContent></xsd:complexType>
      </xsd:redefine>
      <xsd:element name="root">
        <xsd:complexType><xsd:sequence><xsd:element ref="t" maxOccurs="unbounded"/></xsd:sequence></xsd:complexType>
        <xsd:key name="k"><xsd:selector xpath=".//t/c"/><xsd:field xpath="@val"/></xsd:key>
      </xsd:element>
      <xsd:element name="t" type="tabletype"/>
    </xsd:schema>"""
    base = opening + """
      <xsd:complexType name="tabletype"><xsd:sequence>
        <xsd:element name="r" type="xsd:string"/>
      </xsd:sequence></xsd:complexType>
    </xsd:schema>"""
    return [dict(id=replay.TARGET, rootUri=root, documents={root: entry, "https://example.test/base.xsd": base},
                 cases=[dict(id="sample", expected="valid", instance='<root><t><r/><c val="x"/></t></root>')])]


class ReviewTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.groups = fixture()
        cls.trials = list(replay.controls(cls.groups))

    def test_inventory_and_input_preservation(self):
        replay.validate(self.groups, self.trials)
        self.assertEqual(self.groups, fixture())
        self.assertEqual(sum(len(t["cases"]) for t in self.trials), 1680)

    def test_missing_variant(self):
        with self.assertRaisesRegex(ValueError, "schema inventory"):
            replay.validate(self.groups, self.trials[:-1])

    def test_altered_original(self):
        trials = deepcopy(self.trials)
        original = next(t for t in trials if t["id"] == replay.ORIGINAL)
        original["cases"][0]["instance"] = "<root/>"
        with self.assertRaisesRegex(ValueError, "original payload"):
            replay.validate(self.groups, trials)

    def test_altered_content(self):
        trials = deepcopy(self.trials)
        trial = next(t for t in trials if t["id"] == "flat/required/mixed/nested/4")
        files, uri = trial["documents"], trial["rootUri"]
        files[uri] = files[uri].replace('mixed="true"', 'mixed="false"')
        with self.assertRaisesRegex(ValueError, "content drift"):
            replay.validate(self.groups, trials)


if __name__ == "__main__":
    unittest.main()
