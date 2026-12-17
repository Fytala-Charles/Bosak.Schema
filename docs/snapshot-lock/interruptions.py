"""Check the typed-lock build against the full retained interruption matrix."""
from pathlib import Path
import argparse
import json
import runpy
import shutil
import tempfile

HERE = Path(__file__).resolve().parent
C = runpy.run_path(str(HERE / "compare.py"))
G, check, digest = C["G"], C["check"], C["digest"]
REFERENCE = HERE.parent / "native-guard-study/results.json"


def replay(core, cache, work):
    hashes = C["build"](core, work)
    key = C["CORE"]
    # Reuse the guard harness with the rebuilt Core present before the Runtime compiles.
    original = G["P"]["build"]

    original.__globals__["REV"] = C["BASE"]

    def supply(folder, packages):
        result = original(folder, packages)
        shutil.copyfile(work / "typed/out" / key, folder / "source" / key)
        return result

    G["P"]["build"] = supply
    try:
        result = G["run"](core, cache, work)
    finally:
        G["P"]["build"] = original
    check(result["binaries"][key] == hashes["typed"], "Core substitution")
    return result


def verify(result):
    reference = json.loads(REFERENCE.read_bytes())
    G["verify"](reference)
    for k in ("files", "script", "helper", "schema", "core"):
        check(result[k] == reference[k], k)
    check(result["binaries"][C["CORE"]] != reference["binaries"][C["CORE"]], "Unchanged Core")
    for k, v in reference["binaries"].items():
        if k not in (C["CORE"], "Bosak.Schema.dll", "Bosak.XPath.Runtime.dll", "Shared.dll"):
            check(result["binaries"][k] == v, k)
    check([r["lane"] for r in result["runs"]] == ["scalar", "node"], "Lanes")
    for a, b in zip(result["runs"], reference["runs"], strict=True):
        check(a["results"] == b["results"], "Guard matrix differs")
        check(a["schemaHash"] == result["binaries"]["Bosak.Schema.dll"], "Schema mismatch")
    print("All typed-lock outcomes and counters match the retained matrix")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    parser.add_argument("--core", type=Path)
    parser.add_argument("--cache", type=Path)
    args = parser.parse_args()
    if args.save:
        if not args.core or not args.cache or args.save.exists():
            parser.error("Provide --core, --cache and a new report path")
        with tempfile.TemporaryDirectory() as tmp:
            data = replay(args.core.resolve(), args.cache.resolve(), Path(tmp))
    else:
        data = json.loads((HERE / "guards.json").read_bytes())
    verify(data)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(data, f, separators=(",", ":"))
            f.write("\n")
