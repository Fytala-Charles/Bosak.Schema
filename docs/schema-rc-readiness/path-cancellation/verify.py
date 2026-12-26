"""Exercise deterministic traversal cancellation in a temporary copy of the current source."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
ROOT = BASE.parents[1]
tools = runpy.run_path(str(BASE / "path-qualification/verify.py"))
check, edit, dotnet = (tools[k] for k in ("check", "edit", "dotnet"))


def run(work, enabled):
    files = subprocess.check_output(["git", "ls-files", "-z", "src/Bosak.Schema",
                                     "Directory.Build.props", "global.json", "LICENSE.md",
                                     "NOTICE", "docs/NUGET_README.md"], cwd=ROOT)
    for name in files.decode().split("\0"):
        if name:
            target = work / name
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(ROOT / name, target)
    base = BASE
    trial = base / "recursive-capacity-review"
    capacity = runpy.run_path(str(trial / "capacity.py"))
    plan = capacity["inputs"]()
    test = ROOT / "tests/Bosak.Schema.PublicConsumer.Tests/LocalStringKeyScopeTests.cs"
    schema = test.read_text(encoding="utf-8").split('"""')[1]
    end = schema.index("</xs:complexType>", schema.index('<xs:complexType name="List">'))
    plan["schema"] = schema[:end] + '<xs:attribute name="label" type="xs:string"/>' + schema[end:]
    path = work / "plan.json"
    path.write_text(json.dumps(plan), encoding="utf-8")
    lib = work / "src/Bosak.Schema"
    dependencies = json.loads((base / "recursive-int-choice/package-replay.json").read_bytes())["dependencies"]
    core = lib / "Assessment/NativeNodeDataCore.cs"
    version = "0.13" if enabled else "0.12"
    edit(core, version,
         ("    private IXdmNode Element(", "    internal static Action<string, int>? PathProbe = null;\n    private IXdmNode Element("),
         ("var segments = path.ToArray();", "int depth = 0; var segments = path.ToArray();"),
         ("if (segment < 0)", "depth++; if (segment < 0)"),
         ("                token.ThrowIfCancellationRequested();\n                children.Add(child.NodeValue);",
          '                PathProbe?.Invoke("child", depth);\n                token.ThrowIfCancellationRequested();\n                children.Add(child.NodeValue);'),
         ("node = children[segment];", 'node = children[segment]; PathProbe?.Invoke("selected", depth);'))
    project = work / "Client"
    project.mkdir()
    source = BASE / "path-qualification/Client.cs.txt"
    shutil.copyfile(source, project / "Program.cs")
    if not enabled:
        edit(project / "Program.cs", "0.2", ("foreach (bool enabled in new[] { false, true })",
                                              "foreach (bool enabled in new[] { false })"))
    csproj = project / "Client.csproj"
    csproj.write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
                      '</PropertyGroup><ItemGroup><ProjectReference Include="../src/Bosak.Schema/Bosak.Schema.csproj"/>'
                      '</ItemGroup></Project>', encoding="utf-8")
    dotnet(csproj)
    host = project / "bin/Release/net10.0"
    check({f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in host.glob("Bosak.X*.dll")}
          == dependencies, "Core drift")

    def invoke(action, *extra):
        output = work / "results.json"
        subprocess.run(["dotnet", str(host / "Client.dll"), str(path), str(output), action, *extra],
                       cwd=work, check=True, timeout=300)
        return json.loads(output.read_bytes())

    rows = invoke("cancel")
    expected = {(opt, name, phase, step) for opt in ([False, True] if enabled else [False])
                for name in ("nil", "element", "items", "attribute", "attributeItems", "complex", "missing")
                for phase in ("child", "selected") for step in range(1, 5 if opt else 4)}
    actual = {(r["enabled"], r["name"], r["phase"], r["step"]) for r in rows if r["outcome"] == "cancelled"}
    check(len(rows) == len(expected) and actual == expected, "Cancellation or inventory drift")
    print("Verified", len(rows), "traversal cancellations with original tokens and recovery")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--with-option", action="store_true")
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(Path(tmp), args.with_option)
