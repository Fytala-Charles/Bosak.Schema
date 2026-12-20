"""Bind the strict singleton replay to the restored local package and both test hosts."""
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
    prior = read(HERE.parent / "child-attribute-wildcards/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 68, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({key for key in outputs if outputs[key] != prior[key]} == {"audit196"}, "non-audit drift")
        rows = read(folder / "audit196.json")
        targets = {
            "MS-Wildcards2006-07-15/wildH008/wildH008.i": "Invalid",
            "MS-Wildcards2006-07-15/wildG036/wildG036.i": "Invalid",
            "MS-Wildcards2006-07-15/wildG021/wildG021.v": "Valid",
            "MS-Wildcards2006-07-15/wildG008/wildG008.i": "Invalid",
            "MS-Additional2006-07-15/addB037/addB037.i": "Invalid",
        }
        for key, expected in targets.items():
            row, = [r for r in rows if r["caseId"] == key]
            check(row["expected"] == expected.lower() and row["scalarCompile"] == row["nodeCompile"]
                  == "Valid" and row["scalarAssessment"] == row["nodeAssessment"] == expected, key)
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,597 results. Only the five targeted strict wildcard cases changed.")
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        child = runpy.run_path(str(HERE.parent / "child-attribute-wildcards/verify.py"))
        child["verify_attributes"](folder, payload)
        verify_singletons(folder, payload, rows)
        return outputs


def verify_singletons(folder, payload, prior_rows):
    review = HERE.parent / "remaining-68-review"
    tools = runpy.run_path(str(review / "replay.py"))
    selected = tools["remaining"](read(payload / "audit196.input.json"), prior_rows)
    trials = list(tools["controls"](selected))
    prior = {r["id"]: r for r in read(review / "review.json") if "assessments" in r}
    check(len(prior) == len(trials) == 45 and set(prior) == {g["id"] for g in trials}, "control inventory")
    source = folder / "strict.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "strict.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    rows = read(result)
    tools["verify"](trials, rows)
    check(len(rows) == 309, "probe inventory")
    accepted = {"wildG021": {"wildG021.v", "bar"}, "wildG008": {"bar"}, "addB037": {"string"}}
    changed = valid = 0
    for row in rows:
        mode, _, group = row["id"].split("/", 2)
        case = row["caseId"]
        old = prior[row["id"]]
        expected = old["outcome"], old["assessments"][case]
        if mode in {"original", "strict-any"}:
            check(expected == ("Unsupported", None), "prior strict outcome")
            passed = case.split("/")[-1] in accepted.get(group, set())
            expected = "Valid", "Valid" if passed else "Invalid"
            changed += 1
            valid += passed
        check((row["scalarCompile"], row["scalarAssessment"]) == expected, f"{row['id']} {case}")
    check((changed, valid) == (90, 8), "strict wildcard admissions")
    print("Verified 309 controls, including 90 newly assessed strict wildcard observations.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "sw-feed").glob("*.nupkg")
    cached, = (output / "sw-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "sw-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "sw-consumer/bin" / project / "release"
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
