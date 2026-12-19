"""Check the scope of synthetic edits and the retained result verifier."""
import unittest

import after_224
import replay


class OmissionTests(unittest.TestCase):
    def test_post_merge_controls_reject_drift(self):
        cases = [{"id": str(i), "expected": "valid"} for i in range(71)]
        groups = [{"id": "original/sample/ctA047", "cases": cases}]
        rows = [dict(id=groups[0]["id"], caseId=case["id"], expected="valid",
                     scalarCompile="Unsupported", nodeCompile="Unsupported",
                     scalarAssessment=None, nodeAssessment=None) for case in cases]
        after_224.verify_controls(groups, rows)
        for changes in ({"nodeCompile": "Valid"}, {"scalarAssessment": "Valid"},
                        {"caseId": "unexpected"}, {"error": "failed"}):
            with self.subTest(changes=changes), self.assertRaises(ValueError):
                after_224.verify_controls(groups, [dict(rows[0], **changes), *rows[1:]])
        with self.assertRaises(ValueError):
            after_224.verify_controls(groups, rows[:-1])

    def test_only_named_untyped_declarations_change(self):
        xml = f"""<schema xmlns="{replay.XS}">
          <!-- <attribute name="comment"/> -->
          <attribute name="a" />
          <attribute ref="b"/>
          <attribute name="c" type="string"/>
          <attribute name="d" xmlns="urn:other"/>
        </schema>"""
        result, count = replay.variant(xml, "string")
        self.assertEqual(1, count)
        self.assertEqual(xml.replace('name="a" /', f'name="a"  xmlns:probeXs="{replay.XS}" type="probeXs:string"/'), result)
        self.assertEqual((xml, 1), replay.variant(xml, "original"))

    def test_inline_type_stops_generation(self):
        xml = f'<attribute xmlns="{replay.XS}" name="a"><simpleType/></attribute>'
        with self.assertRaisesRegex(ValueError, "empty declaration"):
            replay.variant(xml, "string")

    def test_supplied_empty_type_is_preserved(self):
        xml = f'<attribute xmlns="{replay.XS}" name="a" type=""/>'
        self.assertEqual((xml, 0), replay.variant(xml, "anySimpleType"))

    def test_changed_public_verdict_rejected(self):
        result = replay.read(replay.HERE / "results.json")
        result["public"][0]["nodeCompile"] = "Valid"
        with self.assertRaises(ValueError):
            replay.verify(result)

    def test_missing_and_supplied_cannot_be_interchanged(self):
        result = replay.read(replay.HERE / "results.json")
        first = result["refusals"][result["public"][0]["id"]]
        first["site"] = first["site"].replace("absent", "present")
        with self.assertRaisesRegex(ValueError, "Caller"):
            replay.verify(result)


if __name__ == "__main__":
    unittest.main()
