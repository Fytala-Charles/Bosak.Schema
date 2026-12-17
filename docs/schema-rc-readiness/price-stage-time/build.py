"""Build an unmodified or timestamped copy of Core Runtime in a fresh scratch directory."""
import io
import json
from pathlib import Path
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
fields = []


def mark(stage):
    fields.append(stage)
    return f"ReviewTimes.{stage}=System.Diagnostics.Stopwatch.GetTimestamp();"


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


if sys.argv[4] == "timed":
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

    with (source / "Vm/QueryNodeFacts.cs").open("a", encoding="utf-8") as file:
        file.write("\ninternal static class ReviewTimes { internal static long " + ", ".join(fields) + "; }\n")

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
