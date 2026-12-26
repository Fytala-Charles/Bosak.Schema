"""Run a two-build experiment in temporary directories, without modifying the checkout."""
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
BASE = HERE.parent
ROOT = BASE.parents[1]
PIN = "1d25924d7b2d390ba2bb7350a25f883607fd58ec"
review = runpy.run_path(str(BASE / "recursive-choice-review/verify.py"))
check, read = review["check"], review["read"]


def inputs():
    plan = review["make_plan"]()
    plan["cases"] = [c for c in plan["cases"] if c["member"] == "recursive"]
    for levels in range(7):
        for elements in (14, 15, 16, 17, 18, 19, 20):
            count = elements - 1 - levels
            items = "".join(f"<item>{i - 7}</item>" for i in range(count))
            body = "<bundle>" * levels + items + "</bundle>" * levels
            plan["cases"].append(dict(id=f"bundles-{levels}-total-{elements}", xml=f"<quantity>{body}</quantity>"))
    for name, body in (
        ("shared-limit", "<bundle><item>2</item></bundle>" * 8 + "<item>3</item>"),
        ("shared-over", "<bundle><item>2</item></bundle>" * 9),
        ("bad-last", "<item>0</item>" * 16 + "<item>2147483648</item>"),
        ("recovery", "<bundle><item>-1</item></bundle>"),
    ):
        plan["cases"].append(dict(id=name, xml=f"<quantity>{body}</quantity>"))
    return plan


def expected(case, mode):
    extended = mode != "control"
    key = case["id"]
    if key.startswith("bundles-"):
        _, depth, _, elements = key.split("-")
        return "Valid" if int(depth) + 2 <= (5 if mode == "extended" else 4) and int(elements) <= (18 if extended else 16) else "Unsupported"
    if key == "four-levels":
        return "Valid" if mode == "extended" else "Unsupported"
    if key in { "sixteen-items", "seventeen-items", "shared-limit"}:
        return "Valid" if extended else "Unsupported"
    if key == "shared-over":
        return "Unsupported"
    if key == "bad-last":
        return "Invalid" if extended else "Unsupported"
    return "Invalid" if case.get("xslt") == "TransformError" else "Valid"


def build(work, source, mode):
    with zipfile.ZipFile(io.BytesIO(source)) as archive:
        archive.extractall(work)
    schema = work / "src/Bosak.Schema"
    if mode != "control":
        path = schema / "Assessment/NativeNestedSchema.cs"
        text = path.read_text(encoding="utf-8")
        for old, new in (
            ("private const int RecursiveChoiceDepth = 4;",
             "private const int RecursiveChoiceDepth = 5;\n    private const int RecursiveChoiceElements = 18;"),
            ("ScalarSequenceOccurrenceLimit, ScalarSequenceOccurrenceLimit - 1, RecursiveChoiceDepth",
             "RecursiveChoiceElements, RecursiveChoiceElements - 1, RecursiveChoiceDepth"),
            ("states.Count < ScalarSequenceOccurrenceLimit && ownerPath.Length + 1 < RecursiveChoiceDepth",
             "states.Count < RecursiveChoiceElements && ownerPath.Length + 1 < RecursiveChoiceDepth"),
        ):
            check(text.count(old) == 1, "Source drift")
            if mode == "width":
                new = new.replace("RecursiveChoiceDepth = 5;", "RecursiveChoiceDepth = 4;")
            text = text.replace(old, new)
        history = text.index("\n", text.rindex("//                      | Charles Korthout |"))
        note = "Isolated 18-element choice experiment."
        text = text[:history] + f"\n//                      | Charles Korthout | 0.316 | 26-12-2026     | {note:88} |" + text[history:]
        path.write_text(text, encoding="utf-8")
    project = work / "probe"
    project.mkdir()
    shutil.copyfile(HERE / "Probe.cs.txt", project / "Program.cs")
    (project / "Probe.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup>'
        '<ItemGroup><ProjectReference Include="../src/Bosak.Schema/Bosak.Schema.csproj" /></ItemGroup></Project>',
        encoding="utf-8")
    subprocess.run(["dotnet", "build", "Probe.csproj", "-c", "Release", "-v:q",
                    "-p:MinVerVersionOverride=0.57.0-alpha.106.local", "-p:NuGetAudit=false",
                    "--source", str(Path.home() / ".nuget/packages")], cwd=project, check=True, timeout=300)
    host = project / "bin/Release/net10.0"
    actual = {f.name: hashlib.sha256(f.read_bytes()).hexdigest() for f in host.glob("Bosak.X*.dll")}
    check(actual == read(BASE / "recursive-int-choice/package-replay.json")["dependencies"], "Core drift")
    return host / "Probe.dll"


def run():
    source = subprocess.check_output(["git", "archive", "--format=zip", PIN, "src/Bosak.Schema",
                                      "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                                      "docs/NUGET_README.md"], cwd=ROOT)
    plan = inputs()
    results = {}
    with tempfile.TemporaryDirectory() as temp:
        path = Path(temp) / "plan.json"
        path.write_text(json.dumps(plan), encoding="utf-8")
        for key in ("control", "extended", "width"):
            work = Path(temp) / key
            host = build(work, source, key)
            output = work / "results.json"
            subprocess.run(["dotnet", str(host), str(path), str(output)], cwd=work, check=True, timeout=120)
            rows = read(output)
            check(len(rows) == len(plan["cases"]), "Incomplete probe")
            for case, row in zip(plan["cases"], rows):
                check(row["id"] == case["id"] and row["outcome"] == expected(case, key), str(row))
                beyond = case["id"].startswith("bundles-3-") or case["id"] == "four-levels"
                expected_refusals = row["reads"] if beyond and key == "extended" else 0
                check(row["pathRefusals"] == expected_refusals, str(row))
            results[key] = rows
            print(key, len(rows), "cases", sum(row["reads"] for row in rows), "scalar reads", sum(row["pathRefusals"] for row in rows), "node path refusals")
    return results


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    outcomes = run()
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(outcomes, stream, indent=2)
            stream.write("\n")
    else:
        check(outcomes == read(HERE / "capacity.json"), "Capacity result drift")
