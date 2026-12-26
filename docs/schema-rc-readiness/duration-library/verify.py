"""Verify the duration library and replay the prior order checks."""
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
KEY = "MS-DataTypes2006-07-15/duration029_1997"


def check_duration(folder, payload, rows, outputs):
    previous = read(HERE.parent / "order-amounts/package-replay.json")["outputs"]
    check({k for k in outputs if outputs[k] != previous[k]} == {"audit196"}, "non-audit drift")
    target, = [r for r in rows if r["id"] == KEY]
    check(target["caseId"] == KEY + "/duration029_1997.i" and target["expected"] == "invalid" and
          target["scalarCompile"] == target["nodeCompile"] == "Valid" and
          target["scalarAssessment"] == target["nodeAssessment"] == "Invalid", "original duration")
    for mode in ("scalar", "node"):
        check(Counter(r[mode + "Assessment"] for r in rows) == {"Valid": 119, "Invalid": 73, None: 4},
              "audit inventory")
    before = [dict(r) for r in rows]
    before[rows.index(target)].update(scalarCompile="Unsupported", nodeCompile="Unsupported",
                                     scalarAssessment=None, nodeAssessment=None)
    encoded = json.dumps(before, indent=2).replace("\n", "\r\n").encode("utf-8")
    check(hashlib.sha256(encoded).hexdigest() == previous["audit196"], "other audit drift")
    print("Verified 1,596 unchanged results and the duration029_1997 gain.")

    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == KEY]
    uri = source["rootUri"]
    schema = source["documents"][uri]
    sample = source["cases"][0]["instance"]
    variants = {"P1Y2M3DT": "Invalid", "P1Y2M3DT1H": "Valid", "PT0S": "Valid",
                "P": "Invalid", "-PT0.5S": "Valid", "PT": "Invalid"}
    cases = [dict(id=value, instance=sample.replace("P1Y2M3DT", value), expected="probe") for value in variants]
    trials = [dict(source, original=False, id=label, documents={uri: text}, cases=cases)
              for label, text in (("original", schema), ("no-default", schema.replace(' finalDefault="restriction"', '')))]
    path = folder / "library.input.json"
    path.write_text(json.dumps(trials), encoding="utf-8")
    output = folder / "library.output.json"
    subprocess.run(["dotnet", str(folder / "Compare.dll"), str(path), str(output), "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(output)
    check(len(results) == 12 and {(r["id"], r["caseId"]) for r in results} ==
          {(g["id"], value) for g in trials for value in variants}, "library controls")
    for row in results:
        check(row["scalarCompile"] == row["nodeCompile"] == "Valid" and
              row["scalarAssessment"] == row["nodeAssessment"] == variants[row["caseId"]], str(row))
    print("Verified 12 duration controls with and without the schema default.")
    return before


def verify(payload):
    frozen = runpy.run_path(str(HERE.parent / "order-amounts/frozen.py"))
    outputs = frozen["verify"](payload, next_gain=check_duration)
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
    version = "0.57.0-alpha.99.local"
    package = output / "dl99-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "dl99-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "dl99-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "dl99-consumer/bin" / project / "release"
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
