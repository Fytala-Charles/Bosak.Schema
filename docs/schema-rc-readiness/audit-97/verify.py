"""Verify the stored .97 decision evidence, optionally against a local raw replay directory."""
# Copyright Fytala. SPDX-License-Identifier: Apache-2.0
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
from statistics import median

HERE = Path(__file__).resolve().parent


def read(name):
    return json.loads((HERE / name).read_bytes())


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def require(condition, label):
    if not condition:
        raise ValueError(label)


def verify(raw=None):
    frozen = read("FREEZE.json")
    cases = read("CASES.json")
    rows = cases["rows"]
    require(len(rows) == len({row[0] for row in rows}) == frozen["cases"] == 196, "case inventory")
    require(len({row[0].rsplit("/", 1)[0] for row in rows}) == frozen["groups"] == 178, "groups")
    counts = Counter((a, b) for _, _, _, a, b in rows)
    require(counts == {("match", "match"): 61, ("unsupported", "match"): 4,
                       ("unsupported", "unsupported"): 131}, "outcome transitions")
    require(cases["outputs"]["candidate"] == cases["outputs"]["reviewed"], "rebuilt replay")
    require(sum(read("REFUSALS.json")["reasons"].values()) == 131, "refusal counts")
    branch = read("BRANCH.json")
    require(len(branch["commits"]) == 88 and branch["commits"][-1]["commit"] == branch["head"], "range")
    changes = [c for c in branch["commits"] if c["source"]]
    require(len(changes) == 72 and all(c["tests"] and c["docs"] for c in changes), "companion changes")
    for name in ("API.json", "REBUILD-API.json"):
        api = read(name)
        require(api["oldTypes"] == api["newTypes"] == 55 and
                api["oldMembers"] == api["newMembers"] == 663 and
                not any(api[key] for key in ("added", "removed", "changed")), name)
    require(api["newInformationalVersion"].endswith("+" + branch["head"]), "reviewed revision")
    rebuild = read("REBUILD.json")
    require(rebuild["public"] == rebuild["package"] == 32376 and rebuild["internal"] == 2426
            and rebuild["failed"] == rebuild["skipped"] == 0, "test counts")
    bins = read("BINARIES.json")
    for lane, receipt, field in (
        ("beta11", "../BETA11-PUBLICATION.json", "schemaAssemblySha256"),
        ("candidate", "../FOLLOWUP97-QUALIFICATION.json", "assemblySha256"),
        ("reviewed", "REBUILD.json", "dllSha256"),
    ):
        require(bins[lane]["Bosak.Schema.dll"] == read(receipt)[field], lane)
        require({k: v for k, v in bins[lane].items() if k != "Bosak.Schema.dll"} ==
                {k: v for k, v in bins["beta11"].items() if k != "Bosak.Schema.dll"}, "runner or Core changed")
    for trial in read("TIMING.json").values():
        for lane, stats in trial["stats"].items():
            runs = [t for t in trial["runs"] if t["Lane"] == lane and t["Round"] > 0]
            require(len(runs) == 5 and median(t["WallMs"] for t in runs) == stats["medianMs"]
                    and median(t["PeakBytes"] for t in runs) == stats["medianPeakBytes"], "timing")
    if raw is not None:
        for name in ("MANIFEST", "REQUEST"):
            require(digest(raw / "frozen" / (name + ".json")) == frozen[name.lower()], name)
        manifest = json.loads((raw / "frozen/MANIFEST.json").read_bytes())
        for lane, column in (("beta11", 3), ("candidate", 4), ("reviewed", 4)):
            path = raw / (lane + ".json")
            require(digest(path) == cases["outputs"][lane], lane)
            for cell, case, result in zip(rows, manifest["cases"], json.loads(path.read_bytes()), strict=True):
                require(cell[:3] == [case["id"], case["feature"], case["expected"]] and
                        result["caseId"] == cell[0] and result["expected"] == cell[2], "case identity")
                expected = ("Valid", cell[2].title()) if cell[column] == "match" else ("Unsupported", None)
                for session in ("scalar", "node"):
                    require((result[session + "Compile"], result[session + "Assessment"]) == expected, cell[0])
    print("Schema audit evidence verified" + (" against raw replay" if raw else ""))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--raw", type=Path)
    verify(parser.parse_args().raw)
