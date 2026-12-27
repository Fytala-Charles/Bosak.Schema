"""Measure or recheck the two pinned Schema packages under matched recursive workloads."""
# Copyright 2026 Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
import json
import math
from pathlib import Path
import runpy
import shutil
import statistics
import subprocess
import tempfile
from xml.etree import ElementTree

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
TOOLS = runpy.run_path(str(BASE / "path-memory/measure.py"))
MODES = [("control", False, 3), ("candidate", False, 3),
         ("candidate", True, 3), ("candidate", True, 4)]
LANES = ["scalar", "node"]


def check(ok, message):
    if not ok:
        raise ValueError(message)


def schedule():
    for index in range(4):
        for mode in MODES[index:] + MODES[:index]:
            for lane in LANES if index % 2 == 0 else reversed(LANES):
                yield (index + 1, *mode, lane)


def validate(row, expected):
    identity = tuple(row[k] for k in ("round", "package", "enabled", "steps", "lane"))
    check(identity == expected and type(row["enabled"]) is bool, "Workload order drift")
    root = ElementTree.fromstring(row["xml"])
    check(root.tag == "quantity" and len(list(root.iter())) == 18 and
          len(list(root.iter("bundle"))) == 3 and row["leaves"] == 14, "Shape drift")
    items = root.findall("./" + "bundle/" * (row["steps"] - 1) + "item")
    check([n.text for n in items] == list(map(str, range(1, 15))), "Leaf drift")
    check(type(row["frequency"]) is int and row["frequency"] > 0, "Invalid clock")
    check(len(row["samples"]) == 30, "Incomplete measurements")
    for sample in row["samples"]:
        check(len(sample) == 4 and all(type(v) is int and v >= 0 for v in sample)
              and sum(sample) > 0, "Invalid phase timing")


def summarize(report):
    for name, (_, dossier) in TOOLS["PINS"].items():
        receipt = json.loads((BASE / dossier / "package-replay.json").read_bytes())
        expected = dict(receipt["dependencies"])
        expected["Bosak.Schema.dll"] = receipt["dllSha256"]
        check(report["hashes"][name] == expected, "Package drift")
    rows = report["runs"]
    for row, expected in zip(rows, schedule(), strict=True):
        validate(row, expected)
    for field in ("runtime", "serverGc", "frequency"):
        check(len({row[field] for row in rows}) == 1, "Environment drift")
    for steps in (3, 4):
        check(len({row["xml"] for row in rows if row["steps"] == steps}) == 1, "Input drift")
    for name, enabled, steps in MODES:
        for lane in LANES:
            samples = [sample for r in rows if (r["package"], r["enabled"], r["steps"], r["lane"])
                       == (name, enabled, steps, lane) for sample in r["samples"]]
            scale = 1000 / rows[0]["frequency"]
            total = sorted(sum(sample) * scale for sample in samples)
            p95 = total[math.ceil(0.95 * len(total)) - 1]
            print(name, enabled, steps, lane, len(total),
                  *(round(v, 3) for v in [statistics.median(total), p95,
                    *[statistics.median(column) * scale for column in zip(*samples)]]))


def measure(args, work):
    hashes, plan, host = TOOLS["build"](work, args, HERE / "Client.cs.txt")
    rows = []
    for identity in schedule():
        repeat, name, enabled, steps, lane = identity
        for file in hashes[name]:
            shutil.copyfile(getattr(args, name) / file, host / file)
        TOOLS["verify"](host, name)
        row = json.loads(subprocess.check_output(
            ["dotnet", str(host / "Memory.dll"), str(plan), lane, str(enabled), str(steps)],
            cwd=host, timeout=300))
        row.update(package=name, round=repeat)
        validate(row, identity)
        rows.append(row)
        print(len(rows), *identity, flush=True)
    return dict(hashes=hashes, runs=rows)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--control", type=Path)
    parser.add_argument("--candidate", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    if args.save or args.control or args.candidate:
        if not (args.save and args.control and args.candidate) or args.save.exists():
            parser.error("Provide both package folders and a fresh output filename")
        with tempfile.TemporaryDirectory() as tmp:
            report = measure(args, Path(tmp))
        summarize(report)
        with args.save.open("x", encoding="utf-8", newline="\n") as out:
            json.dump(report, out, separators=(",", ":"))
            out.write("\n")
    else:
        summarize(json.loads((HERE / "results.json").read_bytes()))
