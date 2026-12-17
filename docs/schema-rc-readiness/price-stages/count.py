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
# Record monotonically increasing totals at each boundary. The original probe
# resets every long in ReviewCounts immediately before a single public read.
methods = fields.copy()
snapshots = []


def mark(stage):
    names = [stage + "__" + key for key in methods]
    fields.extend(names + [stage + "__visits"])
    body = "".join(f"{name}={key};" for name, key in zip(names, methods))
    snapshots.append(f"internal static void {stage}(){{{stage}__visits++;{body}}}")
    return f"ReviewCounts.{stage}();"


def instrument(name, edits):
    path = source / "Vm" / (name + ".cs")
    code = path.read_text(encoding="utf-8")
    for anchor, replacement in edits:
        if code.count(anchor) != 1:
            raise ValueError(f"{name}: ambiguous boundary {anchor}")
        code = code.replace(anchor, replacement)
    path.write_text(code, encoding="utf-8")


def after(anchor, stage):
    return anchor, anchor + mark(stage)


instrument("QueryNodeFacts", [
    after("var group=cache.Find(container,_origin);", "Lookup"),
    ("var captured=reader.Read().Capture();CheckStored();",
     "var observed=reader.Read();" + mark("ReadReturn") +
     "var captured=observed.Capture();" + mark("Capture") + "CheckStored();" + mark("PostCapture")),
    after("group=new QueryTypedScalarCache.Group(cache,container,_origin,captured.Governing,captured.List,captured.Cells);", "Group"),
    after("reader.ValidateStored(group.Governing,group.Cells);CheckStored();", "Stored"),
    after("var registration=new QueryTypedScalarRegistration(cache,_operation,_snapshot,reader,group);", "Registration"),
    after("CheckStored();var installed=registration.Commit(faultAfter);CheckStored();", "AfterCommit"),
    after('if(installed.Count!=group.Cells.Length)throw new ArgumentException("Issued container shape changed.");', "Count"),
    ("installed.Check();CheckStored();return result;",
     mark("Transport") + "installed.Check();CheckStored();" + mark("Final") + "return result;"),
])
instrument("QueryTypedContainer", [
    after('CheckContainer();var evidence=item.TypeEvidence??throw new ArgumentException("Default atomic cell has no evidence.");', "Evidence"),
    after("var declared=Read(evidence,static e=>e.DeclaredType);", "Declared"),
    after("OwnType(declared);", "OwnDeclared"),
    after("var actual=Read(evidence,static e=>e.ActualType);", "Actual"),
    ("OwnType(actual);\n        var origin=", "OwnType(actual);" + mark("OwnActual") + "var origin="),
    after("var origin=Read(evidence,static e=>e.OriginalAssessment);", "Origin"),
    ("ValidatePayload(value);\n        CheckContainer();return new(value,declared,actual,origin);",
     "ValidatePayload(value);" + mark("Payload") + "CheckContainer();return new(value,declared,actual,origin);"),
    after("CheckContainer();var governing=Read(_value,static v=>v.GoverningType);OwnType(governing);", "Governing"),
    after("bool isList=Read(_value,static v=>v.IsList);", "ListFlag"),
    after("CheckContainer();bool single=_value.TryGetSingleAtomic(out var item);CheckContainer();", "Atomic"),
    ("if(single)cells=ImmutableArray.Create(Validate(item));",
     "if(single){cells=ImmutableArray.Create(Validate(item));" + mark("ValidateAtomic") + "}"),
])
instrument("QueryTypedScalarCache", [
    ("CheckProvider();\n        // Allocate", mark("BeforeProvider") + "CheckProvider();" + mark("Provider") + "\n        // Allocate"),
    after("var result=new QueryRegisteredTypedContainer(_cache,_reader,_group);", "DeliveryObject"),
    after("var committed=_cache.Install(_operation,_group,faultAfter);", "Install"),
    after("result.Select(committed);", "SelectGroup"),
    ("        result.Check();return result;", "        result.Check();" + mark("CommitCheck") + "return result;"),
])

# Only the disposable single-caller build contains these fields.
with (source / "Vm/QueryNodeFacts.cs").open("a", encoding="utf-8") as file:
    file.write("\ninternal static class ReviewCounts { internal static long " + ", ".join(fields) + ";" + "\n".join(snapshots) + " }\n")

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
