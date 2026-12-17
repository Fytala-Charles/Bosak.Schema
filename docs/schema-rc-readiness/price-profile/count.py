"""Generate and run a counter-only copy of Core Runtime in a fresh scratch directory."""
import io
import json
from pathlib import Path
import re
import shutil
import subprocess
import sys
import zipfile

root = Path(__file__).resolve().parent
plan = root.parent / "price-beta12/plan.json"
revision = json.loads(plan.read_bytes())["core"]
core, binary, work = map(lambda value: Path(value).resolve(), sys.argv[1:4])
work.mkdir(parents=True, exist_ok=False)
prefix = "src/Bosak.XPath.Runtime/"
archive = subprocess.check_output(["git", "-C", str(core), "archive", "--format=zip", revision, prefix])
with zipfile.ZipFile(io.BytesIO(archive)) as files:
    files.extractall(work)
source = work / prefix
targets = {
    "QueryNodeFacts": ["CheckStored", "CheckFacts", "CheckBinding", "CheckLive"],
    "QueryTypedContainer": ["ValidateStored", "CheckContainer", "Check"],
    "QuerySourceSession": ["RequireMember", "CheckSource", "CheckEnvironment"],
    "QueryProviderOperationScope": ["CheckActive"],
    "SchemaOperationLeaseSet": ["Check"],
}
fields = []
for name, methods in targets.items():
    path = source / "Vm" / (name + ".cs")
    text = path.read_text(encoding="utf-8-sig")
    for method in methods:
        key = name + "_" + method
        pattern = rf"\bvoid {method}\([^)]*\)\s*\{{"
        text, changes = re.subn(pattern, lambda m: m[0] + f" ReviewCounts.{key}++;", text)
        if changes != 1:
            raise ValueError(f"{key}: {changes} matches")
        fields.append(key)
    path.write_text(text, encoding="utf-8")
# Only the disposable single-caller build contains these fields.
with (source / "Vm/QueryNodeFacts.cs").open("a", encoding="utf-8") as file:
    file.write("\ninternal static class ReviewCounts { internal static long " + ", ".join(fields) + "; }\n")

project = source / "Bosak.XPath.Runtime.csproj"
text = project.read_text()
for dependency in ("Core", "Compiler", "Providers"):
    name = "Bosak.XPath." + dependency
    old = f'<ProjectReference Include="..\\{name}\\{name}.csproj" />'
    if old not in text:
        raise ValueError(name)
    text = text.replace(old, f'<Reference Include="{name}" HintPath="$(Payload)/{name}.dll" />')
text = text.replace("<ItemGroup>", '<ItemGroup><Reference Include="Bosak.XPath.Parser" HintPath="$(Payload)/Bosak.XPath.Parser.dll" />', 1)
project.write_text(text, encoding="utf-8")
subprocess.run(["dotnet", "build", str(project), "-c", "Release", "--output", str(work / "runtime"),
                "-p:ImportDirectoryBuildProps=false", "-p:ImportDirectoryBuildTargets=false",
                "-p:Version=1.86.0", "-p:Payload=" + str(binary.parent), "-p:NuGetAudit=false",
                "--source", str(binary.parent), "-v:q"], check=True, timeout=180)
output = work / "run"
output.mkdir()
runtime = "Bosak.XPath.Runtime.dll"
for file in binary.parent.iterdir():
    if file.is_file() and file.name != runtime:
        shutil.copyfile(file, output / file.name)
shutil.copyfile(work / "runtime" / runtime, output / runtime)
for i in range(2):
    destination = work / f"counts{i}.json"
    subprocess.run(["dotnet", str(output / binary.name), str(plan), "counted", str(destination)],
                   check=True, timeout=60)
if (work / "counts0.json").read_bytes() != (work / "counts1.json").read_bytes():
    raise ValueError("Method counts differ between processes")
