"""Verify the bounded recursive choice and replay the unchanged audit."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
prior = runpy.run_path(str(BASE / "recursive-root-group/verify.py"))
review = runpy.run_path(str(BASE / "recursive-choice-review/verify.py"))
read, check, helpers, DLL = (prior[k] for k in ("read", "check", "helpers", "DLL"))


def compare(identity):
    previous = read(BASE / "recursive-choice-review/results.json")
    plan = review["make_plan"]()
    limits = {"four-levels", "sixteen-items", "seventeen-items"}
    invalid = {"overflow", "text", "unknown", "namespace", "attribute", "bad-int"}
    expected = previous["results"]
    for lane in ("scalar", "node"):
        for case in plan["cases"]:
            if case["member"] != "recursive":
                continue
            key = case["id"]
            verdict = "Unsupported" if key in limits else "Invalid" if key in invalid else "Valid"
            expected[lane][key] = ["assess", verdict]
            case["native"] = verdict
    package = helpers["ROOT"] / "obj/ci105-feed" / identity["package"]
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        binary = review["build"](work, package, identity, False)
        path = work / "plan.json"
        path.write_text(json.dumps(plan), encoding="utf-8")
        for lane in ("scalar", "node", "xslt"):
            out = work / (lane + ".json")
            subprocess.run(["dotnet", str(binary), str(path), lane, str(out)], check=True, timeout=120)
            data = read(out)
            rows = data["results"]
            check(data["lane"] == lane and len(rows) == 24, "Incorrect comparison inventory")
            for row in rows:
                key = row["id"]
                check([row["phase"], row["actual"]] == expected[lane][key], str(row))
                if lane == "xslt":
                    details = row["details"]
                    value = details.get("output") or details["message"].split(":")[0]
                    check(value == previous["xslt"][key], key)
                elif key in limits:
                    check(row["details"][0]["UnsupportedReason"] == "RepresentationCapacity", str(row))
            check({r["id"] for r in rows} == expected[lane].keys(), "Missing comparison cases")
            print("Verified 24 comparisons", lane)
    return expected


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.105.local"
    package = output / "ci105-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "ci105-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "ci105-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "ci105-consumer/bin" / project / "release"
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
    comparisons = compare(identity)
    identity["outputs"] = prior["verify"](args.payload.resolve())
    check(identity["outputs"] == read(BASE / "recursive-root-group/package-replay.json")["outputs"],
          "Frozen replay drift")
    check(package_identity(helpers["ROOT"]) == {k: v for k, v in identity.items() if k != "outputs"},
          "Package identity changed during replay")
    identity["comparisons"] = comparisons
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as receipt:
            json.dump(identity, receipt, indent=2)
            receipt.write("\n")
    else:
        saved = read(HERE / "package-replay.json")
        for key in ("package", "dependencies", "outputs", "comparisons"):
            check(identity[key] == saved[key], "Replay drift " + key)
        print("Original archive reproduced:", identity["archiveSha256"] == saved["archiveSha256"])
    print("Package identity verified", identity["dllSha256"])
