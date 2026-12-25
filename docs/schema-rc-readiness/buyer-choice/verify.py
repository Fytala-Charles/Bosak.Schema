"""Verify the bounded sequence choice against the purchase order and wildcard receipts."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
history = runpy.run_path(str(HERE.parent / "open022/verify.py"))
review = runpy.run_path(str(HERE.parent / "assert019-review/replay.py"))
read, check, helpers, DLL = (history[k] for k in ("read", "check", "helpers", "DLL"))


def verify_buyer(payload):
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
        (work / "buyer.json").write_text(json.dumps(trials), encoding="utf-8")
        rows = review["compare"](work, "buyer.json", "results.json")
        review["verify"](trials, rows)
        check(len(trials) == 68 and len(rows) == len({(r["id"], r["caseId"]) for r in rows}) == 270,
              "buyer inventory")
        for row in rows:
            expected_row = expected[row["id"]]
            check(row["scalarCompile"] == expected_row["outcome"] and
                  row["scalarAssessment"] == expected_row["assessments"][row["caseId"]], str(row))
        probes, ordered = [], {}
        traces = review["trace"](trials, work)
        for trial, trace in zip(trials, traces, strict=True):
            key = trial["id"]
            record = expected[key]
            check(all(record[k] == trace[k] for k in ("id", "outcome", "reason", "phase")), key)
            if "values" in record:
                probes.append(dict(trial, cases=[c for c in trial["cases"] if c["id"] in record["values"]]))
                ordered.update({key + "/" + c: v for c, v in record["values"].items()})
        check(len(ordered) == 10 and sum(map(len, ordered.values())) == 18, "typed inventory")
        check(review["prior"]["typed_reads"](probes, work) == ordered, "ordered string values")
    print("Verified 270 observations, 18 ordered values and 10 exports per session.")


def verify(payload):
    verify_buyer(payload)
    outputs = history["verify"](payload)
    check(outputs == read(HERE.parent / "open022/package-replay.json")["outputs"], "frozen output drift")
    print("Verified all 1,597 frozen outcomes against the wildcard package.")
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.86.local"
    package = output / "bc86-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "bc86-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "bc86-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "bc86-consumer/bin" / project / "release"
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
