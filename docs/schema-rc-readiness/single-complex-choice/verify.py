"""Bind the single complex choice replay to the restored local package and both test hosts."""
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
    prior = read(HERE.parent / "local-key-scopes/package-replay.json")["outputs"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        check(len(changes) == 80, "unexpected differences from beta.12")
        folder = work / "broad"
        outputs = {p.stem: digest(p.with_suffix(".json")) for p in sorted(folder.glob("*.baseline"))}
        check(len(outputs) == 13 and outputs.keys() == prior.keys(), "run inventory drift")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "case inventory drift")
        check({key for key in outputs if outputs[key] != prior[key]} == {"audit196"}, "non-audit drift")
        rows = read(folder / "audit196.json")
        targets = {"MS-Attribute2006-07-15/attMa001/attMa001.i": "Invalid"}
        for key, expected in targets.items():
            row, = [r for r in rows if r["caseId"] == key]
            check(row["expected"] == expected.lower() and row["scalarCompile"] == row["nodeCompile"]
                  == "Valid" and row["scalarAssessment"] == row["nodeAssessment"] == expected, key)
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
        original = json.dumps(rows, indent=2).replace("\n", "\r\n").encode("utf-8")
        check(hashlib.sha256(original).hexdigest() == prior["audit196"], "other audit drift")
        print("Verified 1,597 results. Only attMa001 changed.")
        previous = runpy.run_path(str(HERE.parent / "string-switch-cta/verify.py"))
        previous["verify_groups"](folder, payload)
        child = runpy.run_path(str(HERE.parent / "child-attribute-wildcards/verify.py"))
        child["verify_attributes"](folder, payload)
        keys = runpy.run_path(str(HERE.parent / "local-key-scopes/verify.py"))
        verify_controls(folder, payload, rows)
        imports = runpy.run_path(str(HERE.parent / "imported-string-unique/verify.py"))
        imports["verify_imports"](folder, payload)
        mixed = runpy.run_path(str(HERE.parent / "redefined-mixed-key/verify.py"))
        mixed["verify_rows"](folder, payload)
        keys["verify_scopes"](folder, payload)
        verify_choices(folder, payload)
        return outputs


def verify_controls(folder, payload, rows):
    # Reconstruct the earlier refusal inventory to regenerate the same controls.
    review = HERE.parent / "remaining-68-review"
    original = {r["case"] for r in read(review / "review.json") if "case" in r}
    for row in rows:
        if row["caseId"] in original:
            row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                       scalarAssessment=None, nodeAssessment=None)
    tools = runpy.run_path(str(review / "replay.py"))
    selected = tools["remaining"](read(payload / "audit196.input.json"), rows)
    trials = list(tools["controls"](selected))
    source = folder / "strict.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "strict.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["verify"](trials, results)
    for group, verdict in (("attgC025", "Invalid"), ("attgC026", "Valid")):
        name = "string/MS-AttributeGroup2006-07-15/" + group
        row, = [r for r in results if r["id"] == name]
        check((row["scalarCompile"], row["scalarAssessment"]) == ("Valid", verdict), name)
        row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                   scalarAssessment=None, nodeAssessment=None)
    for group, verdict in (("attF003", "Valid"), ("attJ008", "Invalid"), ("attMb008", "Valid")):
        name = "string/MS-Attribute2006-07-15/" + group
        row, = [r for r in results if r["id"] == name]
        check((row["scalarCompile"], row["scalarAssessment"]) == ("Valid", verdict), name)
        row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                   scalarAssessment=None, nodeAssessment=None)
    previous = json.dumps(results, indent=2).replace("\n", "\r\n").encode("utf-8")
    check(hashlib.sha256(previous).hexdigest() == "d391e2b08d479a168767fcda2231f6030deeb73ecb1e9928a560ca08483bcf22",
          "other strict controls changed")
    print("Verified 309 historical controls including five string variants.")
    dossier = HERE.parent / "wildcard-attribute-group-review"
    tools = runpy.run_path(str(dossier / "replay.py"))
    groups = read(payload / "audit196.input.json")
    trials = list(tools["controls"](groups))
    tools["validate"](groups, trials)
    source = folder / "catalog.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "catalog.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["prior"]["verify"](trials, results)
    changed = {}
    for row in results:
        name, label = row["id"], row["caseId"]
        if not name.endswith(tools["WILD"]) or "/list/" not in name:
            continue
        library, _, maximum, *_ = name.split("/")
        valid = set()
        if library in ("both", "local"):
            valid.add("local")
        if library in ("both", "foreign"):
            valid.update(("foreign", "foreign-string"))
        if library == "both" and maximum == "10":
            valid.update(("pair", "reverse", "ten", tools["WILD"] + "/wildG010.v"))
        check(row["scalarCompile"] == "Valid" and
              row["scalarAssessment"] == ("Valid" if label in valid else "Invalid"), name + " " + label)
        changed.setdefault(name, set()).add(label)
        row.update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                   scalarAssessment=None, nodeAssessment=None)
    check(len(changed) == 8 and all(len(labels) == 14 for labels in changed.values()), "catalog changes")
    original = json.dumps(results, indent=2).replace("\n", "\r\n").encode("utf-8")
    check(hashlib.sha256(original).hexdigest() == "12e5989dd50c43c9442804dbecf83d9c489f8f3b9bf0ca858bfefdd7218a6745", "catalog replay drift")
    print("Verified 3,800 observations including eight newly compiled wildcard variants.")
    dossier = HERE.parent / "identity-constraint-review"
    tools = runpy.run_path(str(dossier / "replay.py"))
    groups = read(payload / "audit196.input.json")
    trials = list(tools["controls"](groups))
    tools["validate"](groups, trials)
    source = folder / "identity.input.json"
    source.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "identity.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(source), str(result), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(result)
    tools["prior"]["verify"](trials, results)
    baseline = {r["id"]: r for r in read(dossier / "review.json")}
    targets = {f"{group}/{form}/original/original" for group in ("idL085", "idL087", "idL088")
               for form in ("source", "named")}
    changed = set()
    for row in results:
        name, label = row["id"], row["caseId"]
        prior = baseline[name]
        old = prior["outcome"], prior.get("assessments", {}).get(label)
        now = row["scalarCompile"], row["scalarAssessment"]
        if name in ("idL054/source/original/original", "idL054/source/original/4"):
            check(now == ("Valid", "Valid"), name)
        elif name.startswith(("idG019/", "idZ006/source/", "idZ006/outer-only/")) or name in ("idH030/source/original/original", "idF029/source/original/original"):
            check(old == ("Unsupported", None) and now == ("Valid", "Valid"), name)
            changed.add((name, label))
        elif name in targets:
            group, form, *_ = name.split("/")
            selects_children = group != "idL088" and form == "source"
            invalid = selects_children or label in ("missing", "duplicate")
            check(old == ("Unsupported", None) and now == ("Valid", "Invalid" if invalid else "Valid"),
                  f"{name} {label} {now}")
            changed.add((name, label))
        else:
            check(now == old, f"unexpected change {name} {label} {now}")
    check(len(results) == 478 and len(changed) == 50, "identity control drift")
    print("Verified 478 observations with four newly compiled idZ006 variants.")


