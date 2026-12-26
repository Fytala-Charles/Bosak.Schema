"""Run one compiled client with the original and two isolated Schema builds."""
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
PIN = "e7fbbdd103685c413559a1850b39c443f30cfd85"


def check(ok, message):
    if not ok:
        raise ValueError(message)


def edit(file, before, after, version):
    text = file.read_text(encoding="utf-8")
    check(text.count(before) == 1, "Source drift")
    i = text.index("\n", text.rindex("//                      | Charles Korthout |"))
    note = "Isolated node path compatibility test."
    history = f"\n//                      | Charles Korthout | {version:5} | 26-12-2026     | {note:88} |"
    file.write_text((text[:i] + history + text[i:]).replace(before, after), encoding="utf-8")


def dotnet(project):
    subprocess.run(["dotnet", "build", str(project), "-c", "Release", "-v:q",
                    "-p:MinVerVersionOverride=0.57.0-alpha.109.local", "-p:NuGetAudit=false",
                    "--source", str(Path.home() / ".nuget/packages")], cwd=project.parent,
                   check=True, timeout=300)


def run(work):
    data = subprocess.check_output(["git", "archive", "--format=zip", PIN, "src/Bosak.Schema",
                                    "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                                    "docs/NUGET_README.md", "docs/schema-rc-readiness/recursive-capacity-review",
                                    "docs/schema-rc-readiness/recursive-choice-review",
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
    binaries = {}
    for name, source in (("Paths", HERE / "Paths.cs.txt"), ("Capacity", trial / "Probe.cs.txt")):
        project = work / name
        project.mkdir()
        shutil.copyfile(source, project / "Program.cs")
        csproj = project / (name + ".csproj")
        csproj.write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
                          '</PropertyGroup><ItemGroup><ProjectReference Include="../src/Bosak.Schema/Bosak.Schema.csproj"/>'
                          '</ItemGroup></Project>', encoding="utf-8")
        dotnet(csproj)
        binaries[name] = project / "bin/Release/net10.0" / (name + ".dll")
    previous = json.loads((trial / "capacity.json").read_bytes())
    dependencies = json.loads((base / "recursive-int-choice/package-replay.json").read_bytes())["dependencies"]
    report = {}
    for mode in ("control", "path", "combined"):
        if mode == "path":
            edit(lib / "Assessment/NativeNodeDataCore.cs", "path.Length > 3", "path.Length > 4", "0.11")
        if mode == "combined":
            edit(lib / "Assessment/NativeNestedSchema.cs", "RecursiveChoiceDepth = 4", "RecursiveChoiceDepth = 5", "0.317")
        if mode != "control":
            dotnet(lib / "Bosak.Schema.csproj")
        values = {}
        for name, binary in binaries.items():
            shutil.copyfile(lib / "bin/Release/net10.0/Bosak.Schema.dll", binary.parent / "Bosak.Schema.dll")
            check({f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in binary.parent.glob("Bosak.X*.dll")}
                  == dependencies, "Core drift")
            output = work / f"{mode}-{name}.json"
            subprocess.run(["dotnet", str(binary), str(path), str(output)], cwd=work, check=True, timeout=180)
            values[name] = json.loads(output.read_bytes())
        rows = values["Capacity"]
        expected = previous["extended" if mode == "combined" else "width"]
        check(rows == [dict(row, pathRefusals=0) for row in expected], "Capacity or typed read drift")
        report[mode] = dict(paths=values["Paths"], cases=len(rows), readsPerRoute=sum(r["reads"] for r in rows))
        print(mode, report[mode], flush=True)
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
