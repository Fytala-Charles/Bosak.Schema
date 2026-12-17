"""Check ordered delivery under withdrawal using only signed Bosak DLLs and pinned test doubles."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import tempfile

root = Path(__file__).resolve().parent
parser = argparse.ArgumentParser()
parser.add_argument("core", type=Path)
parser.add_argument("--cache", type=Path, required=True)
parser.add_argument("--output", type=Path)
args = parser.parse_args()
rev = "6a44484fca7c04e5835dcb6bb30a3abd691fc587"


def fixture(name):
    source = subprocess.check_output(["git", "-C", str(args.core.resolve()), "show",
                                      rev + ":tests/Bosak.XPath.Runtime.Tests/" + name + ".cs"])
    return source.decode("utf-8-sig").replace("\r", "").splitlines()


a = fixture("PublicOriginalNilledTests")
b = fixture("QueryTypedContainerTests")
# Preserve both original notices. Only public interface implementations are extracted.
lines = a[:20] + b[:20] + ["// Generated fixture subset for the standalone advisor diagnostic.",
                            "#pragma warning disable CS0649", "using System.Collections;"] + a[20:28] + [
    a[33], "internal static class AdvisorFixtures", "{"] + b[59:77] + b[92:130] + a[41:160] + [fixture("PublicOriginalDataTests")[57], "}"]
with tempfile.TemporaryDirectory() as temp:
    work = Path(temp)
    path = work / "Fixtures.cs"
    path.write_text("\n".join(lines), encoding="utf-8")
    cache = args.cache.resolve()
    subprocess.run(["dotnet", "build", str(root / "SequenceReview.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:FixtureSource=" + str(path),
                    "-p:RestorePackagesPath=" + str(cache), "--source", str(cache), "-v:q"], check=True, timeout=180)
    out = work / "build/bin/SequenceReview/release"
    dlls = {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in out.glob("Bosak.*.dll")}
    signed = json.loads((root.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]["binaries"]
    if len(dlls) != 10 or any(signed[k] != v for k, v in dlls.items()):
        raise ValueError("Binary drift")
    for i in range(2):
        subprocess.run(["dotnet", str(out / "SequenceReview.dll"), str(work / f"{i}.json")],
                       check=True, timeout=300)
    if (work / "0.json").read_bytes() != (work / "1.json").read_bytes():
        raise ValueError("Non-reproducible observations")
    result = json.loads((work / "0.json").read_bytes())
    from itertools import product
    rows = result["rows"]
    for expression, kind, warm, is_list in product(("data($node)", "fn:data($node)"),
                                                   ("Element", "Attribute"), (False, True), (False, True)):
        group = [r for r in rows if (r["expression"], r["kind"], r["warm"], r["list"]) ==
                 (expression, kind, warm, is_list)]
        cases = {r["mode"]: r for r in group}
        last = cases["control"]["checks"]
        rules = [
            ("control", -1, last, ("value",), "value"),
            ("before", 0, 1, ("refused",), "refused"),
            ("atLast", last, last, ("refused",), "refused"),
            ("afterPenultimate", last-1, last, ("refused",), "refused"),
            ("afterLast", last, last, ("value", "refused"), "refused"),
            ("between", last, last, ("value",), "refused"),
            ("cancel", -1, last, ("cancelled",), "skipped"),
            ("origin", last, last, ("refused",), "skipped")]
        if is_list:
            if warm and last != 8 * 19:
                raise ValueError("Recheck the pinned three-cell validation schedule")
            for slot in (1, 2, 3):
                index = last - (4-slot)*19 + 1
                rules.append((f"fill{slot}", index, index, ("refused",), "refused"))
            if not warm:
                removed = cases["current2"]["removedAt"]
                if not 0 < removed < last:
                    raise ValueError("Missed mid-enumeration withdrawal")
                rules.append(("current2", removed, removed+1, ("refused",), "refused"))
        if len(group) != len(rules):
            raise ValueError("Wrong group size")
        for mode, removed, checks, initial, retry in rules:
            r = cases[mode]
            if (r["removedAt"], r["checks"]) != (removed, checks):
                raise ValueError(f"Unexpected interruption point {r}")
            if r["initial"] not in initial or r["same"] != retry or r["later"] != retry:
                raise ValueError(f"Proposed contract mismatch {r}")
            if r["released"] != 0 or r["drained"] != 1 or r["replayed"] != (r["initial"] == "value"):
                raise ValueError(f"Unexpected lifetime {r}")
            enumerated = is_list and (warm or mode != "before")
            count = 2 if mode == "current2" else 3 if enumerated else 0
            if (r["currents"], r["disposals"]) != (count, int(enumerated)):
                raise ValueError(f"Wrong enumeration or cleanup {r}")
    if len(rows) != 156:
        raise ValueError("Case inventory drift")
    result.update(core=rev, assemblies=dlls)
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(result, stream, indent=2)
            stream.write("\n")
    print("Verified 156 cases twice, including 28 sequence interruption cases.")
