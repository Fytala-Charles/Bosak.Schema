"""Recompute the local workload and price summaries from the retained samples."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import json
import math
from pathlib import Path
import runpy

from compare import BASE, HERE, MEMORY, PROTOCOL


def check(ok, message):
    if not ok:
        raise ValueError(message)


def verify(folder):
    packages = {}
    common = None
    require_pass = []
    for name, (_, dossier) in MEMORY["PINS"].items():
        receipt = json.loads((BASE / dossier / "package-replay.json").read_bytes())
        packages[name] = receipt["archiveSha256"]
        result = json.loads((folder / (name + ".json")).read_bytes())
        manifest = result["manifest"].copy()
        check(manifest.pop("Bosak.Schema.dll") == receipt["dllSha256"], "Schema mismatch")
        check(all(manifest[k] == v for k, v in receipt["dependencies"].items()), "Core mismatch")
        if common is None:
            common = manifest
        check(manifest == common, "Different workload binaries or settings")
        report = result["summary"]
        check(report["protocol"] == dict(coldProcesses=3, warmProcesses=1, warmup=5,
                                         warmSamples=30, watchdogSeconds=30), "Protocol drift")
        check(report["thresholds"] == PROTOCOL["THRESHOLDS"], "Threshold drift")
        check(report["productionSla"] is False and report["betaAccepted"] is False, "Scope drift")
        check(len(report["runs"]) == 20 and len(report["results"]) == 5, "Inventory drift")
        for i, workload in enumerate(PROTOCOL["WORKLOADS"]):
            batch = report["runs"][4*i:4*i+4]
            for j, row in enumerate(batch):
                label = f"cold-{j}" if j < 3 else "warm"
                check(row["file"] == f"{workload}-{label}.json", "Order drift")
                check(all(row["data"][k] == v for k, v in report["environment"].items()),
                      "Environment drift")
                PROTOCOL["validate"](row["data"], workload, 1 if j < 3 else 30,
                                     0 if j < 3 else 5, receipt["dllSha256"])
            observed = PROTOCOL["summarize"](workload, batch)
            check(observed == report["results"][i], "Workload summary drift")
            require_pass.append(observed["withinProposedLocalEnvelope"])

    price = json.loads((folder / "price.json").read_bytes())
    check(price["packages"] == packages and len(price["pairs"]) == 8, "Price inventory drift")
    for i, pair in enumerate(price["pairs"]):
        for name in packages:
            for lane in ("scalar", "node"):
                for key in ("ms", "allocated"):
                    value = pair[name][lane][key]
                    check(type(value) in (float, int) and math.isfinite(value) and value > 0,
                          "Invalid price measurement")
        check(pair["order"] == ("original", "changed")[i % 2], "Price order drift")
        check(pair["first"] == ("control", "candidate")[(i + i // 4) % 2], "Pair order drift")
    score = runpy.run_path(str(BASE / "recursive-capacity-review/price.py"))["score"]
    summary = score(price["pairs"])
    check(summary == price["summary"], "Price summary drift")
    require_pass.extend(metric["passed"] for lane in summary.values()
                        for batch in lane for metric in batch.values())
    check(all(require_pass), "Local comparison outside observation limits")
    print("Verified 40 workload processes and eight price pairs under the local limits.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("folder", type=Path, nargs="?", default=HERE)
    verify(parser.parse_args().folder)
