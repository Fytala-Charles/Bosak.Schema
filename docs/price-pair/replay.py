"""Probe two price fields in one operation in an isolated Schema export."""
import argparse
import hashlib
import json
from instrument import instrument
import os
from pathlib import Path
import shutil
from statistics import median
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
PRICE = HERE.parent / "schema-rc-readiness/price-beta12"
PLAN = json.loads((PRICE / "plan.json").read_bytes())
PIN = json.loads((PRICE.parent / "BETA12-PUBLICATION.json").read_bytes())
BASE = "322348aba2eccf76d3c3a2c588e9e9ba8e30396f"


def check(value, label):
    if not value:
        raise ValueError(label)


def digest(p, text=False):
    data = p.read_bytes()
    return hashlib.sha256(data.replace(b"\r\n", b"\n") if text else data).hexdigest()


def inputs():
    return {f.relative_to(ROOT).as_posix(): digest(f, True) for f in (HERE / "Program.cs", HERE / "replay.py", HERE / "instrument.py",
            PRICE / "plan.json", PRICE / "Program.cs", PRICE / "PriceReview.csproj", PRICE.parent / "BETA12-PUBLICATION.json")}


def run(core, cache, work):
    archive = cache / "bosak.schema/0.56.0-beta.12/bosak.schema.0.56.0-beta.12.nupkg"
    check(digest(archive) == PIN["registryPackageSha256"], "Package drift")
    example = work / "PriceExample.cs"
    example.write_bytes(subprocess.check_output(["git", "-C", str(core), "show",
        PLAN["core"] + ":integrations/Schema/Example/PriceExample.cs"]))
    check(digest(example) == PLAN["sourceSha256"], "Example drift")
    subprocess.run(["git", "archive", "--format=zip", "-o", str(work / "base.zip"), BASE,
                    "--", "src", "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                    ".editorconfig"], cwd=ROOT, check=True)
    source = work / "source"
    with zipfile.ZipFile(work / "base.zip") as z:
        z.extractall(source)
    instrument(source)
    cmd = ["dotnet", "build", "-c", "Release", "-p:MinVerSkip=true", "-v:q"]
    subprocess.run([*cmd, "src/Bosak.Schema/Bosak.Schema.csproj"], cwd=source, check=True, timeout=300)
    consumer = work / "consumer"
    consumer.mkdir()
    for f in (source / "global.json", PRICE / "Program.cs", PRICE / "PriceReview.csproj"):
        shutil.copyfile(f, consumer / f.name)
    subprocess.run([*cmd, "PriceReview.csproj", "--source", str(cache), "-p:RestorePackagesPath=" + str(cache),
                    "-p:PriceSource=" + str(example)], cwd=consumer, check=True, timeout=180)
    folder = consumer / "bin/Release/net10.0"
    binaries = {f.name: digest(f) for f in folder.glob("Bosak.*.dll")}
    check(len(binaries) == 10 and all(PIN["signedReplay"]["binaries"][k] == v for k, v in binaries.items()),
          "Dependency drift")
    schema = "Bosak.Schema.dll"
    shutil.copyfile(source / "src/Bosak.Schema/bin/Release/net10.0" / schema, folder / schema)
    binaries[schema] = digest(folder / schema)
    probe = work / "probe"
    probe.mkdir()
    for f in (source / "global.json", HERE / "Program.cs", example):
        shutil.copyfile(f, probe / f.name)
    refs = "".join(f'<Reference Include="{name[:-4]}" HintPath="../consumer/bin/Release/net10.0/{name}" />'
                   for name in binaries)
    (probe / "Pair.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <AssemblyName>Bosak.Schema.Tests</AssemblyName>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>{refs}</ItemGroup>
</Project>""")
    subprocess.run([*cmd, "Pair.csproj", "--source", str(probe)], cwd=probe, check=True, timeout=180)
    out = probe / "bin/Release/net10.0"
    check(all(digest(out / k) == v for k, v in binaries.items()), "Payload drift")
    rows = []
    for block in range(5):
        dest = work / f"{block}.json"
        print("Controls" if not block else f"Timing {block}", flush=True)
        subprocess.run(["dotnet", "Bosak.Schema.Tests.dll", str(PRICE / "plan.json"), str(block),
                        str(dest), binaries[schema]], cwd=out, check=True, timeout=180,
                       env=dict(os.environ, DOTNET_TieredCompilation="1"))
        rows.append(json.loads(dest.read_bytes()))
    return dict(base=BASE, inputs=inputs(), binaries=binaries, consumer=digest(out / "Bosak.Schema.Tests.dll"),
                runs=rows)


def verify(data):
    check(data["base"] == BASE and data["inputs"] == inputs(), "Input drift")
    schema = "Bosak.Schema.dll"
    check(len(data["binaries"]) == 10 and all(v == PIN["signedReplay"]["binaries"].get(k)
          for k, v in data["binaries"].items() if k != schema), "Dependency drift")
    rows = data["runs"]
    check([r["block"] for r in rows] == list(range(5)), "Processes")
    check(all(r["hash"] == data["binaries"][schema] for r in rows), "Schema")
    cases = rows[0]["checks"]
    check([(c["warmed"], c["recheck"], c["phase"], c["kind"]) for c in cases] ==
          [(w, r, p, k) for w in (False, True) for r in (False, True)
           for p in range(1, 4 if r else 3) for k in ("amount", "currency", "cancel", "dispose")], "Cases")
    for c in cases:
        k, p, r = c["kind"], c["phase"], c["recheck"]
        if not c["warmed"]:
            print(r, p, k, c["outcome"])
        if k in ("cancel", "dispose"):
            expected = k
        elif k == "currency" and p == 1:
            expected = "Unissued typed container."
        elif r and (p < 3 or k == "currency"):
            expected = "Pair ownership withdrawn"
        else:
            expected = "delivered"
        check(c["outcome"] == expected, "Unexpected delivery or rejection")
        check(c["retryRefused"] == (expected == "delivered"), "Retry drift")
    check(not rows[0]["samples"], "Control timing")
    orders = ["012", "120", "201", "210", "102", "021"]
    times = {m: [] for m in "012"}
    for row in rows[1:]:
        samples = row["samples"]
        check(not row["checks"] and [(s["i"], s["mode"]) for s in samples] ==
              [(i, m) for i in range(36) for m in orders[(i + row["block"]) % 6]], "Ordering")
        for m in times:
            points = [s for s in samples if s["mode"] == m]
            check(all(s["ticks"] > 0 and s["bytes"] > 0 for s in points), "Observation")
            times[m].append(median(s["ticks"] * 1000 / row["frequency"] for s in points))
    for m, obs in times.items():
        changes = [100 * (y / x - 1) for x, y in zip(times["0"], obs)]
        print(m, "ms, paired %, min, max, bytes", *[round(v, 3) for v in
              (median(obs), median(changes), min(changes), max(changes),
               median(s["bytes"] for r in rows for s in r["samples"] if s["mode"] == m))])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    parser.add_argument("--core", type=Path)
    parser.add_argument("--cache", type=Path)
    args = parser.parse_args()
    if args.save:
        if not args.cache or not args.core or args.save.exists():
            parser.error("Provide --core, --cache and a new output file")
        with tempfile.TemporaryDirectory() as tmp:
            result = run(args.core.resolve(), args.cache.resolve(), Path(tmp))
    else:
        file = HERE / "results.json"
        check(digest(file, True) in (HERE / "README.md").read_text(encoding="utf-8"), "Receipt drift")
        result = json.loads(file.read_bytes())
    verify(result)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(result, f, separators=(",", ":"))
            f.write("\n")
