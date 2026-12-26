"""Check the original fixed union and replay all earlier gains."""
import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import runpy
import subprocess
import zipfile

HERE = Path(__file__).resolve().parent
order = runpy.run_path(str(HERE.parent / "order-amounts/verify.py"))
read, check, helpers, DLL = (order[k] for k in ("read", "check", "helpers", "DLL"))
KEY = "MS-SimpleType2006-07-15/stE071"
duration = runpy.run_path(str(HERE.parent / "duration-library/verify.py"))


prior = runpy.run_path(str(HERE.parent / "group-restriction/verify.py"))


singleton = runpy.run_path(str(HERE.parent / "singleton-group-redefine/verify.py"))


def check_union(folder, payload, rows, outputs):
    previous = read(HERE.parent / "singleton-group-redefine/package-replay.json")["outputs"]
    check({k for k in outputs if outputs[k] != previous[k]} == {"audit196"}, "non-audit drift")
    target, = [r for r in rows if r["id"] == KEY]
    check(target["caseId"] == KEY + "/stE071.i" and target["expected"] == "invalid" and
          target["scalarCompile"] == target["nodeCompile"] == "Valid" and
          target["scalarAssessment"] == target["nodeAssessment"] == "Invalid", "original union")
    for mode in ("scalar", "node"):
        check(Counter(r[mode + "Assessment"] for r in rows) == {"Valid": 121, "Invalid": 74, None: 1},
              "audit inventory")
    before = [dict(r) for r in rows]
    before[rows.index(target)].update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                                     scalarAssessment=None, nodeAssessment=None)
    encoded = json.dumps(before, indent=2).replace("\n", "\r\n").encode("utf-8")
    check(hashlib.sha256(encoded).hexdigest() == previous["audit196"], "other audit drift")
    print("Verified 1,596 unchanged results and the stE071 gain.")

    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == KEY]
    uri = source["rootUri"]
    schema = source["documents"][uri]
    trials = {
        "list": (schema, {"a b c": "Invalid", " a  b ": "Invalid", "": "Unsupported"}),
        "integer": (schema.replace('fixed="a b"', 'fixed="42"'), {"+0042": "Valid", "41": "Invalid"}),
        "calendar": (schema.replace('fixed="a b"', 'fixed="2001-02"'),
                     {"2001-02": "Valid", "2001-03": "Invalid"}),
        "string": (schema.replace("xsd:gYearMonth xsd:IDREFS xsd:long", "xsd:string xsd:IDREFS"),
                   {"a b": "Valid"}),
    }
    groups, expected = [], {}
    for label, (document, variants) in trials.items():
        cases = []
        for i, (value, result) in enumerate(variants.items()):
            key = f"{label}-{i}"
            cases.append(dict(id=key, expected="probe", instance=f"<root>{value}</root>"))
            expected[label, key] = result
        groups.append(dict(source, id=label, original=False, documents={uri: document}, cases=cases))
    path = folder / "union.input.json"
    path.write_text(json.dumps(groups), encoding="utf-8")
    output = folder / "union.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(path), str(output), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(output)
    check(len(results) == len(expected) and
          {(r["id"], r["caseId"]) for r in results} == expected.keys(), "control inventory")
    for row in results:
        check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
              row["scalarAssessment"] == row["nodeAssessment"] == expected[row["id"], row["caseId"]], str(row))
    print("Verified 8 fixed union controls.")
    return before


def verify(payload):
    frozen = runpy.run_path(str(HERE.parent / "order-amounts/frozen.py"))
    outputs = frozen["verify"](payload, next_gain=duration["check_duration"], additional_gains=(check_union, singleton["check_singleton"], prior["check_group"]))
    history = order["history"]
    fixture = order["original_order"]
    order["inheritance"]["verify_orders"](payload, order_fixture=fixture)
    order["verify_includes"](payload)
    history["verify_selection"](payload, order_fixture=fixture)
    history["history"]["verify_items"](payload, order_fixture=fixture)
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.102.local"
    package = output / "iu102-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "iu102-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "iu102-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "iu102-consumer/bin" / project / "release"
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
