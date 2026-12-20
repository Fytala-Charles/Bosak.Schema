"""Audit the remaining compiler refusals and compare two candidate families."""
import argparse
from collections import Counter
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
from xml.dom import minidom
from xml.etree import ElementTree as ET

HERE = Path(__file__).resolve().parent
XS = "http://www.w3.org/2001/XMLSchema"
WILDS = {"wildH008", "wildG036", "wildG021", "wildG008", "addB037"}
ATTRS = {"attgC025", "attgC026", "attF003", "attJ008", "attMb008", "ctA049"}


def check(condition, message):
    if not condition:
        raise ValueError(message)


def read(path):
    return json.loads(path.read_bytes())


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def verify(groups, rows):
    cases = [(group["id"], case) for group in groups for case in group["cases"]]
    check(len(rows) == len(cases) == len({(name, c["id"]) for name, c in cases}), "row inventory")
    for (name, case), row in zip(cases, rows, strict=True):
        check("error" not in row and (name, case["id"], case["expected"]) ==
              (row["id"], row["caseId"], row["expected"]), "case identity")
        for stage in ("Compile", "Assessment"):
            check(row["scalar" + stage] == row["node" + stage], "session disagreement")


def remaining(groups, rows):
    verify(groups, rows)
    check(len(groups) == len({g["id"] for g in groups}) == 178, "audit group inventory")
    check(Counter((r["scalarCompile"], r["scalarAssessment"]) for r in rows) ==
          {("Valid", "Valid"): 77, ("Valid", "Invalid"): 51, ("Unsupported", None): 68}, "audit totals")
    check(all(r["scalarAssessment"] is None or r["scalarAssessment"].lower() == r["expected"]
              for r in rows), "wrong verdict")
    ids = {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}
    selected = [g for g in groups if g["id"] in ids]
    check(len(ids) == len(selected) == 68 and all(len(g["cases"]) == 1 for g in selected), "group inventory")
    return selected


def variant(group, label):
    copy = deepcopy(group)
    copy["original"] = False
    copy["id"] = label + "/" + group["id"]
    copy["cases"][0]["expected"] = "probe"
    return copy


def type_controls(group):
    for kind in ("string", "anySimpleType"):
        copy = variant(group, kind)
        changed = 0
        for uri, source in group["documents"].items():
            doc = minidom.parseString(source)
            for attr in doc.getElementsByTagNameNS(XS, "attribute"):
                if not attr.hasAttribute("name") or attr.hasAttribute("type") or attr.getElementsByTagNameNS(XS, "simpleType"):
                    continue
                attr.setAttribute("type", (attr.prefix + ":" if attr.prefix else "") + kind)
                changed += 1
            copy["documents"][uri] = doc.toxml()
        check(changed, "no omitted types")
        yield copy


def wildcard_controls(group):
    uri = group["rootUri"]
    modes = ["original", "strict-any", "lax-same", "lax-any", "optional-lax", "explicit"]
    if group["id"].split("/")[-1] in {"wildG021", "wildG008", "addB037"}:
        modes.append("reference")
    for mode in modes:
        copy = variant(group, mode)
        doc = minidom.parseString(group["documents"][uri])
        wildcard, = doc.getElementsByTagNameNS(XS, "any")
        root = wildcard.parentNode.parentNode.parentNode.getAttribute("name")
        target = doc.documentElement.getAttribute("targetNamespace")
        check(wildcard.getAttribute("processContents") in ("", "strict") and
              not wildcard.hasAttribute("minOccurs") and not wildcard.hasAttribute("maxOccurs"), "singleton shape")
        if mode == "reference":
            other, = [e for e in doc.documentElement.childNodes
                      if e.nodeType == e.ELEMENT_NODE and e.localName == "element" and e.getAttribute("name") != root]
            local = doc.createElementNS(XS, wildcard.prefix + ":element")
            if target:
                local.setAttribute("xmlns:t", target)
            local.setAttribute("ref", ("t:" if target else "") + other.getAttribute("name"))
            wildcard.parentNode.replaceChild(local, wildcard)
        elif mode == "explicit":
            local = doc.createElementNS(XS, wildcard.prefix + ":element")
            local.setAttribute("name", "item")
            local.setAttribute("type", wildcard.prefix + ":string")
            wildcard.parentNode.replaceChild(local, wildcard)
        elif mode == "optional-lax":
            wildcard.removeAttribute("namespace")
            wildcard.setAttribute("notNamespace", "urn:excluded")
            wildcard.setAttribute("minOccurs", "0")
            wildcard.setAttribute("processContents", "lax")
        elif mode != "original":
            wildcard.setAttribute("processContents", mode.split("-")[0])
            if mode.endswith("-any"):
                wildcard.setAttribute("namespace", "##any")
        if mode != "original":
            copy["documents"][uri] = doc.toxml()
        for label, content in (
            ("empty", ""), ("text", "text"), ("local", '<item xmlns="">x</item>'),
            ("bar", "<bar>x</bar>"), ("string", "<string>x</string>"),
            ("foreign", '<bar xmlns="http://www.w3.org/1999/xhtml">x</bar>'),
            ("excluded", '<other xmlns="urn:excluded"/>'), ("double", "<a/><b/>"),
        ):
            xml = f'<{root} xmlns="{target}">{content}</{root}>'
            ET.fromstring(xml)
            copy["cases"].append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
        yield copy


