"""Verify required ITEM description inheritance and the earlier purchase order controls."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
history = runpy.run_path(str(HERE.parent / "buyer-choice/verify.py"))
items = runpy.run_path(str(HERE.parent / "item-extensions-review/replay.py"))
review = runpy.run_path(str(HERE.parent / "assert019-review/replay.py"))
read, check, helpers, DLL = (history[k] for k in ("read", "check", "helpers", "DLL"))


def verify_orders(payload):
    saved = read(review["HERE"] / "review.json")
    review["validate"](saved)
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    expected = {r["id"]: r for r in saved[1:]}
    buyer, = [t for t in trials if t["id"] == "buyer"]
    check(expected["buyer"]["outcome"] == "Unsupported", "previous buyer")
    # Use the independent sequence-only control for the personal name.
    record = dict(expected["buyer/sequence"], id="buyer")
    record["assessments"] = dict(record["assessments"], company="Valid")
    record["values"] = dict(record["values"], company=["String/ACME"])
    expected["buyer"] = record
    for case, children, values in (
        ("middle", "<fName>A</fName><middlName> B </middlName><lName>C</lName>", ["A", " B ", "C"]),
        ("blank", "<Establishment/>", [""]),
        ("wrong-order", "<lName/><fName/>", None),
        ("mixed", "<fName/><lName/><Establishment/>", None),
        ("duplicate", "<Establishment/><Establishment/>", None),
        ("foreign", "<Establishment xmlns='urn:other'/>", None),
    ):
        buyer["cases"].append(dict(id=case, instance=f"<buyer>{children}</buyer>", expected="probe"))
        record["assessments"][case] = "Invalid" if values is None else "Valid"
        if values is not None:
            record["values"][case] = ["String/" + value for value in values]


    key = "single/SHORT_ITEM_DEFN"
    check(expected[key]["outcome"] == "Unsupported", key)
    expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None,
                         assessments=dict(plain="Valid", short="Valid", long="Invalid",
                                          negative="Invalid", zero="Invalid"))
    key = "single/LONG_ITEM_DEFN"
    check(expected[key]["outcome"] == "Unsupported", key)
    expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None,
                         assessments=dict(plain="Invalid", short="Invalid", long="Valid",
                                          negative="Invalid", zero="Invalid"))
    verify_trials(payload, review, trials, expected, 68, 270, 10, 18, review["prior"]["typed_reads"])


def verify_items(payload, *, order_fixture=None):
    saved = read(items["HERE"] / "review.json")
    items["validate"](saved)
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == items["KEY"]]
    trials = list(items["controls"](source))
    expected = {r["id"]: r for r in saved[1:]}
    if order_fixture is not None:
        expected["fixture"] = order_fixture(source, trials, expected)
    key = "both/short"
    check(expected[key]["outcome"] == "Unsupported", key)
    expected[key] = dict(expected["both/flat-short"], id=key)
    key = "both/long"
    check(expected[key]["outcome"] == "Unsupported", key)
    expected[key] = dict(expected["both/flat-long"], id=key)
    verify_trials(payload, items, trials, expected, 31, 811, 96, 129, items["typed_reads"])


def verify_trials(payload, suite, trials, expected, catalogs, observations, exports, values, reader):
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
        check(digest(payload / "audit196.input.json") == pin["runs"]["audit196"]["inputSha256"], "audit input")
        for name, sha in pin["binaries"].items():
            if name == DLL.name:
                shutil.copyfile(helpers["ROOT"] / DLL, work / name)
            else:
                check(digest(payload / name) == sha, name)
                shutil.copyfile(payload / name, work / name)
        (work / "trials.json").write_text(json.dumps(trials), encoding="utf-8")
        rows = suite["compare"](work, "trials.json", "results.json")
        suite["verify"](trials, rows)
        check(len(trials) == catalogs and len(rows) == len({(r["id"], r["caseId"]) for r in rows}) == observations,
              "trial inventory")
        for row in rows:
            expected_row = expected[row["id"]]
            check(row["scalarCompile"] == expected_row["outcome"] and
                  row["scalarAssessment"] == expected_row["assessments"][row["caseId"]], str(row))
        probes, ordered = [], {}
        traces = suite["trace"](trials, work)
        for trial, trace in zip(trials, traces, strict=True):
            key = trial["id"]
            record = expected[key]
            check(all(record[k] == trace[k] for k in ("id", "outcome", "reason", "phase")), key)
            if "values" in record:
                probes.append(dict(trial, cases=[c for c in trial["cases"] if c["id"] in record["values"]]))
                ordered.update({key + "/" + c: v for c, v in record["values"].items()})
        check(len(ordered) == exports and sum(map(len, ordered.values())) == values, "typed inventory")
        check(reader(probes, work) == ordered, "typed values")
    print(f"Verified {observations} observations, {values} values and {exports} exports per session.")


def verify(payload):
    verify_items(payload)
    verify_orders(payload)
    outputs = history["history"]["verify"](payload)
    check(outputs == read(HERE.parent / "item-attributes/package-replay.json")["outputs"], "frozen output drift")
    print("Verified all 1,597 frozen outcomes against the item-attributes package.")
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.88.local"
    package = output / "ld88-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ld88-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ld88-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ld88-consumer/bin" / project / "release"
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
