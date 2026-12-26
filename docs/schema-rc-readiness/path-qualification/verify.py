"""Compare path cancellation, API shape and resource use in temporary builds."""
from collections import Counter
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
PIN = "06630380728ba814dfc32a83e496040b510430fb"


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
                    "-p:MinVerVersionOverride=0.57.0-alpha.112.local", "-p:NuGetAudit=false",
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
    dependencies = json.loads((base / "recursive-int-choice/package-replay.json").read_bytes())["dependencies"]
    project = work / "Client"
    project.mkdir()
    shutil.copyfile(HERE / "Client.cs.txt", project / "Program.cs")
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

    def build():
        dotnet(lib / "Bosak.Schema.csproj")
        shutil.copyfile(lib / "bin/Release/net10.0/Bosak.Schema.dll", host / "Bosak.Schema.dll")

    baseline = invoke("api")[0]
    control = work / "control.dll"
    shutil.copyfile(host / "Bosak.Schema.dll", control)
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
    core = src / "NativeNodeDataCore.cs"
    base_text = core.read_text(encoding="utf-8")

    def variant(checked, instrument):
        core.write_text(base_text, encoding="utf-8")
        changes = []
        if checked:
            changes += [
                ("ImmutableArray<int> path, string parameter)", "ImmutableArray<int> path, string parameter, CancellationToken token)"),
                ("nameof(elementPath));", "nameof(elementPath), cancellationToken);"),
                ("nameof(elementPath)), cancellationToken", "nameof(elementPath), cancellationToken), cancellationToken"),
                ("nameof(elementPath)), token", "nameof(elementPath), token), token"),
                ("nameof(ownerElementPath));", "nameof(ownerElementPath), cancellationToken);"),
            ]
        hook = 'PathProbe?.Invoke("child", depth); ' if instrument else ''
        selected = 'PathProbe?.Invoke("selected", depth); ' if instrument else ''
        guard = 'token.ThrowIfCancellationRequested();' if checked else ''
        if instrument:
            changes += [
                ("    private IXdmNode Element(", "    internal static Action<string, int>? PathProbe = null;\n    private IXdmNode Element("),
                ("var segments = path.ToArray();", "int depth = 0; var segments = path.ToArray();"),
                ("if (segment < 0)", "depth++; if (segment < 0)"),
            ]
        changes += [
            ("foreach (var child in node.Children(XdmNodeKind.Element)) children.Add(child.NodeValue);",
             "foreach (var child in node.Children(XdmNodeKind.Element)) { " + hook + guard + " children.Add(child.NodeValue); }"),
            ("node = children[segment];", "node = children[segment]; " + selected + guard),
        ]
        edit(core, "0.12", *changes)
        build()

    report = {}
    for key in ("original", "checked"):
        variant(key == "checked", True)
        rows = invoke("cancel")
        check(len(rows) == 98, "Missing cancellation cases")
        counts = {name: dict(Counter(r["outcome"] for r in rows if r["name"] == name))
                  for name in sorted({r["name"] for r in rows})}
        if key == "checked":
            check(all(r["outcome"] == "cancelled" for r in rows), "Missed cancellation")
        print(key, counts, flush=True)
        report[key] = counts
    variant(True, False)
    candidate = invoke("api")[0]
    old = set(baseline["surface"])
    new = set(candidate["surface"])
    check(old <= new and len(new - old) == 3 and all("AllowFourStepPaths" in m for m in new - old),
          "Unexpected surface delta")
    check(json.loads(candidate["json"]) == dict(json.loads(baseline["json"]), AllowFourStepPaths=False),
          "Default serialization mismatch")
    report.update(added=sorted(new - old), originalJson=baseline["json"], candidateJson=candidate["json"])
    opt = work / "checked.dll"
    shutil.copyfile(host / "Bosak.Schema.dll", opt)
    report["limits"] = invoke("limits")
    payload = work / "options.json"
    payload.write_text(baseline["json"], encoding="utf-8")
    report["oldToNew"] = invoke("json", str(payload))
    check([r["outcome"] for r in report["oldToNew"]] == ["False", "False"], "Legacy input drift")
    shutil.copyfile(control, host / "Bosak.Schema.dll")
    for enabled in (False, True):
        payload.write_text(json.dumps(dict(json.loads(candidate["json"]), AllowFourStepPaths=enabled)), encoding="utf-8")
        rows = invoke("json", str(payload))
        check([r["outcome"] for r in rows] == ["legacy", "JsonException"], "Prior reader drift")
        report["newToOld" + str(enabled)] = rows
    samples = []
    for order in (("control", "checked"), ("checked", "control"), ("control", "checked")):
        pair = {}
        for label in order:
            shutil.copyfile(control if label == "control" else opt, host / "Bosak.Schema.dll")
            pair[label] = invoke("resources")
            check(len(pair[label]) == (2 if label == "control" else 6), "Resource inventory")
            print("Measured", label, flush=True)
        samples.append(pair)
    edit(src / "NativeSchemaSessionOptions.cs", "0.9",
         ("    public bool AllowFourStepPaths",
          "    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]\n    public bool AllowFourStepPaths"))
    build()
    omitted = invoke("api")[0]
    check(omitted["json"] == baseline["json"], "Default shape changed")
    payload.write_text(omitted["json"], encoding="utf-8")
    shutil.copyfile(control, host / "Bosak.Schema.dll")
    readers = invoke("json", str(payload))
    check(all(row["outcome"] == "legacy" for row in readers), "Older reader rejected omitted default")
    report["omittedDefault"] = dict(json=omitted["json"], readers=readers)
    return dict(report, samples=samples)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        report = run(Path(tmp))
    with args.output.open("x", encoding="utf-8", newline="\n") as out:
        json.dump(report, out, indent=2)
        out.write("\n")
