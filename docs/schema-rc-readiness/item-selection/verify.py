"""Verify per-item type selection against the fixed item layouts."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import zipfile

HERE = Path(__file__).resolve().parent
history = runpy.run_path(str(HERE.parent / "item-description/verify.py"))
review = runpy.run_path(str(HERE.parent / "repeated-items-review/replay.py"))
read, check, helpers, DLL = (history[k] for k in ("read", "check", "helpers", "DLL"))


def selection_record(expected, owner, maximum):
    key = f"{owner}/{maximum}/alternatives"
    check(expected[key]["outcome"] == "Unsupported", key)
    # Use the direct layouts as independent value and occurrence controls.
    short = expected[f"{owner}/{maximum}/flat-short"]
    long = expected[f"{owner}/{maximum}/flat-long"]
    verdicts, values = {}, {}
    for case in expected[key]["assessments"]:
        if case in ("sample", "reverse"):
            if maximum == "1":
                verdicts[case] = "Invalid"
                continue
            order = ("long", "short") if case == "sample" else ("short", "long")
            attrs, leaves = [], []
            for index, kind in enumerate(order):
                control = short if kind == "short" else long
                for value in control["values"][kind]:
                    path = str(index) + value[1:]
                    (attrs if "/@" in path else leaves).append(path)
            values[case] = attrs + leaves
            verdicts[case] = "Valid"
        else:
            # Only these single-layout probes supply id on every item.
            selected = short if case in ("id-empty", "id-description", "distinct-short") or case.startswith("short") else long
            verdicts[case] = selected["assessments"][case]
            if verdicts[case] == "Valid":
                values[case] = selected["values"][case]
    return dict(id=key, outcome="Valid", phase=None, reason=None, assessments=verdicts, values=values)


def verify_selection(payload, *, order_fixture=None):
    saved = read(review["HERE"] / "review.json")
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    review["validate"](saved, trials)
    expected = {r["id"]: r for r in saved[1:]}
    if order_fixture is not None:
        expected["fixture"] = order_fixture(source, trials, expected)
    for owner in ("named", "inline"):
        for maximum in ("1", "2", "16"):
            for kind in ("short", "long"):
                key = f"{owner}/{maximum}/{kind}"
                control = expected[f"{owner}/{maximum}/flat-{kind}"]
                check(expected[key]["outcome"] == "Unsupported" and control["outcome"] == "Valid", key)
                expected[key] = dict(control, id=key)
        # Only a valid sixteen-item prefix reaches the capacity check on item seventeen.
        for kind in ("base", "short", "long", "flat-short", "flat-long"):
            key = f"{owner}/unbounded/{kind}"
            control = expected[f"{owner}/16/{kind}"]
            check(expected[key]["outcome"] == "Unsupported" and control["outcome"] == "Valid", key)
            assessments = control["assessments"].copy()
            for body in ("plain", "short", "long"):
                check(assessments[body + "-17"] == "Invalid", key)
                if assessments[body + "-16"] == "Valid":
                    assessments[body + "-17"] = "Unsupported"
            expected[key] = dict(control, id=key, assessments=assessments)
        for maximum in ("1", "2", "16", "unbounded"):
            record = selection_record(expected, owner, maximum)
            expected[record["id"]] = record
    history["verify_trials"](payload, review, trials, expected, 65, 1793, 312, 2712, review["typed_reads"])


def verify_orders(payload):
    review = history["review"]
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
    for kind, accepted in (("ITEM", None), ("SHORT_ITEM_DEFN", "short"), ("LONG_ITEM_DEFN", "long")):
        key = "items/" + kind
        check(expected[key]["outcome"] == "Unsupported", key)
        assessments = {case: "Valid" if case == accepted else "Invalid" for case in expected[key]["assessments"]}
        expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None, assessments=assessments)
    check(expected["items"]["outcome"] == "Unsupported", "original item collection")
    expected["items"] = dict(id="items", outcome="Valid", phase=None, reason=None,
                             assessments=dict(sample="Valid", short="Valid", long="Valid",
                                              empty="Invalid", unexpected="Invalid", negative="Invalid"))
    history["verify_trials"](payload, review, trials, expected, 68, 270, 10, 18, review["prior"]["typed_reads"])


def verify(payload):
    verify_selection(payload)
    verify_orders(payload)
    history["verify_items"](payload)
    wildcard = runpy.run_path(str(HERE.parent / "open022/verify.py"))
    outputs = wildcard["verify"](payload)
    check(outputs == read(HERE.parent / "unbounded-items/package-replay.json")["outputs"], "frozen output drift")
    print("Verified all 1,597 frozen outcomes against the unbounded package.")
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.91.local"
    package = output / "is91-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "is91-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "is91-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "is91-consumer/bin" / project / "release"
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
