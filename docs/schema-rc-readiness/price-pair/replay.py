"""Replay in a temporary directory with an offline package cache."""
from pathlib import Path
import hashlib
import io
import json
import statistics
import subprocess
import sys
import tempfile
import zipfile

here = Path(__file__).resolve().parent
repo = here.parents[2]
cache, price = (Path(arg).resolve() for arg in sys.argv[1:])
plan = here.parent / "price-beta12/plan.json"
rev = "8430f069f86a9b903d3e5d9508267bdaaf3ce770"
signed = json.loads((here.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]["binaries"]


def digest(path):
    return hashlib.sha256(path.read_bytes().replace(b"\r\n", b"\n") if path.suffix in
                          (".cs", ".patch", ".csproj", ".py") else path.read_bytes()).hexdigest()


def inject(path, anchor, hook):
    source = path.read_text()
    if source.count(anchor) != 1:
        raise ValueError(anchor)
    path.write_bytes(source.replace(anchor, anchor + "\n        " + hook).encode())


def build(root, instrument):
    source = root / "source"
    source.mkdir(parents=True)
    data = subprocess.check_output(["git", "archive", "--format=zip", rev, "src/Bosak.Schema",
                                    "Directory.Build.props", "docs/NUGET_README.md", "LICENSE.md", "NOTICE"], cwd=repo)
    with zipfile.ZipFile(io.BytesIO(data)) as archive:
        archive.extractall(source)
    project = source / "src/Bosak.Schema"
    folder = project / "Assessment"
    for name in ("NativeNodeDataCore.cs", "NativeSchemaNodeDataDocument.cs"):
        path = folder / name
        path.write_bytes(path.read_bytes().replace(b"\r\n", b"\n"))
    subprocess.run(["git", "-c", "core.autocrlf=false", "apply", "--no-index", "-"], cwd=source,
                   input=(here / "pair.patch").read_bytes().replace(b"\r\n", b"\n"), check=True)
    if instrument:
        inject(folder / "NativeNodeDataCore.cs", "var elementValue = Project(first);",
               '(AppContext.GetData("Pair.Between") as Action)?.Invoke();')
        runner = folder / "NativeSessionRunner.cs"
        runner.write_bytes(runner.read_text().replace("try { return session.Run(",
            'try { (AppContext.GetData("Pair.Run") as Action)?.Invoke(); return session.Run(').encode())
    subprocess.run(["dotnet", "build", here / "PairReview.csproj", "-c", "Release", "--artifacts-path",
                    root / "out", f"-p:SchemaProject={project / 'Bosak.Schema.csproj'}", f"-p:PriceSource={price}",
                    "-p:MinVerSkip=true", "-p:NuGetAudit=false", f"-p:RestorePackagesPath={cache}",
                    "--source", cache, "-v:q"], check=True, stdout=sys.stderr, timeout=180)
    out = root / "out/bin/PairReview/release"
    core = {name: value for name, value in signed.items() if name.startswith("Bosak.") and name != "Bosak.Schema.dll"}
    if len(core) != 9 or any(digest(out / name) != value for name, value in core.items()):
        raise ValueError("Core assemblies differ from signed replay")
    return out / "PairReview.dll"


def run(dll, mode):
    return json.loads(subprocess.check_output(["dotnet", dll, plan, mode], timeout=120))


if digest(plan) != "e3e569fc67dd67a224adc1fab1163cd1f91f15d3bfa374bdc58a51455bd4b62a" or \
        digest(price) != "f19e6565a2a9b35598260238f62ffdb7babab092937d7e9ddc7b3e18e99a656d":
    raise ValueError("Price fixture changed")
with tempfile.TemporaryDirectory() as temp:
    root = Path(temp)
    counts = run(build(root / "probe", True), "instrument")
    dll = build(root / "plain", False)
    batches = [run(dll, mode)["rows"] for mode in ("pair", "separate") * 2]
medians = {label: {metric: statistics.median(row[metric] for batch in batches for row in batch
                                           if row["pair"] == flag) for metric in ("ms", "bytes")}
           for flag, label in enumerate(("separate", "pair"))}
print(json.dumps(dict(schema=rev, sdk=subprocess.check_output(["dotnet", "--version"], text=True).strip(),
                      inputs={f.name: digest(f) for f in [plan, price, here / "Program.cs", here / "pair.patch",
                                                          here / "PairReview.csproj", Path(__file__)]},
                      counts=counts, documentsPerBatch=8, batches=batches, medians=medians), indent=2))
