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
# Record direct calls to the guarded issuer separately from the facts it checks.
def edit(name, replacements):
    path = source / "Vm" / (name + ".cs")
    code = path.read_text(encoding="utf-8")
    for anchor, replacement in replacements:
        if code.count(anchor) != 1:
            raise ValueError(f"{name}: ambiguous boundary {anchor}")
        code = code.replace(anchor, replacement)
    path.write_text(code, encoding="utf-8")


def before(anchor, operation):
    return anchor, "ReviewCounts." + operation + ";" + anchor


edit("QueryNodeFacts", [
    before("reader.ValidateStored(group.Governing,group.Cells);", "Site=1"),
    before("if(installed.Count!=group.Cells.Length)", "Site=4"),
    before("if(sequence is null)result=installed.GetTransport(0);", "Site=5"),
    before("installed.Check();CheckStored();return result;", "Site=6"),
    before("var result=owner._issuer.OwnsContainer(", "Container++;ReviewCounts.Tail=1"),
    before("var result=owner._issuer.OwnsInput(", "Input++;ReviewCounts.Tail=ReviewCounts.Tail*10+2"),
    before("var result=owner._issuer.OwnsOrigin(", "Origin++;ReviewCounts.Tail=ReviewCounts.Tail*10+3"),
])
edit("QueryTypedScalarCache", [
    before("_reader.ValidateStored(_group.Governing,_group.Cells);}", "Site=2"),
    before("        result.Check();return result;", "Site=3"),
    before("var committed=_cache.Install(_operation,_group,faultAfter);", "Install++"),
    ("internal void Check(Group group)\n    {", "internal void Check(Group group)\n    {ReviewCounts.CacheCheck++;"),
])
edit("QueryTypedContainer", [
    before("ReviewCounts.QueryTypedContainer_ValidateStored++;", "Enter()"),
    ("CheckContainer();\n    }\n    private void ValidatePayload", "CheckContainer();ReviewCounts.Exit();\n    }\n    private void ValidatePayload"),
])
fields.extend(["Input", "Origin", "Container", "Install", "CacheCheck"])
metrics = fields.copy()
fields.extend(["Site", "Tail"])
methods = []
for boundary in ("Enter", "Exit"):
    code = [f"internal static void {boundary}(){{switch(Site){{"]
    for site in range(1, 7):
        code.append(f"case {site}:")
        prefix = f"{boundary}{site}__"
        fields.append(prefix + "visits")
        code.append(prefix + "visits++;")
        for key in metrics + ["Tail"]:
            fields.append(prefix + key)
            code.append(f"{prefix}{key}={key};")
        code.append("break;")
    code.append("}}")
    methods.append("\n".join(code))
with (source / "Vm/QueryNodeFacts.cs").open("a", encoding="utf-8") as file:
    file.write("\ninternal static class ReviewCounts { internal static long " + ", ".join(fields) + ";\n" +
               "\n".join(methods) + "\n}\n")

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