def omitted(trials, tools):
    from copy import deepcopy
    from itertools import product
    from xml.dom import minidom

    for trial in trials:
        name = trial["id"].split("/")[0]
        if name not in ("attF003", "attJ008", "attMb008") or not trial["id"].endswith("/choice/original/original"):
            continue
        uri = trial["rootUri"]
        doc = minidom.parseString(trial["documents"][uri])
        uses = [a for a in tools["elements"](doc, "attribute") if a.hasAttribute("name") and
                not a.hasAttribute("type")]
        check(len(uses) == (4 if name == "attJ008" else 2), name)
        for mask in product("osa", repeat=len(uses)):
            variant = deepcopy(trial)
            variant["id"] = name + "/" + "".join(mask)
            for attr, kind in zip(uses, mask, strict=True):
                if attr.hasAttribute("type"):
                    attr.removeAttribute("type")
                if kind != "o":
                    attr.setAttribute("type", "xsd:string" if kind == "s" else "xsd:anySimpleType")
            if set(mask) != {"o"}:
                variant["documents"][uri] = doc.toxml()
            yield variant


def verify_choices(folder, payload):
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
    admitted = {f"{name}/choice/string/{owner}" for name in ("attF003", "attJ008", "attMb008")
                for owner in ("original", "inline")}
    admitted.update(("attMa001/choice/original/original", "attMa001/choice/original/named"))
    for row in results[:630]:
        name, label = row["id"], row["caseId"]
        prior = baseline[name]
        old = prior["outcome"], prior.get("assessments", {}).get(label)
        now = row["scalarCompile"], row["scalarAssessment"]
        if name in admitted:
            check(old == ("Unsupported", None) and now == ("Valid", comparison[name][label]), name)
        else:
            check(now == old, f"unexpected change {name} {label} {now}")
    for row in results[630:]:
        name, mask = row["id"].split("/")
        now = row["scalarCompile"], row["scalarAssessment"]
        expected = comparison[name + "/choice/original/original"][row["caseId"]]
        check(now == (("Valid", expected) if set(mask) == {"s"} else ("Unsupported", None)), row["id"])
    check(len(results) == 1503, "choice inventory")
    print("Verified 630 attribute controls and 873 type substitutions.")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    package, = (output / "scc-feed").glob("*.nupkg")
    cached, = (output / "scc-cache/bosak.schema").glob("*/*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "scc-consumer/obj" / project / "project.assets.json")
    version = cached.parent.name
    check(package.name == f"Bosak.Schema.{version}.nupkg", "Package version drift")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "scc-consumer/bin" / project / "release"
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
