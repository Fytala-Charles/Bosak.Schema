"""Check choice controls independently of the external replay payload."""
from copy import deepcopy
import unittest
from xml.dom import minidom

import replay


def fixture(name):
    low, high = replay.BOUNDS[name]
    schema = f"""<xsd:schema xmlns:xsd="{replay.XS}" xmlns:x="http://xsdtesting"
        targetNamespace="http://xsdtesting" elementFormDefault="qualified">
        <xsd:group name="G"><xsd:choice><xsd:element name="a"/><xsd:element name="b"/></xsd:choice></xsd:group>
        <xsd:element name="doc"><xsd:complexType>
        <xsd:group ref="x:G" minOccurs="{low}" maxOccurs="{high}"/>
        </xsd:complexType></xsd:element></xsd:schema>"""
    children = "<x:a/>" if low == 1 else "<x:a/><x:b/><x:a/>"
    xml = f'<x:doc xmlns:x="http://xsdtesting">{children}</x:doc>'
    return dict(id=replay.PREFIX + name, documents={"u": schema}, rootUri="u",
                cases=[dict(id=name + ".v", expected="valid", instance=xml)])


class ReviewTests(unittest.TestCase):
    def test_choice_bounds(self):
        for name, count in (("particlesEc016", 6), ("particlesEc033", 28)):
            original = next(replay.variants([fixture(name)]))
            words = original["cases"][1:-3]
            self.assertEqual(count, sum(case["expected"] == "valid" for case in words))
            self.assertEqual("invalid", words[0]["expected"])
            self.assertEqual("invalid", words[-1]["expected"])

    def test_branch_maximum_cannot_replace_choice_bounds(self):
        for word, group, branch in (("a", False, True), ("aba", True, False),
                                    ("bbbb", True, True), ("aaaaa", False, False)):
            self.assertEqual(group, replay.accepts(word, "original", (2, 4)))
            self.assertEqual(branch, replay.accepts(word, "branch", (2, 4)))

    def test_named_single_removes_only_bounds(self):
        group = fixture("particlesEc033")
        with minidom.parseString(replay.transform(group["documents"]["u"], "named-single", (2, 4))) as doc:
            definition, use = doc.getElementsByTagNameNS(replay.XS, "group")
            self.assertEqual("G", definition.getAttribute("name"))
            self.assertEqual([("ref", "x:G")], use.attributes.items())

    def test_branch_retains_two_distinct_alternatives(self):
        schema = fixture("particlesEc033")["documents"]["u"]
        with minidom.parseString(replay.transform(schema, "branch", (2, 4))) as doc:
            choice, = doc.getElementsByTagNameNS(replay.XS, "choice")
            self.assertFalse(choice.hasAttributes())
            self.assertFalse(doc.getElementsByTagNameNS(replay.XS, "group"))
            self.assertEqual([("a", "4"), ("b", "4")], [
                (n.getAttribute("name"), n.getAttribute("maxOccurs"))
                for n in choice.getElementsByTagNameNS(replay.XS, "element")])

    def test_original_is_unchanged(self):
        group = fixture("particlesEc016")
        saved = deepcopy(group)
        trials = list(replay.variants([group]))
        self.assertEqual(saved, group)
        self.assertEqual(saved["documents"], trials[0]["documents"])
        self.assertEqual(saved["cases"][0], trials[0]["cases"][0])
        with self.assertRaises(ValueError):
            replay.transform(group["documents"]["u"], "inline", (2, 4))

    def test_result_drift_fails(self):
        trials = list(replay.variants([fixture(name) for name in replay.BOUNDS]))
        rows = []
        for trial in trials:
            admitted = trial["id"].startswith(("branch/", "single/"))
            for case in trial["cases"]:
                row = dict(id=trial["id"], caseId=case["id"], expected=case["expected"])
                for session in ("scalar", "node"):
                    row[session + "Compile"] = "Valid" if admitted else "Unsupported"
                    row[session + "Assessment"] = case["expected"].capitalize() if admitted else None
                rows.append(row)
        replay.verify(trials, rows)
        with self.assertRaises(ValueError):
            replay.verify(trials, rows[:-1])
        for change in ({"caseId": "unexpected"}, {"scalarCompile": "Valid"}, {"nodeAssessment": "Valid"}):
            with self.subTest(change=change), self.assertRaises(ValueError):
                replay.verify(trials, [dict(rows[0], **change), *rows[1:]])


if __name__ == "__main__":
    unittest.main()
