"""Measure sustained sequential price processing with the pinned public example."""
import argparse
import hashlib
import json
from math import ceil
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
LANES = ("scalar", "node", "xslt")
ORDER = [(block, lane) for block in range(4) for lane in
         (LANES if block in (0, 3) else reversed(LANES))]


def check(value, label):
    if not value:
        raise ValueError(label)


def digest(p, text=False):
    data = p.read_bytes()
    return hashlib.sha256(data.replace(b"\r\n", b"\n") if text else data).hexdigest()


def inputs():
    return {f.name: digest(f, True) for f in (HERE / "Program.cs", HERE / "replay.py",
            PRICE / "plan.json", PRICE / "PriceReview.csproj", PRICE.parent / "BETA12-PUBLICATION.json")}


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
    cmd = ["dotnet", "build", "-c", "Release", "-p:MinVerSkip=true", "-v:q"]
    subprocess.run([*cmd, "src/Bosak.Schema/Bosak.Schema.csproj"], cwd=source, check=True, timeout=300)
    consumer = work / "consumer"
    consumer.mkdir()
    for f in (source / "global.json", HERE / "Program.cs", PRICE / "PriceReview.csproj"):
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
    rows = []
    for block, lane in ORDER:
        print(block + 1, lane, flush=True)
        dest = work / f"{block}-{lane}.json"
        subprocess.run(["dotnet", "PriceReview.dll", str(PRICE / "plan.json"), lane, str(dest), binaries[schema],
                        "reverse" if block % 2 else "normal"], cwd=folder, check=True, timeout=180,
                       env=dict(os.environ, DOTNET_TieredCompilation="1"))
        rows.append(dict(block=block, **json.loads(dest.read_bytes())))
    return dict(base=BASE, inputs=inputs(), binaries=binaries, consumer=digest(folder / "PriceReview.dll"),
                runs=rows)


def verify(data):
    check(data["base"] == BASE and data["inputs"] == inputs(), "Input drift")
    schema = "Bosak.Schema.dll"
    check(len(data["binaries"]) == 10 and all(v == PIN["signedReplay"]["binaries"].get(k)
          for k, v in data["binaries"].items() if k != schema), "Dependency drift")
    rows = data["runs"]
    check([(r["block"], r["lane"]) for r in rows] == ORDER, "Process order")
    check(len({(r["runtime"], r["arch"], r["frequency"]) for r in rows}) == 1, "Runtime drift")
    scale = 1000 / rows[0]["frequency"]
    for r in rows:
        native = r["lane"] != "xslt"
        check(r["hash"] == data["binaries"][schema] and r["first"] > 0 and
              (r["setup"] > 0 if native else r["setup"] == 0), "Build or setup")
        check(r["outcomes"] == ["Valid"] + ["Invalid" if native else "XTTE1510"] * 3, "Preflight")
        sizes = PLAN["padding"][::(-1 if r["block"] % 2 else 1)]
        check([b["padding"] for b in r["batches"]] == sizes + sizes[::-1], "Batch order")
        for b in r["batches"]:
            samples = b["samples"]
            check(len(samples) == 32 and b["collections"] >= 0 and
                  b["elapsed"] >= sum(s["Ticks"] for s in samples), "Batch")
            for s in samples:
                stages = [s[k] for k in ("Assess", "Amount", "Currency")]
                check(s["Bytes"] > 0 and s["Ticks"] > sum(stages) and
                      (min(stages) > 0 if native else all(x == 0 for x in stages)), "Sample")
    for lane in LANES:
        runs = [r for r in rows if r["lane"] == lane]
        print(lane, "setup/first ms", *[round(median(r[k] for r in runs) * scale, 3) for k in ("setup", "first")])
        for size in PLAN["padding"]:
            batches = [b for r in runs for b in r["batches"] if b["padding"] == size]
            samples = [s for b in batches for s in b["samples"]]
            times = sorted(s["Ticks"] * scale for s in samples)
            stage = [median(s[k] for s in samples) * scale for k in ("Assess", "Amount", "Currency")]
            rate = len(times) * 1000 / (sum(b["elapsed"] for b in batches) * scale)
            print(size, "median/p95 ms, docs/s, bytes, phases ms, gc",
                  *[round(x, 3) for x in (median(times), times[ceil(.95 * len(times))-1], rate,
                                          median(s["Bytes"] for s in samples), *stage)],
                  sum(b["collections"] for b in batches))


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
