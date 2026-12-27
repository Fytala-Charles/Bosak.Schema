"""Compare the two reviewed packages under the unchanged local workload protocols."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
ROOT = BASE.parents[1]
TOOLS = ROOT / "tools"
MEMORY = runpy.run_path(str(BASE / "path-memory/measure.py"))
RUNNER = TOOLS / "run-schema-workloads.py"
PROTOCOL = runpy.run_path(str(RUNNER))


def workloads(folder, name, output):
    hashes = MEMORY["verify"](folder, name)
    built = TOOLS / "Bosak.Schema.Workloads/bin/Release/net10.0"
    with tempfile.TemporaryDirectory() as tmp:
        host = Path(tmp)
        for suffix in (".dll", ".deps.json", ".runtimeconfig.json"):
            file = "Bosak.Schema.Workloads" + suffix
            shutil.copyfile(built / file, host / file)
        for file in hashes:
            shutil.copyfile(folder / file, host / file)
        MEMORY["verify"](host, name)
        subprocess.run([sys.executable, "-B", str(RUNNER), "--assembly",
                        str(host / "Bosak.Schema.Workloads.dll"), "--output", str(output)],
                       cwd=ROOT, check=True, timeout=660)

    manifest = json.loads((output / "BINARY-MANIFEST.json").read_bytes())
    summary = json.loads((output / "SUMMARY.json").read_bytes())
    rows = summary["runs"]
    if len(rows) != 20 or len({r["file"] for r in rows}) != 20:
        raise ValueError("Incomplete process inventory")
    for index, workload in enumerate(PROTOCOL["WORKLOADS"]):
        batch = rows[4 * index:4 * index + 4]
        for j, row in enumerate(batch):
            path = output / row["file"]
            if PROTOCOL["digest"](path) != row["sha256"]:
                raise ValueError("Changed receipt")
            row["data"] = json.loads(path.read_bytes())
            PROTOCOL["validate"](row["data"], workload, 30 if j == 3 else 1,
                                 5 if j == 3 else 0, hashes["Bosak.Schema.dll"])
        if PROTOCOL["summarize"](workload, batch) != summary["results"][index]:
            raise ValueError("Summary drift")
    return dict(manifest=manifest, summary=summary)


def price(args, output):
    # Keep the historical runner intact. Only the two receipt directories differ.
    path = BASE / "recursive-capacity-review/price.py"
    source = path.read_text(encoding="utf-8")
    before = '(("control", "recursive-root-group"), ("candidate", "recursive-int-choice"))'
    after = '(("control", "path-cancellation"), ("candidate", "four-step-paths"))'
    if source.count(before) != 1:
        raise ValueError("Price protocol changed")
    scope = {"__file__": str(path), "__name__": "price_review"}
    exec(compile(source.replace(before, after), str(path), "exec"), scope)
    with tempfile.TemporaryDirectory() as tmp:
        result = scope["run"](args, Path(tmp))
    with (output / "price.json").open("x", encoding="utf-8") as file:
        json.dump(result, file, indent=2)
        file.write("\n")
    print(result["summary"])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("core", "control", "candidate", "control_host", "candidate_host", "output"):
        parser.add_argument(key, type=Path)
    args = parser.parse_args()
    output = args.output.resolve()
    output.mkdir(parents=True)
    for name in ("control", "candidate"):
        archive = getattr(args, name)
        receipt = json.loads((BASE / MEMORY["PINS"][name][1] / "package-replay.json").read_bytes())
        if archive.name != receipt["package"] or PROTOCOL["digest"](archive) != receipt["archiveSha256"]:
            raise ValueError("Package identity mismatch")
        report = workloads(getattr(args, name + "_host"), name, output / name)
        with (output / (name + ".json")).open("x", encoding="utf-8") as file:
            json.dump(report, file, indent=2)
            file.write("\n")
    price(args, output)
