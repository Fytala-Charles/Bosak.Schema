"""Compare the original omission matrix and verify augmented XML on the current package."""
from pathlib import Path
import runpy

controls = runpy.run_path(str(Path(__file__).resolve().parent.parent / "imported-choice-attributes/fixed_controls.py"))["controls"]


def verify(folder):
    import json
    import shutil
    import subprocess

    trials = list(controls())
    path = folder / "fixed.input.json"
    path.write_text(json.dumps(trials), encoding="utf-8")
    result = folder / "fixed.output.json"
    subprocess.run(["dotnet", "Compare.dll", path.name, result.name, "2026"], cwd=folder, check=True, timeout=180)
    rows = json.loads(result.read_text(encoding="utf-8-sig"))
    for (name, case), row in zip(((g["id"], c) for g in trials for c in g["cases"]), rows, strict=True):
        level, owner, form, size, mode = name.split("/")
        label = case["id"]
        fixed = mode == "fixed"
        expected = "Invalid" if label in ("bad", "extra") or fixed and label == "different" else "Valid"
        if fixed and label == "absent" and not (
                (level, owner, form) == ("root", "inline", "direct") or
                (level, owner) == ("nested", "inline") or
                (level, owner, size) == ("nested", "named", "3")):
            expected = "Unsupported"
        if ("error" in row or (row["id"], row["caseId"]) != (name, label) or
                row["scalarCompile"] != "Valid" or row["nodeCompile"] != "Valid" or
                row["scalarAssessment"] != expected or row["nodeAssessment"] != expected):
            raise ValueError(f"{name} {label}: {row}")
    if len(rows) != 288:
        raise ValueError("fixed control inventory")
    print("Verified 288 fixed attribute observations across 48 schemas.")
    for suite in ("choices", "remaining"):
        cases = json.loads((folder / f"{suite}.input.json").read_text(encoding="utf-8"))
        outcomes = json.loads((folder / f"{suite}.output.json").read_text(encoding="utf-8-sig"))
        selected = {(r["id"], r["caseId"]): r["scalarAssessment"] for r in outcomes
                    if r["id"].startswith(("attgC006/", "attgC007/")) and "/plain/" not in r["id"]
                    and r["caseId"] in ("probe-0", "probe-5", "probe-6") and r["scalarCompile"] == "Valid"}
        for trial in cases:
            trial["cases"] = [dict(c, verdict=selected[trial["id"], c["id"]]) for c in trial["cases"]
                              if (trial["id"], c["id"]) in selected]
            if trial["cases"]:
                trials.append(trial)
    path.write_text(json.dumps(trials), encoding="utf-8")
    project = folder / "probe"
    project.mkdir()
    shutil.copyfile(Path(__file__).with_name("FixedProbe.cs"), project / "FixedProbe.cs")
    (project / "Probe.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Bosak.Schema"><HintPath>../Bosak.Schema.dll</HintPath></Reference>
  </ItemGroup>
</Project>""", encoding="utf-8")
    subprocess.run(["dotnet", "build", "-c", "Release", "--verbosity", "quiet"], cwd=project, check=True, timeout=120)
    host = project / "bin/Release/net10.0"
    for library in folder.glob("Bosak.*.dll"):
        if (host / library.name).read_bytes() != library.read_bytes():
            raise ValueError(library.name)
    subprocess.run(["dotnet", "Probe.dll", str(path.resolve())], cwd=host, check=True, timeout=120)
