"""Replay the public advisor probe using only signed Bosak DLLs and pinned test doubles."""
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
    subprocess.run(["dotnet", "build", str(root / "AdvisorReview.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:FixtureSource=" + str(path),
                    "-p:RestorePackagesPath=" + str(cache), "--source", str(cache), "-v:q"], check=True, timeout=180)
    out = work / "build/bin/AdvisorReview/release"
    dlls = {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in out.glob("Bosak.*.dll")}
    signed = json.loads((root.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]["binaries"]
    if len(dlls) != 10 or any(signed[k] != v for k, v in dlls.items()):
        raise ValueError("Binary drift")
    for i in range(2):
        subprocess.run(["dotnet", str(out / "AdvisorReview.dll"), str(work / f"{i}.json")],
                       check=True, timeout=150)
    if (work / "0.json").read_bytes() != (work / "1.json").read_bytes():
        raise ValueError("Non-reproducible observations")
    result = json.loads((work / "0.json").read_bytes())
    for kind in ("Element", "Attribute"):
        for warm in (False, True):
            rows = [r for r in result["rows"] if r["kind"] == kind and r["warm"] == warm]
            cases = {r["mode"]: r for r in rows}
            last = cases["control"]["checks"]
            for mode, removed, checks in (("control", -1, last), ("before", 0, 1),
                                          ("atLast", last, last), ("afterPenultimate", last-1, last),
                                          ("afterLast", last, last)):
                row = cases[mode]
                if len(rows) != 5 or (row["removedAt"], row["checks"]) != (removed, checks):
                    raise ValueError("Mutation boundary drift")
                if mode in ("before", "atLast", "afterPenultimate") and row["delivered"]:
                    raise ValueError("Unexpected delivery after observable withdrawal")
    if len(result["rows"]) != 20:
        raise ValueError("Case inventory drift")
    result.update(core=rev, assemblies=dlls)
    recorded = root / "results.json"
    if recorded.exists() and json.loads(recorded.read_bytes())["rows"] != result["rows"]:
        raise ValueError("Recorded behavior changed")
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(result, stream, indent=2)
            stream.write("\n")
    for row in result["rows"]:
        print(*row.values())
