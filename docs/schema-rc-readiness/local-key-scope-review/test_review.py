"""Exercise the local scope controls without any external input or package."""
from copy import deepcopy
import unittest
from xml.etree import ElementTree as ET

import replay


def fixture():
    root = "https://example.test/entry.xsd"
    schema = ET.Element("schema", xmlns=replay.XS)
    ET.SubElement(schema, "element", name="root", type="rType")
    for name, entries in {
        "r": [("a", "unbounded", "a")],
        "a": [("bs", "11", "bb"), ("cs", "1", "cc")],
        "bs": [("b", "11", None)],
        "b": [("cs", "11", "bc")],
        "cs": [("c", "1", None)],
        "c": [],
    }.items():
        typ = ET.SubElement(schema, "complexType", name=name + "Type")
        if entries:
            seq = ET.SubElement(typ, "sequence")
            for child, maximum, key in entries:
                node = ET.SubElement(seq, "element", name=child, type=child + "Type", maxOccurs=maximum)
                if key:
                    constraint = ET.SubElement(node, "key", name=key)
                    ET.SubElement(constraint, "selector", xpath=child[0])
                    ET.SubElement(constraint, "field", xpath="@att_" + child[0])
        if name in ("a", "b", "c"):
            ET.SubElement(typ, "attribute", name="att_" + name, use="required")
    return [dict(id=replay.TARGET, rootUri=root, documents={root: ET.tostring(schema, encoding="unicode")},
                 cases=[dict(id="sample", expected="valid", instance="<root/>")])]


class ReviewTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.groups = fixture()
        cls.trials = list(replay.controls(cls.groups))

    def test_inventory(self):
        replay.validate(self.groups, self.trials)
        self.assertEqual(self.groups, fixture())
        self.assertEqual(sum(len(t["cases"]) for t in self.trials), 2500)

    def test_boundary_document(self):
        doc = ET.fromstring("<root>" + dict(replay.probes())["full-64"] + "</root>")
        self.assertEqual(len(list(doc.iter())), 64)
        self.assertEqual(len(doc.findall("a/bs/b")), 56)

    def test_scope_swap(self):
        trials = deepcopy(self.trials)
        trial = next(t for t in trials if t["id"] == "full/single/all")
        files, uri = trial["documents"], trial["rootUri"]
        files[uri] = files[uri].replace('"bc"', '"tmp"').replace('"cc"', '"bc"').replace('"tmp"', '"cc"')
        with self.assertRaisesRegex(ValueError, "scope drift"):
            replay.validate(self.groups, trials)

    def test_keyless_changes_are_detected(self):
        trials = deepcopy(self.trials)
        trial = next(t for t in trials if t["id"] == "shallow/65-nodes/none")
        files, uri = trial["documents"], trial["rootUri"]
        files[uri] = files[uri].replace('maxOccurs="2"', 'maxOccurs="1"')
        with self.assertRaisesRegex(ValueError, "leaf drift"):
            replay.validate(self.groups, trials)


if __name__ == "__main__":
    unittest.main()
