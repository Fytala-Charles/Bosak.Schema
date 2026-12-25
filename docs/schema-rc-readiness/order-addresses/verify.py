"""Check the direct order with both addresses, buyer and item alternatives."""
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


def verify_orders(payload):
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    saved = read(review["HERE"] / "review.json")
    review["validate"](saved, trials)
    expected = {r["id"]: r for r in saved[1:]}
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
    history["history"]["verify_trials"](payload, review, trials, expected, 126, 1687, 176, 2467, review["typed_reads"])


def verify(payload):
    verify_orders(payload)
    outputs = history["verify"](payload)
    check(outputs == read(HERE.parent / "order-buyer-items/package-replay.json")["outputs"], "frozen output drift")
    print("Verified all 1,597 frozen outcomes against the combined order package.")
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.95.local"
    package = output / "ad95-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ad95-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ad95-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ad95-consumer/bin" / project / "release"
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
