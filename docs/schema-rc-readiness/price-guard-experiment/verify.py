"""Verify the stored-container experiment and reconstruct its one-file candidate in scratch."""
import hashlib
import json
from pathlib import Path
import statistics
import subprocess
import sys
import tempfile

root = Path(__file__).resolve().parent
evidence = json.loads((root / "results.json").read_bytes())


def require(condition, note):
    if not condition:
        raise ValueError(note)


def digest(data):
    return hashlib.sha256(data).hexdigest()


def git(*args):
    return subprocess.check_output(["git", "-C", sys.argv[1], *args])


revision = "6a44484fca7c04e5835dcb6bb30a3abd691fc587"
require(evidence["core"] == revision, "Source revision drift")
require(git("ls-tree", revision, "tests/qt3tests").decode().split()[2] == evidence["qt3"], "Fixture pin drift")
for name, expected in evidence["experiment"].items():
    require(digest((root / name).read_bytes().replace(b"\r\n", b"\n")) == expected, name)
source = "src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs"
with tempfile.TemporaryDirectory() as folder:
    file = Path(folder) / source
    file.parent.mkdir(parents=True)
    file.write_bytes(git("show", revision + ":" + source))
    require(digest(file.read_bytes()) == evidence["control"]["sourceSha256"], "Control source drift")
    subprocess.run(["git", "-c", "core.autocrlf=false", "apply", "--no-index", "-"], cwd=folder, check=True,
                   input=(root / "candidate.patch").read_bytes().replace(b"\r\n", b"\n"))
    require(digest(file.read_bytes()) == evidence["candidate"]["sourceSha256"], "Candidate source drift")

price = json.loads((root.parent / "price-beta12/results.json").read_bytes())
original = json.loads((root.parent / "price-profile/results.json").read_bytes())
require(original["counterBuild"] == evidence["control"]["counts"], "Control count drift")
for lane, expected in (("control", 2113028), ("candidate", 1207172)):
    record = evidence[lane]
    require(record["price"] == price["outcomes"], "Price outcomes differ")
    require(record["passed"] == 2082 and record["namesSha256"] == evidence["control"]["namesSha256"],
            "Runtime inventory differs")
    rows = record["counts"]["rows"]
    require(len(rows) == 6, "Missing method counts")
    for row in rows:
        counts = row["counts"]
        minimum = (2 * counts["QuerySourceSession_CheckSource"] +
                   counts["QuerySourceSession_CheckEnvironment"] +
                   counts["QueryProviderOperationScope_CheckActive"])
        require(minimum == (9 if row["action"] == "assessment" else expected), "Lock-site total differs")
    totals = []
    for sample in record["measurements"]:
        reads = [r for r in sample["rows"] if r["action"] in ("amount", "currency")]
        require(len(reads) == 4 and all(r["n"] == 12 for r in reads), "Timing inventory differs")
        totals.append(round(sum(r["elapsed"] for r in reads), 4))
    require(len(totals) == 4 and totals == record["readTotalsMs"], "Read totals differ")
    print(lane, "median ms for 48 reads", round(statistics.median(totals), 3))
