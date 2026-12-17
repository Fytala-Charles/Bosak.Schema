"""Exercise the sustained price receipt verifier without launching a consumer."""
import contextlib
import io
import json
from pathlib import Path
import runpy
import unittest

HERE = Path(__file__).resolve().parent
REPLAY = runpy.run_path(str(HERE / "replay.py"))


class ReceiptTests(unittest.TestCase):
    def setUp(self):
        self.report = json.loads((HERE / "results.json").read_bytes())
        self.run0 = self.report["runs"][0]
        self.batch = self.run0["batches"][0]

    def test_retained_matrix(self):
        with contextlib.redirect_stdout(io.StringIO()):
            REPLAY["verify"](self.report)

    def test_wrong_schema(self):
        self.run0["hash"] = "different"
        with self.assertRaisesRegex(ValueError, "Build or setup"):
            REPLAY["verify"](self.report)

    def test_unexpected_acceptance(self):
        self.run0["outcomes"][1] = "Valid"
        with self.assertRaisesRegex(ValueError, "Preflight"):
            REPLAY["verify"](self.report)

    def test_omitted_sample(self):
        self.batch["samples"].pop()
        with self.assertRaisesRegex(ValueError, "Batch"):
            REPLAY["verify"](self.report)

    def test_phases_exceed_total(self):
        row = self.batch["samples"][0]
        row["Currency"] = row["Ticks"]
        with self.assertRaisesRegex(ValueError, "Sample"):
            REPLAY["verify"](self.report)

    def test_missing_size(self):
        self.batch["padding"] = self.run0["batches"][1]["padding"]
        with self.assertRaisesRegex(ValueError, "Batch order"):
            REPLAY["verify"](self.report)


if __name__ == "__main__":
    unittest.main()
