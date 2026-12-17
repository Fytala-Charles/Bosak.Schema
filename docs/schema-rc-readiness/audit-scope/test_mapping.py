"""Exercise the audit-scope mapping using only the retained receipts."""
import contextlib
import csv
import io
from pathlib import Path
import tempfile
import unittest

import replay


class MappingTests(unittest.TestCase):
    def setUp(self):
        self.text = Path(__file__).with_name("cases.csv").read_text(encoding="utf-8")
        self.rows = {}
        for row in csv.DictReader(io.StringIO(self.text)):
            group = row["case"].rsplit("/", 1)[0]
            self.rows[group] = dict(id=group, message=row["message"], reason=row["code"],
                                    stage=row["stage"], detail=row["trace"])

    def test_round_trip(self):
        with contextlib.redirect_stdout(io.StringIO()):
            self.assertEqual(self.text, replay.classify(self.rows))

    def test_wrong_input_fails_before_build(self):
        with tempfile.TemporaryDirectory() as tmp:
            p = Path(tmp) / "modified.json"
            p.write_text("[]")
            with self.assertRaisesRegex(ValueError, "Request identity"):
                replay.replay(p, Path(tmp))

    def test_missing_group(self):
        self.rows.popitem()
        with self.assertRaisesRegex(ValueError, "Missing group"):
            replay.classify(self.rows)

    def test_swapped_identity(self):
        next(iter(self.rows.values()))["id"] = "other"
        with self.assertRaisesRegex(ValueError, "Group identity"):
            replay.classify(self.rows)

    def test_changed_stage(self):
        row = next(r for r in self.rows.values() if r["stage"] == "assembly")
        row["stage"] = "compile"
        with self.assertRaisesRegex(ValueError, "Reasons"):
            replay.classify(self.rows)

    def test_missing_trace(self):
        row = next(r for r in self.rows.values() if r["detail"])
        row["detail"] = ""
        with self.assertRaises(ValueError):
            replay.classify(self.rows)

    def test_summary_matches_table(self):
        rows = list(csv.DictReader(io.StringIO(self.text)))
        md = Path(__file__).with_name("README.md").read_text(encoding="utf-8-sig")
        for family in set(r["family"] for r in rows):
            cases = [r for r in rows if r["family"] == family]
            groups = {r["case"].rsplit("/", 1)[0] for r in cases}
            counts = [len(groups), sum(r["stage"] == "assembly" for r in cases),
                      sum(r["stage"] == "compile" for r in cases), len(cases),
                      sum(r["expected"] == "valid" for r in cases),
                      sum(r["expected"] == "invalid" for r in cases)]
            self.assertIn("| " + family + " | " + " | ".join(map(str, counts)) + " |", md)


if __name__ == "__main__":
    unittest.main()
