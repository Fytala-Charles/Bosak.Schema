"""Regression checks for the local qualification report. No benchmark launches."""
import copy
import unittest

import verify


class QualificationTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = verify.load(verify.HERE / "observations")

    def test_retained_decision(self):
        result = verify.verify(self.data)
        self.assertFalse(result["localPass"])
        self.assertEqual([], result["steady"]["typed-2"]["misses"])
        self.assertEqual(["price-valid p95", "depth-3 p95", "depth-3 p99",
                          "depth-4 p95", "depth-4 p99"], result["steady"]["typed-4"]["misses"])

    def test_nearest_rank_and_units(self):
        self.assertEqual(0.001, verify.rank({1: 95, 25001: 5}, 95))
        self.assertEqual(26, verify.rank({1: 95, 25001: 5}, 99))
        self.assertEqual(25, verify.rank({25000: 1}, 99))

    def test_missing_phase(self):
        data = self.data.copy()
        del data["validation-4-1"]
        with self.assertRaisesRegex(ValueError, "Missing steady run"):
            verify.verify(data)

    def test_missing_soak_tail(self):
        data = copy.deepcopy(self.data)
        data["burst-8-0"]["phases"][1]["memory"].pop()
        data["burst-8-0"]["phases"][1]["memory"].pop()
        with self.assertRaisesRegex(ValueError, "Incomplete memory"):
            verify.verify(data)

    def test_reject_changed_binary_and_mixed_input(self):
        for key in ("hashes", "inputs"):
            data = copy.deepcopy(self.data)
            data["manifest"][key].clear()
            with self.assertRaises(ValueError):
                verify.verify(data)

    def test_reject_wrong_counts(self):
        data = copy.deepcopy(self.data)
        data["typed-1-0"]["phases"][1]["hist"][0]["1"] = 100000
        with self.assertRaisesRegex(ValueError, "Class balance"):
            verify.verify(data)

    def test_reject_smoke(self):
        data = copy.deepcopy(self.data)
        data["manifest"]["smoke"] = True
        with self.assertRaisesRegex(ValueError, "Smoke"):
            verify.verify(data)

    def test_shared_has_no_fourth_index(self):
        shared = verify.load(verify.HERE / "observations/shared")
        shared["shared-1"]["phases"][1]["hist"][5]["1"] = 1
        with self.assertRaises(ValueError):
            verify.shared(shared, self.data)


if __name__ == "__main__":
    unittest.main()
