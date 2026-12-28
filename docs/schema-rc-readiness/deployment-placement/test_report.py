"""Exercise the retained report and reject corrupted measurements."""
import json
import unittest

import verify


class PlacementReport(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.records = verify.ORIGINAL["load"](verify.HERE / "observations")

    def test_summary(self):
        expected = json.loads((verify.HERE / "summary.json").read_bytes())
        self.assertEqual(verify.verify(self.records), expected)

    def test_reject_drift(self):
        row = self.records["run-0"]
        phase = row["phases"][1]
        sample = phase["samples"][0][0]
        meta = self.records["manifest"]
        for obj, key, wrong, message in [
            (meta, "smoke", True, "Incomplete experiment"),
            (meta["topology"], "2", meta["topology"]["0"], "Topology drift"),
            (row, "mask", 3075, "Wrong placement"),
            (row, "probes", 7, "Safety or cancellation"),
            (row["phases"][0], "elapsed", 181, "Duration or workers"),
            (phase, "samples", phase["samples"][:3], "Duration or workers"),
            (sample, 0, (sample[0] + 1) % 6, "Request order"),
            (sample, 1, 299999999, "Histogram drift"),
            (sample, 2, -1, "Invalid timing"),
            (sample, 4, 10, "Unexpected processor"),
        ]:
            with self.subTest(message=message):
                saved = obj[key]
                try:
                    obj[key] = wrong
                    with self.assertRaisesRegex(ValueError, message):
                        verify.verify(self.records)
                finally:
                    obj[key] = saved


if __name__ == "__main__":
    unittest.main()
