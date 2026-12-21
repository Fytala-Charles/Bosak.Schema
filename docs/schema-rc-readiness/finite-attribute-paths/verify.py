"""Verify finite path behavior against the qualified package and historical replays."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
previous = HERE.parent / "ordered-attribute-suffixes"
prior = runpy.run_path(str(previous / "verify.py"))
review = runpy.run_path(str(HERE.parent / "recursive-subtree-review/verify.py"))
read, check, helpers, DLL = (prior[k] for k in ("read", "check", "helpers", "DLL"))


def verify_paths(payload, folder):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]["binaries"]
    for name, expected in pin.items():
        check(digest(payload / name) == expected, name)
        shutil.copyfile(payload / name, folder / name)
    shutil.copyfile(helpers["ROOT"] / DLL, folder / DLL.name)
    audit = payload / "audit196.input.json"
    check(digest(audit) == "0daca516b77c400357d9ce003457c30c96cf112ef5d0d973959d8373ce4696c6", "audit input")
    source, = [g for g in read(audit) if g["id"] == "assertion/d4_3_15ii32"]
    trials = list(review["variants"](source))
    expected = read(review["HERE"] / "review.json")
    for mode in ("relative", "absolute"):
        key = "finite/" + mode
        baseline, = [r for r in expected if r["id"] == key]
        check(baseline["outcome"] == "Unsupported", key)
        baseline.update(outcome="Valid", phase=None, reason=None,
                        assessments={"zero": "Invalid", "one": "Valid" if mode == "relative" else "Invalid",
                                     "wrong": "Invalid"})
        trial, = [g for g in review["variants"](source) if g["id"] == key]
        uri = trial["rootUri"]
        check("eq 1" in trial["documents"][uri], "threshold drift")
        trial["documents"][uri] = trial["documents"][uri].replace("eq 1", "eq 0")
        trial["id"] += "/zero"
        trials.append(trial)
        expected.append(dict(id=trial["id"], outcome="Valid", phase=None, reason=None,
                             assessments={"zero": "Valid" if mode == "relative" else "Invalid",
                                          "one": "Invalid", "wrong": "Invalid"}))
    (folder / "input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "input.json", "output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "output.json")
    review["tools"]["verify"](trials, results)
    check(len(results) == 21, "path inventory")
    host = folder / "trace"
    host.mkdir()
    for binary in folder.glob("Bosak.*.dll"):
        shutil.copyfile(binary, host / binary.name)
    traces = review["tools"]["trace"](trials, host)
    for trial, trace in zip(trials, traces, strict=True):
        records = [r for r in results if r["id"] == trial["id"]]
        check(trace["id"] == trial["id"] and all(r["scalarCompile"] == trace["outcome"] for r in records),
              "trace mismatch")
        trace["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in records}
    check(traces == expected, "unexpected path results")
    print("Verified 21 path observations in both sessions, including six unchanged recursive refusals.")


def verify(payload):
    with tempfile.TemporaryDirectory() as tmp:
        verify_paths(payload, Path(tmp))
    outputs = prior["verify"](payload)
    check(outputs == read(previous / "package-replay.json")["outputs"], "frozen output drift")
    print("All 1,597 results match the ordered suffix candidate.")
    return outputs


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def package_identity(root):
    output = root / "obj"
    version = "0.57.0-alpha.56.local"
    package = output / "fpath-feed" / f"Bosak.Schema.{version}.nupkg"
    cached, = (output / "fpath-cache/bosak.schema" / version).glob("*.nupkg")
    check(digest(package) == digest(cached), "Restored archive differs from feed")
    project = "Bosak.Schema.PublicConsumer.Tests"
    assets = read(output / "fpath-consumer/obj" / project / "project.assets.json")
    check(assets["libraries"][f"Bosak.Schema/{version}"]["type"] == "package", "Expected a package reference")
    host = output / "fpath-consumer/bin" / project / "release"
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
