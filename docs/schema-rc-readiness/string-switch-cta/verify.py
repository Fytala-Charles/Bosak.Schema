"""Bind the string switch replay to the restored local package and both test hosts."""
import argparse
import hashlib
import json
from pathlib import Path
import zipfile

import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
helpers = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
read, check = helpers["read"], helpers["check"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def verify(payload):
    prior = read(HERE.parent / "numeric-message-cta/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 61, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({k for k in outputs if outputs[k] != prior[k]} == {"audit196"}, "non-audit drift")
        rows = read(folder / "audit196.json")
        targets = {
            "CTA/cta0044/cta0044.n01": "Invalid",
            "CTA/cta0044/cta0044.v01": "Valid",
        }
        for key, expected in targets.items():
            row, = [r for r in rows if r["caseId"] == key]
            check(row["expected"] == expected.lower() and row["scalarCompile"] == row["nodeCompile"]
                  == "Valid" and row["scalarAssessment"] == row["nodeAssessment"] == expected, key)
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
        # Reconstruct the prior Windows runner output by undoing just these two admissions.
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,597 results. Only cta0044 changed since the numeric checkpoint.")
        verify_groups(folder, payload)
        return outputs


def verify_groups(folder, payload):
    previous = runpy.run_path(str(HERE.parent / "repeated-inner-count/verify.py"))
    previous["verify_groups"](folder, payload)
    review = runpy.run_path(str(HERE.parent / "cta-pair-review/replay.py"))
    original = read(payload / "audit196.input.json")
    trials = list(review["variants"](original))
    review["validate_inputs"](trials, original)
    source = folder / "groups.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "groups.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    rows = read(result)
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    switched = 0
    for (group, case), row in zip(cases, rows, strict=True):
        if group.startswith("reduced/") or not group.endswith(review["SWITCH"]):
            continue
        wrapper, namespace, policy, mode, _ = group.split("/", 4)
        if mode == "base":
            continue
        check(review["outcomes"](group, case) == ("Unsupported", None), group)
        label = case["id"]
        if label.startswith("CTA/"):
            if wrapper != "wrapped" or namespace == "absolute":
                label = "unmatched-root"
            else:
                label = "true-r" if label.endswith(".v01") else "false-r"
        valid = {
            "choose": {"true", "true-r", "false", "fallback", "absent"},
            "fixed-t": {"true", "true-r", "wrong-f"},
            "fixed-f": {"false", "wrong-t"},
            "unused": {"true", "true-r", "false", "false-r", "wrong-t", "wrong-f", "empty", "fallback", "absent"},
        }[mode]
        if policy == "allow" and mode in {"fixed-f", "choose"}:
            valid.add("false-r")
        expected = "Valid" if label in valid else "Invalid"
        check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
              row["scalarAssessment"] == row["nodeAssessment"] == expected, f"{group} {case['id']}")
        switched += 1
        row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                   scalarAssessment=None, nodeAssessment=None)
    check(switched == 768, "switch admissions")
    changed = 0
    for (group, case), row in zip(cases, rows, strict=True):
        if group.startswith("reduced/") or not group.endswith(review["NUMERIC"]):
            continue
        wrapper, particle, attribute, selection, _ = group.split("/", 4)
        if particle.startswith("decimal") and selection != "base":
            check(review["outcomes"](group, case) == ("Unsupported", None), group)
            label = case["id"]
            valid = (label == "present" or label == "two" and attribute == "integer" or
                     label == "repeat" and particle == "decimal" or
                     label in {"absent", "zero"} and selection != "required" or
                     label in {"one", "lexical"} and selection == "unused")
            if label.startswith("CTA/"):
                valid = (wrapper in {"repeat", "bounded"} and particle == "decimal" and
                         (selection == "unused" or selection == "choose" and label.endswith(".v01")))
            expected = "Valid" if valid else "Invalid"
            check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
                  row["scalarAssessment"] == row["nodeAssessment"] == expected,
                  f"{group} {label}")
            changed += 1
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
    check(changed == 576, "control admissions")
    # Verify all identities and the remaining outcomes against the frozen investigation.
    review["verify"](trials, rows)
    print("Verified 2,520 CTA observations.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "scta-feed").glob("*.nupkg")
    cached, = (output / "scta-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "scta-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "scta-consumer/bin" / project / "release"
    with zipfile.ZipFile(package) as archive:
        library = archive.read("lib/net10.0/Bosak.Schema.dll")
        check(archive.read("NUGET_README.md") == (root / "docs/NUGET_README.md").read_bytes(), "Package guide")
    for path in (root / DLL, host / DLL.name,
                 root / "tests" / project / "bin/Release/net10.0" / DLL.name,
                 root / "tests/Bosak.Schema.Tests/bin/Release/net10.0" / DLL.name):
        check(path.read_bytes() == library, f"Assembly mismatch {path.name}")
    dependencies = {p.name: digest(p) for p in sorted(host.glob("Bosak.X*.dll"))}
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]["binaries"]
    check(len(dependencies) == 9 and all(pin[k] == v for k, v in dependencies.items()), "Core payload drift")
    return {"package": package.name, "archiveSha256": digest(package),
            "dllSha256": digest(host / DLL.name), "dependencies": dependencies}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    identity = package_identity(helpers["ROOT"])
    identity["outputs"] = verify(args.payload.resolve())
    check(package_identity(helpers["ROOT"]) == {k: v for k, v in identity.items() if k != "outputs"},
          "Package identity changed during replay")
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as receipt:
            json.dump(identity, receipt, indent=2)
            receipt.write("\n")
    else:
        saved = read(HERE / "package-replay.json")
        for key in ("package", "dependencies", "outputs"):
            check(identity[key] == saved[key], "Replay drift " + key)
        print("Original archive reproduced:", identity["archiveSha256"] == saved["archiveSha256"])
    print("Package identity verified", identity["dllSha256"])
