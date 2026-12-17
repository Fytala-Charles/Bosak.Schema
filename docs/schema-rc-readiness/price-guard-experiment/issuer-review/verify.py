"""Verify the stored issuer comparison, or reproduce it from three focused xUnit TRX files."""
import hashlib
import itertools
import json
from pathlib import Path
import sys
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parent
receipt = json.loads((root / "issuer-results.json").read_bytes())


def require(ok, message):
    if not ok:
        raise ValueError(message)


def digest(name):
    return hashlib.sha256((root / name).read_bytes().replace(b"\r\n", b"\n")).hexdigest()


def key(row):
    return tuple(row[k] for k in ("count", "done", "ordinal", "late", "fault"))


def observations(path):
    records = {}
    for test in ET.parse(path).findall(".//{*}UnitTestResult"):
        if "IssuerBoundaryTests.Refuse(" not in test.attrib["testName"]:
            continue
        row = json.loads(test.findtext(".//{*}StdOut").strip())
        require(key(row) not in records and row["fired"], "Duplicate or missing injection")
        records[key(row)] = dict(**row, status=test.attrib["outcome"])
    return records


require(digest("IssuerBoundaryTests.cs") == receipt["testSha256"], "Test drift")
require(digest("../candidate.patch") == receipt["source"], "Candidate patch drift")
boundaries = [(0, 0, 1), (0, 1, 1), (1, 1, 1), (1, 2, 1), (1, 3, 2), (2, 3, 2), (2, 4, 1), (2, 5, 2)]
faults = ["cancel", "issuer", "source", "origin", "authority", "container", "throw"]
expected = {(*b, timing, fault) for b, timing, fault in itertools.product(boundaries, (False, True), faults)}
changes = receipt["changes"]
require(len(changes) == len(boundaries), "Unexpected discrepancy count")
for item, boundary in zip(changes, boundaries):
    original, candidate = item["control"], item["candidate"]
    require(key(original) == key(candidate) == (*boundary, True, "container"), "Unexpected mutation")
    require(original["status"] == "Passed" and original["calls"] == original["done"]
            and not original["delivered"] and original["error"] == "ArgumentException", "Control drift")
    delivered = candidate["done"] == 2 * candidate["count"] + 1
    require(candidate["status"] == "Failed" and candidate["delivered"] == delivered
            and candidate["calls"] == candidate["done"] + int(not delivered)
            and candidate["error"] == (None if delivered else "ArgumentException"), "Candidate drift")

if len(sys.argv) > 1:
    control, failed, alternative = map(observations, sys.argv[1:])
    require(set(control) == set(failed) == set(alternative) == expected, "Case inventory drift")
    require(control == alternative and all(v["status"] == "Passed" for v in control.values()),
            "Alternative changed an issuer result")
    require([dict(control=control[k], candidate=failed[k]) for k in sorted(expected)
             if control[k] != failed[k]] == changes, "Failure inventory drift")
print("Confirmed eight stored-guard discrepancies: three returns and five extra authority calls.")

gates = json.loads((root / "gate-results.json").read_bytes())
require(digest("private-gates.patch") == gates["patchSha256"], "Gate patch drift")
require(gates["control"]["namesSha256"] == gates["gates"]["namesSha256"], "Runtime inventory drift")
for lane in ("control", "gates"):
    record = gates[lane]
    require(record["testsPassed"] == 2194 and record["priceOutcomesMatch"], "Qualification drift")
    totals = []
    for sample in record["measurements"]:
        rows = [r for r in sample["rows"] if r["action"] in ("amount", "currency")]
        require(len(rows) == 4 and all(r["n"] == 12 for r in rows), "Read inventory drift")
        totals.append(round(sum(r["elapsed"] for r in rows), 4))
    require(len(totals) == 6 and totals == record["readTotalsMs"], "Timing drift")
wins = sum(b < a for a, b in zip(gates["control"]["readTotalsMs"], gates["gates"]["readTotalsMs"]))
require(wins == 4, "Paired result drift")
print("Confirmed private gate comparison: four faster pairs and two slower pairs.")
