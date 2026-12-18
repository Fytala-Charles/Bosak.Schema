"""Verify the local package and compare its consumer observations to signed beta.12."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
C = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
ROOT, read, check = C["ROOT"], C["read"], C["check"]
PIN = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def verify(payload):
    output = ROOT / "obj"
    package, = (output / "group-feed").glob("*.nupkg")
    cached, = (output / "group-cache/bosak.schema").glob("*/*.nupkg")
    check(sha(package) == sha(cached), "Unexpected restored archive")
    host = output / "group-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release"
    with zipfile.ZipFile(package) as archive:
        dll = archive.read("lib/net10.0/Bosak.Schema.dll")
        check(archive.read("NUGET_README.md") == (ROOT / "docs/NUGET_README.md").read_bytes(), "Package guide")
    for path in (ROOT / DLL, host / DLL.name,
                 ROOT / "tests/Bosak.Schema.PublicConsumer.Tests/bin/Release/net10.0" / DLL.name,
                 ROOT / "tests/Bosak.Schema.Tests/bin/Release/net10.0" / DLL.name):
        check(path.read_bytes() == dll, str(path))
    deps = {f.name: sha(f) for f in host.glob("Bosak.X*.dll")}
    check(len(deps) == 9 and all(PIN["binaries"][k] == v for k, v in deps.items()), "Core payload drift")
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        (work / DLL).write_bytes(dll)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = C["broad"](work, payload)
        expected = [item for item in read(HERE.parent / "omitted-types/comparison.json")["broad"]
                    if item["after"]["id"].split("/")[-1] in {"ctB111", "ctE007"}]
        check(changes == expected and len(changes) == 2, "Unexpected consumer differences")
        outputs = list((work / "broad").glob("*.baseline"))
        check(len(outputs) == 13 and sum(len(read(f)) for f in outputs) == 1597, "Replay inventory")
        rows = read(work / "broad/audit196.json")
        check(len(rows) == 196 and all(r["scalarCompile"] == r["nodeCompile"] and
              r["scalarAssessment"] == r["nodeAssessment"] for r in rows), "Session disagreement")
        check(sum((r["scalarAssessment"] or "").lower() == r["expected"] for r in rows) == 67 and
              sum(r["scalarCompile"] == "Unsupported" for r in rows) == 129, "Audit mismatch")
        return {"package": package.name, "archiveSha256": sha(package), "dllSha256": sha(host / DLL.name),
                "dependencies": deps, "outputs": {p.stem: sha(p.with_suffix(".json")) for p in sorted(outputs)},
                "changes": changes}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    results = verify(args.payload.resolve())
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(results, f, indent=2)
            f.write("\n")
    else:
        saved = read(HERE / "package-replay.json")
        for key in ("dependencies", "outputs", "changes"):
            check(results[key] == saved[key], "Replay drift " + key)
    print("Package identity verified. Only ctB111 and ctE007 changed in 1,597 observations.")
