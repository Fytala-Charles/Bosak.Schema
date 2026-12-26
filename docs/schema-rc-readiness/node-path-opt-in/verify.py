"""Verify default and opt-in behavior on an isolated Schema build."""
import argparse
import hashlib
import io
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
PIN = "cddb2bbc2ebfe7416ccd26f4caace12eccc15df0"


def check(ok, message):
    if not ok:
        raise ValueError(message)


def edit(file, version, *changes):
    text = file.read_text(encoding="utf-8")
    for before, after in changes:
        check(text.count(before) == 1, "Source drift: " + before)
        text = text.replace(before, after)
    i = text.index("\n", text.rindex("//                      | Charles Korthout |"))
    note = "Isolated node path compatibility test."
    history = f"\n//                      | Charles Korthout | {version:5} | 26-12-2026     | {note:88} |"
    file.write_text(text[:i] + history + text[i:], encoding="utf-8")


def dotnet(project):
    subprocess.run(["dotnet", "build", str(project), "-c", "Release", "-v:q",
                    "-p:MinVerVersionOverride=0.57.0-alpha.111.local", "-p:NuGetAudit=false",
                    "--source", str(Path.home() / ".nuget/packages")], cwd=project.parent,
                   check=True, timeout=300)


def run(work):
    data = subprocess.check_output(["git", "archive", "--format=zip", PIN, "src/Bosak.Schema",
                                    "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                                    "docs/NUGET_README.md", "docs/schema-rc-readiness/recursive-capacity-review",
                                    "docs/schema-rc-readiness/recursive-choice-review", "docs/schema-rc-readiness/node-path-compatibility",
                                    "docs/schema-rc-readiness/xslt-beta12", "docs/schema-rc-readiness/recursive-int-choice",
                                    "tests/Bosak.Schema.PublicConsumer.Tests/LocalStringKeyScopeTests.cs"],
                                   cwd=next(p for p in HERE.parents if (p / '.git').exists()))
    with zipfile.ZipFile(io.BytesIO(data)) as archive:
        archive.extractall(work)
    base = work / "docs/schema-rc-readiness"
    trial = base / "recursive-capacity-review"
    capacity = runpy.run_path(str(trial / "capacity.py"))
    plan = capacity["inputs"]()
    test = work / "tests/Bosak.Schema.PublicConsumer.Tests/LocalStringKeyScopeTests.cs"
    schema = test.read_text(encoding="utf-8").split('"""')[1]
    end = schema.index("</xs:complexType>", schema.index('<xs:complexType name="List">'))
    plan["schema"] = schema[:end] + '<xs:attribute name="label" type="xs:string"/>' + schema[end:]
    path = work / "plan.json"
    path.write_text(json.dumps(plan), encoding="utf-8")
    lib = work / "src/Bosak.Schema"
    earlier = base / "node-path-compatibility"
    previous = json.loads((earlier / "results.json").read_bytes())
    matrix = json.loads((trial / "capacity.json").read_bytes())
    dependencies = json.loads((base / "recursive-int-choice/package-replay.json").read_bytes())["dependencies"]

    def client(name, source, explicit=False):
        project = work / name
        project.mkdir()
        target = project / "Program.cs"
        if explicit:
            edit(source, "0.2", ("256, 16, 256, 1024);",
                                 "256, 16, 256, 1024) { AllowFourStepPaths = bool.Parse(args[2]) };"))
        shutil.copyfile(source, target)
        csproj = project / (name + ".csproj")
        csproj.write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
                          '</PropertyGroup><ItemGroup><ProjectReference Include="../src/Bosak.Schema/Bosak.Schema.csproj"/>'
                          '</ItemGroup></Project>', encoding="utf-8")
        dotnet(csproj)
        host = project / "bin/Release/net10.0"
        check({f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in host.glob("Bosak.X*.dll")}
              == dependencies, "Core drift")
        return host / (name + ".dll")

    paths = earlier / "Paths.cs.txt"
    probe = trial / "Probe.cs.txt"
    legacy = [client("LegacyPaths", paths), client("LegacyCapacity", probe)]
    src = lib / "Assessment"
    edit(src / "NativeSchemaSessionOptions.cs", "0.8",
         ("    internal NativeNumericLimits NumericLimits", """    /// <summary>Allows four child indexes and five recursive choice levels for this session.</summary>
    public bool AllowFourStepPaths { get; init; }

    internal NativeNumericLimits NumericLimits"""))
    forward = ("importedTypeNamespaces, chameleonOrigins, redefinedBase);",
               "importedTypeNamespaces, chameleonOrigins, redefinedBase, options.AllowFourStepPaths);")
    edit(src / "NativeDecimalSessionCore.cs", "0.25", forward)
    edit(src / "NativeNodeDataCore.cs", "0.11", forward,
         ("path.Length > 3", "path.Length > (options.AllowFourStepPaths ? 4 : 3)"))
    edit(src / "NativeDecimalSchema.cs", "1.178",
         ("NativeRedefinedComplexBase? redefinedBase)",
          "NativeRedefinedComplexBase? redefinedBase, bool fourSteps = false)"),
         ("anonymousSimple, patternCompilation, redefinedBase);",
          "anonymousSimple, patternCompilation, redefinedBase, fourSteps);"))
    edit(src / "NativeNestedSchema.cs", "0.317",
         ("NativeRedefinedComplexBase? redefinedBase)", "NativeRedefinedComplexBase? redefinedBase, bool fourSteps)"),
         ("private const int RecursiveChoiceDepth = 4;", "private int recursiveChoiceDepth = 4;"),
         ("recursiveIntChoice = shared.recursiveIntChoice,",
          "recursiveIntChoice = shared.recursiveIntChoice, recursiveChoiceDepth = shared.recursiveChoiceDepth,"),
         ("recursiveIntChoice = true };", "recursiveIntChoice = true, recursiveChoiceDepth = fourSteps ? 5 : 4 };"),
         ("RecursiveChoiceDepth, 0);", "plan.recursiveChoiceDepth, 0);"),
         ("ownerPath.Length + 1 < RecursiveChoiceDepth", "ownerPath.Length + 1 < plan.recursiveChoiceDepth"))
    clients = [client("Paths", paths, True), client("Capacity", probe, True)]
    interleaved = client("Interleaved", HERE / "Interleaved.cs.txt")
    assembly = interleaved.parent / "Bosak.Schema.dll"
    for binary in legacy:
        shutil.copyfile(assembly, binary.parent / assembly.name)
    report = {}
    for mode in ("legacy", "disabled", "enabled"):
        values = []
        for binary in legacy if mode == "legacy" else clients:
            check((binary.parent / assembly.name).read_bytes() == assembly.read_bytes(), "Assembly mismatch")
            output = work / f"{mode}-{binary.stem}.json"
            subprocess.run(["dotnet", str(binary), str(path), str(output), str(mode == "enabled")],
                           cwd=work, check=True, timeout=180)
            values.append(json.loads(output.read_bytes()))
        details, rows = values
        expected = matrix["extended" if mode == "enabled" else "width"]
        check(rows == [dict(row, pathRefusals=0) for row in expected], "Capacity or typed read drift")
        observation = dict(paths=details, cases=len(rows), readsPerRoute=sum(r["reads"] for r in rows))
        check(observation == previous["combined" if mode == "enabled" else "control"], "Contract drift")
        report[mode] = observation
        print(mode, len(rows), "cases", observation["readsPerRoute"], "reads per route", flush=True)
    subprocess.run(["dotnet", str(interleaved), str(path)], cwd=work, check=True, timeout=120)
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        report = run(Path(tmp))
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as out:
            json.dump(report, out, indent=2)
            out.write("\n")
    else:
        check(report == json.loads((HERE / "results.json").read_bytes()), "Path behavior drift")