def controls(groups):
    for group in groups:
        key = group["id"].split("/")[-1]
        if key in ATTRS:
            yield from type_controls(group)
        elif key in WILDS:
            yield from wildcard_controls(group)


def trace(groups, work):
    shutil.copyfile(HERE / "Trace.cs", work / "Trace.cs")
    project = work / "Trace.csproj"
    project.write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Bosak.Schema"><HintPath>Bosak.Schema.dll</HintPath></Reference>
  </ItemGroup>
</Project>""", encoding="utf-8")
    subprocess.run(["dotnet", "build", str(project), "-c", "Release", "--verbosity", "quiet"],
                   cwd=work, check=True, timeout=120)
    host = work / "bin/Release/net10.0"
    for binary in work.glob("Bosak.*.dll"):
        check(digest(binary) == digest(host / binary.name), "trace assembly mismatch")
    (work / "trace-input.json").write_text(json.dumps(groups), encoding="utf-8")
    subprocess.run(["dotnet", str(host / "Trace.dll"), "trace-input.json", "trace-output.json"],
                   cwd=work, check=True, timeout=120)
    return read(work / "trace-output.json")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "child-attribute-wildcards/package-replay.json")
    request = work / "audit196.input.json"
    shutil.copyfile(payload / request.name, request)
    check(digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, receipt["dllSha256"]
        shutil.copyfile(source, work / name)
        check(digest(work / name) == expected, name)

    def compare(source, output):
        subprocess.run(["dotnet", "Compare.dll", source, output, "2026"], cwd=work, check=True, timeout=180)
        return read(work / output)

    rows = compare(request.name, "audit.json")
    check(digest(work / "audit.json") == receipt["outputs"]["audit196"], "audit output")
    selected = remaining(read(request), rows)
    trials = list(controls(selected))
    check(len(trials) == len({g["id"] for g in trials}) == 45, "control inventory")
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(results) == 309, "probe inventory")
    traces = trace(selected + trials, work)
    index = {r["id"]: r for r in rows + results}
    categories = {key: category for key, category, *_ in read(HERE.parent / "audit-97/CASES.json")["rows"]}
    original_ids = {g["id"] for g in selected}
    report = []
    for group, diagnostic in zip(selected + trials, traces, strict=True):
        name = group["id"]
        row = index[name]
        check(diagnostic["id"] == name and diagnostic["outcome"] == row["scalarCompile"], "trace disagreement")
        if row["scalarCompile"] == "Unsupported":
            check(diagnostic["reason"] and diagnostic["phase"], "missing reason")
        if name in original_ids:
            diagnostic.update(case=row["caseId"], expected=row["expected"], category=categories[row["caseId"]])
        else:
            diagnostic["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in results if r["id"] == name}
        report.append(diagnostic)
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        report = run(args.payload.resolve(), args.library.resolve(), Path(tmp))
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as output:
            json.dump(report, output, indent=2)
            output.write("\n")
    else:
        check(report == read(HERE / "review.json"), "diagnostic drift")
    print("Verified both sessions on 196 originals and 309 controls, plus 68 scalar refusal traces.")
