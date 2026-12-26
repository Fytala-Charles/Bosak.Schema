"""Paired price comparison of two qualified local archives."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
from statistics import median
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
CONSUMER = BASE / "price-consumer"
PLAN = BASE / "price-beta12/plan.json"


def read(path):
    return json.loads(path.read_bytes())


def sha(data):
    return hashlib.sha256(data).hexdigest()


def check(ok, message):
    if not ok:
        raise ValueError(message)


def build(work, package, receipt, source):
    check(package.name == receipt["package"] and sha(package.read_bytes()) == receipt["archiveSha256"],
          "Archive drift")
    project = work / "project"
    project.mkdir(parents=True)
    shutil.copyfile(CONSUMER / "Program.cs", project / "Program.cs")
    version = package.name.removeprefix("Bosak.Schema.").removesuffix(".nupkg")
    name = "ConsumerReads.csproj"
    text = (CONSUMER / name).read_text(encoding="utf-8-sig")
    (project / name).write_text(text.replace("[0.56.0-beta.12]", f"[{version}]"), encoding="utf-8")
    subprocess.run(["dotnet", "build", str(project / name), "-c", "Release", "-v:q",
                    "-p:PriceSource=" + str(source), "--source", str(package.parent),
                    "-p:RestorePackagesPath=" + str(work / "cache"),
                    "-p:RestoreFallbackFolders=" + str(Path.home() / ".nuget/packages"),
                    "-p:NuGetAudit=false"], check=True, timeout=300)
    host = project / "bin/Release/net10.0"
    actual = {f.name: sha(f.read_bytes()) for f in host.glob("Bosak.*.dll")}
    check(actual == {**receipt["dependencies"], "Bosak.Schema.dll": receipt["dllSha256"]}, "Assembly drift")
    return host / "ConsumerReads.dll"


def score(pairs):
    summary = {}
    for lane in ("scalar", "node"):
        results = []
        for batch in (pairs[:4], pairs[4:]):
            row = {}
            for field, ratio in (("ms", 1.15), ("allocated", 1.01)):
                ref, trial = [median(p[key][lane][field] for p in batch) for key in ("control", "candidate")]
                row[field] = dict(control=ref, candidate=trial, limit=round(ref * ratio, 5),
                                  changePercent=round(100 * (trial / ref - 1), 3), passed=trial <= ref * ratio)
            results.append(row)
        summary[lane] = results
    return summary


def run(args, work):
    baseline = read(CONSUMER / "results.json")
    check(sha(PLAN.read_bytes().replace(b"\r\n", b"\n")) == baseline["planSha256"], "Plan drift")
    plan = read(PLAN)
    example = subprocess.check_output(["git", "-C", str(args.core.resolve()), "show",
                                       plan["core"] + ":integrations/Schema/Example/PriceExample.cs"])
    check(sha(example) == plan["sourceSha256"], "Example drift")
    source = work / "PriceExample.cs"
    source.write_bytes(example)
    hosts, packages = {}, {}
    for key, name in (("control", "recursive-root-group"), ("candidate", "recursive-int-choice")):
        receipt = read(BASE / name / "package-replay.json")
        hosts[key] = build(work / key, getattr(args, key).resolve(), receipt, source)
        packages[key] = receipt["archiveSha256"]
    pairs = []
    runtime = None
    for i in range(8):
        order = ("original", "changed")[i % 2]
        pair = {"order": order}
        keys = list(hosts)
        if (i + i // 4) % 2:
            keys.reverse()
        pair["first"] = keys[0]
        for key in keys:
            path = work / f"{i}-{key}.json"
            subprocess.run(["dotnet", str(hosts[key]), str(PLAN), order, str(path)], check=True, timeout=120)
            data = read(path)
            runtime = runtime or data["runtime"]
            expected = baseline["samples"][i % 4]
            check(runtime == data["runtime"] and data["checks"] == expected["checks"], "Consumer drift")
            for field in ("lane", "variant", "count", "nativeReads"):
                check([v[field] for v in data["timings"]] == [v[field] for v in expected["timings"]], field)
            pair[key] = {r["lane"]: {k: r[k] for k in ("ms", "allocated")} for r in data["timings"]
                         if r["variant"] == "both" and r["lane"] in ("scalar", "node")}
        pairs.append(pair)
        print("Verified pair", i + 1, flush=True)
    return dict(runtime=runtime, packages=packages, pairs=pairs, summary=score(pairs))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for arg in ("core", "control", "candidate", "output"):
        parser.add_argument(arg, type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as temp:
        report = run(args, Path(temp))
    with args.output.open("x", encoding="utf-8", newline="\n") as stream:
        json.dump(report, stream, indent=2)
        stream.write("\n")
    print(json.dumps(report["summary"]))
