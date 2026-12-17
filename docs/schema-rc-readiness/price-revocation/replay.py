"""Verify issuer revocation at the count and transport boundaries."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import sys
import tempfile

root = Path(__file__).resolve().parent
parser = argparse.ArgumentParser()
parser.add_argument("core", type=Path)
parser.add_argument("--cache", type=Path)
parser.add_argument("--output", type=Path)
args = parser.parse_args()


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def read(path):
    return json.loads(path.read_bytes())


plan_file = root.parent / "price-beta12/plan.json"
require(sha(plan_file.read_bytes().replace(b"\r\n", b"\n")) ==
        "e3e569fc67dd67a224adc1fab1163cd1f91f15d3bfa374bdc58a51455bd4b62a", "Plan drift")
plan = read(plan_file)
receipt = read(root.parent / "BETA12-PUBLICATION.json")
example = subprocess.check_output(["git", "-C", str(args.core.resolve()), "show",
                                   plan["core"] + ":integrations/Schema/Example/PriceExample.cs"])
require(sha(example) == plan["sourceSha256"], "Example drift")
with tempfile.TemporaryDirectory() as temp:
    work = Path(temp)
    source = work / "PriceExample.cs"
    source.write_bytes(example)
    cache = args.cache.resolve() if args.cache else work / "cache"
    feed = str(cache) if args.cache else "https://api.nuget.org/v3/index.json"
    subprocess.run(["dotnet", "build", str(root / "RevokePrice.csproj"), "-c", "Release",
                    "--artifacts-path", str(work / "build"), "-p:PriceSource=" + str(source),
                    "-p:RestorePackagesPath=" + str(cache), "--source", feed], check=True, timeout=300)
    out = work / "build/bin/RevokePrice/release"
    binary = out / "RevokePrice.dll"
    dlls = {f.name: sha(f.read_bytes()) for f in out.glob("Bosak.*.dll")}
    require(len(dlls) == 10 and all(receipt["signedReplay"]["binaries"][k] == v for k, v in dlls.items()),
            "Signed payload drift")
    prior = read(root.parent / "price-first-read/results.json")
    require(dlls == prior["assemblies"] and plan["core"] == prior["core"], "Prior identity drift")
    subprocess.run(["dotnet", str(binary), str(plan_file), "signed", str(work / "signed.json")],
                   check=True, timeout=60)
    signed = read(work / "signed.json")
    subprocess.run([sys.executable, "-B", str(root / "inject.py"), str(args.core.resolve()),
                    str(binary), str(work / "counted")], check=True, timeout=360)
    sample = read(work / "counted/counts0.json")
    traces = {
        (0, False): "site4 site5 transport site6 atomized",
        (4, False): "site4 revoke denied9",
        (4, True): "site4 accepted9 revoke input origin site5 input origin denied1",
        (5, False): "site4 site5 revoke denied9",
        (5, True): "site4 site5 accepted9 revoke input origin transport site6 input origin denied1",
    }
    for wrapped, report in [(False, signed), (True, sample)]:
        expected = {(lane, field, repeat, target, late) for lane in ["scalar", "node"]
                    for field in "AB" for repeat in (False, True)
                    for target, late in traces if wrapped or target == 0}
        for row in report["rows"]:
            target, late = row["target"], row["late"]
            identity = (row["lane"], row["key"], row["repeat"], target, late)
            require(identity in expected, "Unexpected or duplicate case")
            expected.remove(identity)
            require(row["trace"] == (traces[target, late] if wrapped else None), "Unexpected callback sequence")
            require(row["delivered"] == (target == 0), "Public delivery drift")
            require(row["refusal"] == ("ArgumentException Unissued typed container." if target else None),
                    "Unexpected refusal")
            require(row["recovered"] == (target != 0), "Recovery drift")
        require(not expected, "Missing cases")
    result = dict(core=plan["core"], assemblies=dlls, signed=signed, wrapped=sample,
                  runtimeSha256=sha((work / "counted/run/Bosak.XPath.Runtime.dll").read_bytes()))
    recorded = root / "results.json"
    if recorded.exists():
        for lane in ("signed", "wrapped"):
            require(read(recorded)[lane]["rows"] == result[lane]["rows"], "Recorded behavior drift")
    if args.output:
        with args.output.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(result, stream, indent=2)
            stream.write("\n")
    print("Verified 8 signed and 8 wrapped controls, 32 refusals and 32 fresh-owner recoveries.")
