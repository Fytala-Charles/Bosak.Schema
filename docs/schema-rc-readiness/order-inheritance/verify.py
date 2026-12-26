"""Check an order extending an empty base with both addresses, buyer and item alternatives."""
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


def verify_orders(payload, *, order_fixture=None):
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    saved = read(review["HERE"] / "review.json")
    review["validate"](saved, trials)
    expected = {r["id"]: r for r in saved[1:]}
    if order_fixture is not None:
        expected["fixture"] = order_fixture(source, trials, expected)
    for required in (0, 1):
        key = f"direct/{required}/choice/0/none"
        trial, = [g for g in trials if g["id"] == key]
        check(expected[key]["outcome"] == "Unsupported", key)
        control = expected[f"direct/{required}/sequence/0/none"]
        assessments = dict(control["assessments"], company="Valid")
        values = control["values"].copy()
        instances = {c["id"]: c["instance"] for c in trial["cases"]}
        company = ET.fromstring(instances["company"])
        values["company"] = review["expected_values"](company)
        for label in ("middle", "missing-last", "mixed", "repeat-company"):
            root = ET.fromstring(instances["company" if label == "repeat-company" else "sample"])
            buyer = root.find("buyer")
            if label == "middle":
                buyer.insert(1, ET.fromstring("<middlName> M </middlName>"))
                values[label] = review["expected_values"](root)
            elif label == "missing-last":
                buyer.remove(buyer[-1])
            else:
                buyer.append(company.find("buyer")[0])
            assessments[label] = "Valid" if label == "middle" else "Invalid"
            trial["cases"].append(dict(id=label, instance=ET.tostring(root, encoding="unicode"), expected="probe"))
        expected[key] = dict(control, id=key, assessments=assessments, values=values)
        for buyer, addresses, shape in (
            (kind, pair, limit) for kind, pair in (("none", 0), ("choice", 0), ("choice", 1))
            for limit in ("pair", "selection")
        ):
            key = f"direct/{required}/{buyer}/{addresses}/{shape}"
            trial, = [g for g in trials if g["id"] == key]
            check(expected[key]["outcome"] == "Unsupported", key)
            control = expected[f"direct/{required}/none/0/base"]
            assessments = control["assessments"].copy()
            del assessments["spaced"]
            if shape == "selection":
                assessments["third"] = "Valid"
            if buyer == "choice":
                assessments["company"] = "Valid"
                for label in ("mixed-buyer", "missing-last", "middle"):
                    root = ET.fromstring(trial["cases"][0]["instance"])
                    person = root.find("buyer")
                    if label == "mixed-buyer":
                        ET.SubElement(person, "Establishment").text = "ACME"
                    elif label == "missing-last":
                        person.remove(person[-1])
                    else:
                        person.insert(1, ET.fromstring("<middlName> M </middlName>"))
                    assessments[label] = "Valid" if label == "middle" else "Invalid"
                    trial["cases"].append(dict(id=label, instance=ET.tostring(root, encoding="unicode"), expected="probe"))
            if addresses:
                assessments["partial"] = "Valid"
                for label in ("empty-both", "missing-billing", "missing-shipping", "reordered", "short", "limit", "long"):
                    root = ET.fromstring(trial["cases"][0]["instance"])
                    billing = root.find("billing-address")
                    shipping = root.find("shipping-address")
                    if label == "empty-both":
                        billing[:] = []
                    elif label == "missing-billing":
                        root.remove(billing)
                    elif label == "missing-shipping":
                        root.remove(shipping)
                    elif label == "reordered":
                        billing[:2] = list(reversed(billing[:2]))
                    else:
                        ET.SubElement(shipping, "city").text = "X" * {"short": 2, "limit": 30, "long": 31}[label]
                    assessments[label] = "Valid" if label in ("empty-both", "limit") else "Invalid"
                    trial["cases"].append(dict(id=label, instance=ET.tostring(root, encoding="unicode"), expected="probe"))
            sample = ET.fromstring(trial["cases"][0]["instance"])
            for label in ("no-items", "no-description", "conflict", "full", "overflow"):
                root = ET.fromstring(trial["cases"][0]["instance"])
                items = root.find("items")
                if label == "no-items":
                    items[:] = []
                elif label == "no-description":
                    items[0][:] = []
                elif label == "conflict":
                    items[0].set("id", "")
                else:
                    if buyer == "choice":
                        root.find("buyer").insert(1, ET.fromstring("<middlName> M </middlName>"))
                    if addresses:
                        root.find("shipping-address")[:] = list(sample.find("billing-address"))
                        root.find("shipping-address/city").text = "DEF"
                    items[:] = [sample.find("items")[0]] * (16 if label == "full" else 17)
                assessments[label] = "Invalid"
                if shape == "selection" and label in ("full", "overflow"):
                    assessments[label] = "Valid" if label == "full" else "Unsupported"
                trial["cases"].append(dict(id=label, instance=ET.tostring(root, encoding="unicode"), expected="probe"))
            check(set(assessments) == {c["id"] for c in trial["cases"]}, key)
            values = {c["id"]: review["expected_values"](ET.fromstring(c["instance"]))
                      for c in trial["cases"] if assessments[c["id"]] == "Valid"}
            expected[key] = dict(control, id=key, assessments=assessments, values=values)
            if addresses:
                inherited_key = key.replace("direct/", "extension/")
                inherited, = [g for g in trials if g["id"] == inherited_key]
                check(expected[inherited_key]["outcome"] == "Unsupported", inherited_key)
                # Compare the source cases before sharing the additional instance probes.
                count = len(inherited["cases"])
                check(inherited["cases"] == trial["cases"][:count], inherited_key)
                inherited["cases"].extend(trial["cases"][count:])
                expected[inherited_key] = dict(expected[key], id=inherited_key)
    history["history"]["verify_trials"](payload, review, trials, expected, 126, 1747, 216, 3295, review["typed_reads"])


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
    # Only the two masks removing every assertion are eligible.
    for required in (0, 1):
        key = f"included/{required}/0"
        check(expected[key]["outcome"] == "Unsupported", key)
        assessments = {case: "Valid" if required else "Unsupported" for case in expected[key]["assessments"]}
        assessments["missing-id"] = "Invalid" if required else "Valid"
        expected[key] = dict(id=key, outcome="Valid", phase=None, reason=None, assessments=assessments)
    previous["verify_trials"](payload, review, trials, expected, 68, 270, 10, 18, review["prior"]["typed_reads"])


def verify(payload):
    verify_orders(payload)
    verify_includes(payload)
    history["verify_selection"](payload)
    history["history"]["verify_items"](payload)
    wildcard = runpy.run_path(str(HERE.parent / "open022/verify.py"))
    outputs = wildcard["verify"](payload)
    check(outputs == read(HERE.parent / "order-addresses/package-replay.json")["outputs"], "frozen output drift")
    print("Verified all 1,597 frozen outcomes against the direct address package.")
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.96.local"
    package = output / "ih96-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ih96-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ih96-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ih96-consumer/bin" / project / "release"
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
