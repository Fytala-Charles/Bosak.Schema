"""Verify each combination of address, tax and bill assertions."""
import xml.etree.ElementTree as ET
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import zipfile

HERE = Path(__file__).resolve().parent
history = runpy.run_path(str(HERE.parent / "item-selection/verify.py"))
review = runpy.run_path(str(HERE.parent / "order-wrapper-review/replay.py"))
read, check, helpers, DLL = (history[k] for k in ("read", "check", "helpers", "DLL"))


inheritance = runpy.run_path(str(HERE.parent / "order-inheritance/verify.py"))


def verify_includes(payload):
    previous = history["history"]
    review = previous["review"]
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
    # Keep the no-assertion controls independent of the address-only cases.
    for required in (0, 1):
        key = f"included/{required}/0"
        check(expected[key]["outcome"] == "Unsupported", key)
        assessments = {case: "Valid" if required else "Unsupported" for case in expected[key]["assessments"]}
        assessments["missing-id"] = "Invalid" if required else "Valid"
        expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None, assessments=assessments)
        key = f"included/{required}/1"
        check(expected[key]["outcome"] == "Unsupported", key)
        trial, = [g for g in trials if g["id"] == key]
        results = assessments.copy()
        if required:
            results["partial"] = "Invalid"
        complete = "<street1/><city>ABC</city><country>XYZ</country>"
        variants = {"empty": "", "complete": complete, "missing-street": complete.replace("<street1/>", ""),
                    "missing-city": complete.replace("<city>ABC</city>", ""),
                    "missing-country": complete.replace("<country>XYZ</country>", "")}
        for left, billing in variants.items():
            for right, shipping in variants.items():
                root = ET.fromstring(trial["cases"][0]["instance"])
                if not required:
                    del root.attrib["id"]
                for name, body in (("billing-address", billing), ("shipping-address", shipping)):
                    address = root.find(name)
                    address.clear()
                    address[:] = list(ET.fromstring(f"<address>{body}</address>"))
                label = f"{left}-{right}"
                trial["cases"].append(dict(id=label, instance=ET.tostring(root, encoding="unicode"), expected="probe"))
                valid = left in ("empty", "complete") and right in ("empty", "complete")
                results[label] = "Valid" if valid else "Invalid"
        expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None, assessments=results)
        for mask in range(2, 8):
            key = f"included/{required}/{mask}"
            check(expected[key]["outcome"] == "Unsupported", key)
            verdicts = assessments.copy()
            if required:
                if mask & 1:
                    verdicts["partial"] = "Invalid"
                if mask & 2 or mask & 4:
                    verdicts["bad-tax"] = "Invalid"
                if mask & 4:
                    verdicts["bad-bill"] = "Invalid"
            trial, = [g for g in trials if g["id"] == key]
            for label, tax, bill, valid in (
                ("consistent-wrong-tax", "11.81", "119.91", not mask & 2),
                ("fraction", "0.0001", "0.0011", True),
                ("rounded", "0", "0.001", not mask & 2),
                ("empty-sum", "0", "0", True),
                ("wrong-bill", "10.81", "118.91001", not mask & 4),
            ):
                root = ET.fromstring(trial["cases"][0]["instance"])
                if not required:
                    del root.attrib["id"]
                root.find("tax").text = tax
                root.find("bill-amount").text = bill
                if label in ("fraction", "rounded", "empty-sum"):
                    for item in root.find("items"):
                        del item.attrib["price"]
                    if label != "empty-sum":
                        root.find("items")[1].set("price", "0.001")
                trial["cases"].append(dict(id=label, instance=ET.tostring(root, encoding="unicode"), expected="probe"))
                verdicts[label] = "Valid" if valid else "Invalid"
            expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None, assessments=verdicts)
    expected["fixture"] = dict(id="fixture", outcome="Valid", phase=None, reason=None,
                               assessments={"fixture": "Valid", "missing-id": "Invalid", "partial": "Invalid",
                                            "bad-tax": "Invalid", "bad-bill": "Invalid"})
    previous["verify_trials"](payload, review, trials, expected, 68, 380, 10, 18, review["prior"]["typed_reads"])


def original_order(source, trials, expected):
    trial, = [t for t in trials if t["id"] == "fixture"]
    check(source["id"] == "Assert/assert_019" and trial["documents"] == source["documents"] and
          trial["cases"][0]["instance"] == source["cases"][0]["instance"], "fixture source drift")
    check(expected["fixture"]["outcome"] == "Unsupported", "previous order result")
    return dict(id="fixture", outcome="Valid", phase=None, reason=None, assessments={"fixture": "Valid"})


def verify(payload):
    inheritance["verify_orders"](payload, order_fixture=original_order)
    verify_includes(payload)
    history["verify_selection"](payload, order_fixture=original_order)
    history["history"]["verify_items"](payload, order_fixture=original_order)
    frozen = runpy.run_path(str(HERE / "frozen.py"))
    return frozen["verify"](payload)


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.98.local"
    package = output / "am98-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "am98-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "am98-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "am98-consumer/bin" / project / "release"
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
