"""Isolate optional fixed integer behavior without changing schema assessment."""
from itertools import product


def controls():
    uri = "https://example.test/entry.xsd"
    for level, owner, form, size, mode in product(
            ("root", "nested"), ("named", "inline"), ("direct", "group"), (1, 2, 3), ("fixed", "plain")):
        constraint = ' fixed="37"' if mode == "fixed" else ""
        uses = f'<xs:attribute name="n" type="xs:int"{constraint}/>'
        uses += "".join(f'<xs:attribute name="s{i}" type="xs:string"/>' for i in range(1, size))
        group = ""
        if form == "group":
            group = f'<xs:attributeGroup name="g">{uses}</xs:attributeGroup>'
            uses = '<xs:attributeGroup ref="g"/>'
        typename = ' name="T"' if owner == "named" else ""
        definition = f'<xs:complexType{typename}>{uses}</xs:complexType>'
        if owner == "named":
            group += definition
            element = '<xs:element name="item" type="T"/>'
        else:
            element = f'<xs:element name="item">{definition}</xs:element>'
        if level == "nested":
            element = (f'<xs:element name="doc"><xs:complexType><xs:sequence>{element}</xs:sequence>'
                       '</xs:complexType></xs:element>')
        schema = f'<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">{group}{element}</xs:schema>'
        cases = []
        for label, attrs in (("absent", ""), ("equal", 'n="37"'), ("equivalent", 'n="+037"'),
                             ("different", 'n="38"'), ("bad", 'n="bad"'), ("extra", 'n="37" other="x"')):
            xml = f"<item {attrs}/>"
            if level == "nested":
                xml = f"<doc>{xml}</doc>"
            cases.append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
        yield dict(id=f"{level}/{owner}/{form}/{size}/{mode}", stage="audit97-closed-catalog",
                   original=False, rootUri=uri, documents={uri: schema}, cases=cases)

def verify(folder):
    import json
    from pathlib import Path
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
                (level, owner, size) == ("nested", "named", "3")):
            expected = "Unsupported"
        if ("error" in row or (row["id"], row["caseId"]) != (name, label) or
                row["scalarCompile"] != "Valid" or row["nodeCompile"] != "Valid" or
                row["scalarAssessment"] != expected or row["nodeAssessment"] != expected):
            raise ValueError(f"{name} {label}: {row}")
    if len(rows) != 288:
        raise ValueError("fixed control inventory")
    print("Verified 288 fixed attribute observations across 48 schemas.")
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
