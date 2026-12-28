"""Exercise the retained report and reject corrupted measurements."""
import json
import unittest

import verify


class ArrivalReport(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.records = verify.ORIGINAL["load"](verify.HERE / "observations")

    def test_summary(self):
        expected = json.loads((verify.HERE / "summary.json").read_bytes())
        self.assertEqual(verify.verify(self.records), expected)

    def test_reject_drift(self):
        row = self.records["run-0"]
        phase = row["phases"][1]
        sample = phase["samples"][1]
        meta = self.records["manifest"]
        for obj, key, wrong, message in [
            (meta, "smoke", True, "Incomplete experiment"),
            (row, "workers", 4, "Wrong placement"),
            (row, "probes", 3, "Safety or cancellation"),
            (phase, "samples", phase["samples"][:-1], "Duration or arrivals"),
            (sample, 0, 2, "Invalid worker or ticks"),
            (sample, 1, (sample[1] + 1) % 6, "Request order"),
            (sample, 2, verify.PERIOD - 1, "Invalid timeline"),
            (sample, 3, sample[2], "Invalid timeline"),
            (phase, "maximumMs", 0, "Histogram drift"),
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
