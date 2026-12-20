"""Bind the local group redefinition replay to the restored local package and both test hosts."""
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
    prior = read(HERE.parent / "mixed-attribute-groups/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 88, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({key for key in outputs if outputs[key] != prior[key]} == {"audit196"}, "non-audit drift")
        rows = read(folder / "audit196.json")
        targets = {
            "MS-AttributeGroup2006-07-15/attgC006/attgC006.i": "Invalid",
            "MS-AttributeGroup2006-07-15/attgC007/attgC007.v": "Valid",
            "MS-AttributeGroup2006-07-15/attgC036/attgC036.v": "Valid",
            "MS-AttributeGroup2006-07-15/attgC038/attgC038.v": "Valid",
        }
        for key, expected in targets.items():
            row, = [r for r in rows if r["caseId"] == key]
            check(row["expected"] == expected.lower() and row["scalarCompile"] == row["nodeCompile"]
                  == "Valid" and row["scalarAssessment"] == row["nodeAssessment"] == expected, key)
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,597 results. Only attgC006, attgC007, attgC036 and attgC038 changed.")
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        child = runpy.run_path(str(HERE.parent / "child-attribute-wildcards/verify.py"))
        child["verify_attributes"](folder, payload)
        keys = runpy.run_path(str(HERE.parent / "local-key-scopes/verify.py"))
        prior_choice = runpy.run_path(str(HERE.parent / "single-complex-choice/verify.py"))
        prior_choice["verify_controls"](folder, payload, rows)
        imports = runpy.run_path(str(HERE.parent / "imported-string-unique/verify.py"))
        imports["verify_imports"](folder, payload)
        mixed = runpy.run_path(str(HERE.parent / "redefined-mixed-key/verify.py"))
        mixed["verify_rows"](folder, payload)
        keys["verify_scopes"](folder, payload)
        verify_choices(folder, payload, prior_choice["omitted"])
        verify_remaining(folder, payload)
        return outputs


def control_verdict(comparison, name, label):
    # Missing fixed attFix still needs a schema-supplied value on the nested owner.
    if name.startswith(("attgC006/", "attgC007/")) and "/plain/" not in name and label in ("probe-0", "probe-5", "probe-6"):
        return "Unsupported"
    return comparison[name][label]


def verify_choices(folder, payload, omitted):
    dossier = HERE.parent / "attribute-cases-review"
    tools = runpy.run_path(str(dossier / "replay.py"))
    groups = read(payload / "audit196.input.json")
    trials = list(tools["controls"](groups))
    tools["validate"](groups, trials)
    probes = list(omitted(trials, tools))
    check(len(probes) == 99, "type matrix")
    source = folder / "choices.input.json"
    source.write_text(json.dumps(trials + probes), encoding="utf-8")
    result = folder / "choices.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["prior"]["verify"](trials + probes, results)
    baseline = {r["id"]: r for r in read(dossier / "review.json")}
    comparison = read(dossier / "comparison.json")["results"]
    admitted = {f"{name}/choice/{kind}/{owner}" for name in ("attF003", "attJ008", "attMb008")
                for kind in ("original", "string") for owner in ("original", "inline")}
    admitted.update(("attMa001/choice/original/original", "attMa001/choice/original/named"))
    admitted.update(f"attgD005/groups/{kind}/mixed" for kind in ("facet", "int"))
    admitted.update(f"{case}/source/{kind}/original" for case in ("attgC006", "attgC007")
                    for kind in ("original", "string"))
    admitted.update(("attgC036/source/original/original", "attgC038/source/original/original"))
    for row in results[:630]:
        name, label = row["id"], row["caseId"]
        prior = baseline[name]
        old = prior["outcome"], prior.get("assessments", {}).get(label)
        now = row["scalarCompile"], row["scalarAssessment"]
        if name in admitted:
            check(old == ("Unsupported", None) and now == ("Valid", control_verdict(comparison, name, label)), name)
        else:
            check(now == old, f"unexpected change {name} {label} {now}")
    for row in results[630:]:
        name, mask = row["id"].split("/")
        now = row["scalarCompile"], row["scalarAssessment"]
        expected = comparison[name + "/choice/original/original"][row["caseId"]]
        check(now == (("Valid", expected) if "a" not in mask else ("Unsupported", None)), row["id"])
    check(len(results) == 1503, "choice inventory")
    print("Verified 630 attribute controls and 873 type substitutions.")


def verify_remaining(folder, payload):
    dossier = HERE.parent / "remaining-attribute-cases"
    tools = runpy.run_path(str(dossier / "qualify.py"))
    groups = read(payload / "audit196.input.json")
    trials = list(tools["controls"](groups))
    tools["validate"](groups, trials)
    source = folder / "remaining.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "remaining.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["prior"]["verify"](trials, results)
    baseline = {r["id"]: r for r in read(dossier / "review.json")}
    comparison = read(dossier / "comparison.json")["results"]
    admitted = {f"attgD005/groups/mixed/inline/{kind}" for kind in ("facet", "int")}
    admitted.update(f"attgC006/source/{kind}/{scope}" for kind in ("fixed", "plain") for scope in ("full", "minimal"))
    admitted.update(f"attgC007/{mode}/{kind}/full" for mode in ("source", "self") for kind in ("fixed", "plain"))
    admitted.update(f"{case}/source/{scope}" for case in ("attgC036", "attgC038") for scope in ("full", "reduced"))
    changes = 0
    for row in results:
        name, label = row["id"], row["caseId"]
        prior = baseline[name]
        old = prior["outcome"], prior.get("assessments", {}).get(label)
        now = row["scalarCompile"], row["scalarAssessment"]
        if name in admitted:
            check(old == ("Unsupported", None) and now == ("Valid", control_verdict(comparison, name, label)), f"{name} {label}")
            changes += 1
        else:
            check(now == old, f"unexpected change {name} {label} {now}")
    check(len(results) == 1476 and changes == 158, "remaining controls")
    print("Verified 1,476 observations including 116 new redefinition observations and 42 mixed cases.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "rgg-feed").glob("*.nupkg")
    cached, = (output / "rgg-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "rgg-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "rgg-consumer/bin" / project / "release"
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
