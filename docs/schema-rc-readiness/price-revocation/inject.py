"""Generate and run an issuer revocation probe in a copy of Core Runtime in a fresh scratch directory."""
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
def edit(name, replacements):
    path = source / "Vm" / (name + ".cs")
    code = path.read_text(encoding="utf-8")
    for anchor, replacement in replacements:
        if code.count(anchor) != 1:
            raise ValueError(f"{name}: ambiguous boundary {anchor}")
        code = code.replace(anchor, replacement)
    path.write_text(code, encoding="utf-8")


# Insert a forwarding issuer at the original-node scalar read only.
edit("QueryNodeFacts", [
    ("new GuardedIssuer(this),_input,_origin,container,_atoms,_digits,_scale,_token);\n        var group=cache.Find",
     "new ReviewIssuer(new GuardedIssuer(this)),_input,_origin,container,_atoms,_digits,_scale,_token);\n        var group=cache.Find"),
    ("if(installed.Count!=group.Cells.Length)", "ReviewIssuer.Enter(4);if(installed.Count!=group.Cells.Length)"),
    ("if(sequence is null)result=installed.GetTransport(0);",
     "ReviewIssuer.Enter(5);if(sequence is null){result=installed.GetTransport(0);ReviewIssuer.Note(\"transport\");}"),
    ("installed.Check();CheckStored();return result;",
     'ReviewIssuer.Enter(6);installed.Check();CheckStored();ReviewIssuer.Note("atomized");return result;'),
])
with (source / "Vm/QueryNodeFacts.cs").open("a", encoding="utf-8") as file:
    file.write("""
internal sealed class ReviewIssuer(IQueryTypedContainerIssuer inner) : IQueryTypedContainerIssuer
{
    internal static int Target;
    internal static bool Late;
    internal static string Events = "";
    private static int site, ordinal;
    private static bool pending, revoked;
    internal static void Reset(int target, bool late)
    {
        Target = target;
        Late = late;
        Events = "";
        site = ordinal = 0;
        pending = revoked = false;
    }
    internal static void Note(string message) => Events += message + " ";
    internal static void Enter(int next)
    {
        if (site != 0 && ordinal != 9) throw new InvalidOperationException("Unexpected question count");
        site = next;
        ordinal = 0;
        Note("site" + next);
    }
    SchemaQueryEnvironment IQueryTypedContainerIssuer.Environment => inner.Environment;
    ISchemaAuthority IQueryTypedContainerIssuer.Authority => inner.Authority;
    void IQueryTypedContainerIssuer.ThrowIfUnavailable(CancellationToken token) => inner.ThrowIfUnavailable(token);
    bool IQueryTypedContainerIssuer.OwnsInput(ISchemaAssessmentInput input, IQuerySourceInput current)
    {
        if (pending)
        {
            pending = false;
            revoked = true;
            Note("revoke");
        }
        bool answer = inner.OwnsInput(input, current);
        if (revoked) Note(answer ? "input" : "input-denied");
        return answer;
    }
    bool IQueryTypedContainerIssuer.OwnsOrigin(ISchemaAssessmentOrigin origin, ISchemaAssessmentInput input,
        IQuerySourceInput current)
    {
        bool answer = inner.OwnsOrigin(origin, input, current);
        if (revoked) Note(answer ? "origin" : "origin-denied");
        return answer;
    }
    bool IQueryTypedContainerIssuer.OwnsContainer(ISchemaTypedValue value, ISchemaAssessmentInput input,
        IQuerySourceInput current, ISchemaAssessmentOrigin? origin)
    {
        bool answer = inner.OwnsContainer(value, input, current, origin);
        if (!answer) throw new InvalidOperationException("Unexpected underlying refusal");
        if (site == 0) return answer;
        ordinal++;
        if (site == Target && ordinal == 9)
        {
            if (Late) { pending = true; Note("accepted9"); }
            else { revoked = true; Note("revoke"); }
        }
        if (revoked) Note("denied" + ordinal);
        return !revoked;
    }
}
""")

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
    subprocess.run(["dotnet", str(output / binary.name), str(plan), "wrapped", str(destination)],
                   check=True, timeout=60)
if (work / "counts0.json").read_bytes() != (work / "counts1.json").read_bytes():
    raise ValueError("Method counts differ between processes")
