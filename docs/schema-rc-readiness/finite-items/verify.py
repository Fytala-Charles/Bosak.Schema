"""Verify fixed derived ITEM repetition and replay the description package controls."""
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


def verify_finite(payload):
    saved = read(review["HERE"] / "review.json")
    source, = [g for g in read(payload / "audit196.input.json") if g["id"] == review["KEY"]]
    trials = list(review["controls"](source))
    review["validate"](saved, trials)
    expected = {r["id"]: r for r in saved[1:]}
    for owner in ("named", "inline"):
        for maximum in ("1", "2", "16"):
            for kind in ("short", "long"):
                key = f"{owner}/{maximum}/{kind}"
                control = expected[f"{owner}/{maximum}/flat-{kind}"]
                check(expected[key]["outcome"] == "Unsupported" and control["outcome"] == "Valid", key)
                expected[key] = dict(control, id=key)
    history["verify_trials"](payload, review, trials, expected, 65, 1793, 150, 1104, review["typed_reads"])


def verify(payload):
    verify_finite(payload)
    outputs = history["verify"](payload)
    check(outputs == read(HERE.parent / "item-description/package-replay.json")["outputs"], "frozen output drift")
    print("Verified all 1,597 frozen outcomes against the description package.")
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.89.local"
    package = output / "fi89b-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "fi89b-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "fi89b-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "fi89b-consumer/bin" / project / "release"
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
