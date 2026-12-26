"""Check the original repeating group and replay all earlier gains."""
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
KEY = "suntest/xsd003a"
duration = runpy.run_path(str(HERE.parent / "duration-library/verify.py"))


prior = runpy.run_path(str(HERE.parent / "group-restriction/verify.py"))


singleton = runpy.run_path(str(HERE.parent / "singleton-group-redefine/verify.py"))


union = runpy.run_path(str(HERE.parent / "fixed-idrefs-union/verify.py"))


def check_tree(folder, payload, rows, outputs):
    previous = read(HERE.parent / "fixed-idrefs-union/package-replay.json")["outputs"]
    check({k for k in outputs if outputs[k] != previous[k]} == {"audit196"}, "non-audit drift")
    target, = [r for r in rows if r["id"] == KEY]
    check(target["caseId"] == KEY + "/xsd003a.v00" and target["expected"] == "valid" and
          target["scalarCompile"] == target["nodeCompile"] == "Valid" and
          target["scalarAssessment"] == target["nodeAssessment"] == "Valid", "original repeating group")
    for mode in ("scalar", "node"):
        check(Counter(r[mode + "Assessment"] for r in rows) == {"Valid": 122, "Invalid": 74},
              "audit inventory")
    check(all(r["scalarAssessment"] == r["nodeAssessment"] == r["expected"].capitalize()
              for r in rows), "original verdict mismatch")
    before = [dict(r) for r in rows]
    before[rows.index(target)].update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                                     scalarAssessment=None, nodeAssessment=None)
    encoded = json.dumps(before, indent=2).replace("\n", "\r\n").encode("utf-8")
    check(hashlib.sha256(encoded).hexdigest() == previous["audit196"], "other audit drift")
    print("Verified 1,596 unchanged results and the xsd003a gain.")

    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == KEY]
    variants = {
        "empty": ("", "Valid"),
        "siblings": ("<root/>" * 15, "Valid"),
        "nested": ("<root foo:gAtt='v'><root/></root>", "Valid"),
        "all-attributes": ("<root foo:gAtt='v'/>" * 15, "Valid"),
        "too-wide": ("<root/>" * 16, "Unsupported"),
        "combined-limit": ("<root>" + "<root/>" * 14 + "</root><root/>", "Unsupported"),
        "too-deep": ("<root><root><root/></root></root>", "Unsupported"),
        "namespace": ("<root xmlns=''/>", "Invalid"),
        "attribute": ("<root gAtt='x'/>", "Invalid"),
        "nested-name": ("<root><other/></root>", "Invalid"),
        "text": ("<root>bad</root>", "Invalid"),
    }
    cases = [dict(id=label, expected="probe",
                  instance=f'<root xmlns="foo" xmlns:foo="foo" foo:gAtt="top">{body}</root>')
             for label, (body, _) in variants.items()]
    path = folder / "tree.input.json"
    path.write_text(json.dumps([dict(source, original=False, cases=cases)]), encoding="utf-8")
    output = folder / "tree.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(path), str(output), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(output)
    check(len(results) == len(variants) and {r["caseId"] for r in results} == variants.keys(), "control inventory")
    for row in results:
        check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
              row["scalarAssessment"] == row["nodeAssessment"] == variants[row["caseId"]][1], str(row))
    print("Verified 11 recursive group controls.")
    return before


def verify(payload):
    frozen = runpy.run_path(str(HERE.parent / "order-amounts/frozen.py"))
    outputs = frozen["verify"](payload, next_gain=duration["check_duration"], additional_gains=(check_tree, union["check_union"], singleton["check_singleton"], prior["check_group"]))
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
    version = "0.57.0-alpha.103.local"
    package = output / "rg103-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "rg103-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "rg103-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "rg103-consumer/bin" / project / "release"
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
