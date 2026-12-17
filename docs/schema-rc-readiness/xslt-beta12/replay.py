"""Replay the frozen signed beta.12 diagnostic and compare observed outcomes."""
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import tempfile

root = Path(__file__).resolve().parent
plan = root / "plan.json"
binary = Path(sys.argv[1]).resolve(strict=True)
receipt = json.loads((root.parent / "BETA12-PUBLICATION.json").read_bytes())
expected = json.loads((root / "results.json").read_bytes()) if len(sys.argv) == 2 else None


def require(ok, message):
    if not ok:
        raise ValueError(message)


def digest(data):
    return hashlib.sha256(data).hexdigest()


plan_hash = digest(plan.read_bytes().replace(b"\r\n", b"\n"))
require(plan_hash == "4262282c2233557f00487b17fdb0e9b8e6470c21004813cd3cda9d7255a1ae6e", "Plan drift")
require(json.loads(plan.read_bytes())["package"] == receipt["registryPackageSha256"], "Package drift")
dlls = {f.name: digest(f.read_bytes()) for f in binary.parent.glob("Bosak.*.dll")}
require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()), "Payload drift")
report = {"planSha256": plan_hash, "assemblies": dlls, "outcomes": {}, "measurements": {}}
with tempfile.TemporaryDirectory() as work:
    for lane in ("scalar", "node", "xslt"):
        samples = []
        for attempt in range(3):
            path = Path(work) / f"{lane}-{attempt}.json"
            subprocess.run(["dotnet", str(binary), str(plan), lane, str(path)], check=True, timeout=120)
            data = json.loads(path.read_bytes())
            rows = data["results"]
            require(data["lane"] == lane and len(rows) == (10 if lane == "xslt" else 12), "Incomplete run")
            require(report["outcomes"].setdefault(lane, rows) == rows, "Unstable outcome")
            samples.append(data["measures"])
        report["measurements"][lane] = samples
require(report["outcomes"]["scalar"] == report["outcomes"]["node"], "Native sessions disagree")
if expected is not None:
    for field in ("planSha256", "assemblies", "outcomes"):
        require(report[field] == expected[field], f"Changed {field}")
    print("All recorded outcomes reproduced in nine processes.")
else:
    with Path(sys.argv[2]).open("x", encoding="utf-8", newline="\n") as output:
        json.dump(report, output, indent=2)
        output.write("\n")
