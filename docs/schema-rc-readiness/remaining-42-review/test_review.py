"""Check the inventory guards and diagnostic transformations without external artifacts."""
import unittest

import replay


def fixture():
    groups = []
    rows = []
    for i in range(196):
        name = "g" + str(min(i, 177))
        if i < 178:
            groups.append(dict(id=name, cases=[]))
        expected = "valid" if i < 135 else "invalid"
        case = dict(id=str(i), expected=expected)
        groups[-1]["cases"].append(case)
        status = "Unsupported" if i < 42 else "Valid"
        assessment = None if i < 42 else expected.capitalize()
        rows.append(dict(id=name, caseId=str(i), expected=expected,
                         scalarCompile=status, nodeCompile=status,
                         scalarAssessment=assessment, nodeAssessment=assessment))
    return groups, rows


class ReviewTests(unittest.TestCase):
    def test_inventory(self):
        groups, rows = fixture()
        self.assertEqual(42, len(replay.remaining(groups, rows)))
        with self.assertRaisesRegex(ValueError, "row inventory"):
            replay.remaining(groups, rows[:-1])

    def test_case_identity_and_parity(self):
        groups, rows = fixture()
        for key in ("id", "caseId", "expected", "nodeCompile", "nodeAssessment", "error"):
            with self.subTest(key=key), self.assertRaises(ValueError):
                replay.remaining(groups, [dict(rows[0], **{key: "changed"}), *rows[1:]])

    def test_wrong_verdict_with_unchanged_totals(self):
        groups, rows = fixture()
        for session in ("scalar", "node"):
            rows[42][session + "Assessment"] = "Invalid"
            rows[-1][session + "Assessment"] = "Valid"
        with self.assertRaisesRegex(ValueError, "wrong verdict"):
            replay.remaining(groups, rows)


if __name__ == "__main__":
    unittest.main()
