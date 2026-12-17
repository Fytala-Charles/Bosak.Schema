"""Trace omitted attribute types in the frozen audit without changing the engine's decisions."""
import argparse
from collections import Counter
import csv
import hashlib
import json
from pathlib import Path
import re
import runpy
import shutil
import subprocess
import tempfile
from xml.parsers import expat
import zipfile

HERE = Path(__file__).resolve().parent
AUDIT = HERE.parent / "audit-scope"
A = runpy.run_path(str(AUDIT / "replay.py"))
BASE = "51dd205cef9d659c0447df8a15ee053abfa47c54"
check, read = A["check"], A["read"]
XS = "http://www.w3.org/2001/XMLSchema"
MODES = ("original", "empty", "malformed", "anySimpleType", "string")
TARGETS = {r["case"].rsplit("/", 1)[0]: r for r in csv.DictReader(
    (AUDIT / "cases.csv").read_text(encoding="utf-8").splitlines()) if r["family"] == "Attribute type resolution"}


def variant(xml, mode):
    # Insert bytes only at parsed attribute declarations. Keep namespace bindings and other text intact.
    raw = xml.encode()
    parser = expat.ParserCreate(namespace_separator="|")
    offsets = []
    def start(tag, attrs):
        if tag != XS + "|attribute" or "name" not in attrs or "type" in attrs or "ref" in attrs:
            return
        pos = parser.CurrentByteIndex
        end = raw.index(b">", pos)
        check(raw[pos:end].rstrip().endswith(b"/"), "Expected empty declaration")
        offsets.append(pos + len(raw[pos:end].rstrip()) - 1)
    parser.StartElementHandler = start
    parser.Parse(raw, True)
    check("probeXs" not in xml, "Prefix collision")
    if mode == "original":
        return xml, len(offsets)
    insert = {"empty": ' type=""', "malformed": ' type="bad::name"'}.get(
        mode, f' xmlns:probeXs="{XS}" type="probeXs:{mode}"')
    for pos in reversed(offsets):
        raw = raw[:pos] + insert.encode() + raw[pos:]
    return raw.decode(), len(offsets)


def build_cases(request):
    check(hashlib.sha256(request.read_bytes()).hexdigest() == A["PIN"]["inputSha256"], "Input hash")
    cases, counts = [], {}
    for trial in read(request):
        group = trial["id"]
        if group not in TARGETS:
            continue
        check(len(trial["cases"]) == 1 and trial["cases"][0]["id"] == TARGETS[group]["case"], "Case id")
        for mode in MODES:
            docs = {k: variant(v, mode) for k, v in trial["documents"].items()}
            counts[group] = sum(count for _, count in docs.values())
            cases.append(dict(trial, id=mode + "/" + group, documents={k: v for k, (v, _) in docs.items()}))
    check(set(counts) == set(TARGETS) and len(counts) == 11 and min(counts.values()) > 0, "Inventory")
    return cases, counts


def instrument(work):
    file = work / "src/Bosak.Schema/Assessment/NativeDecimalSchema.cs"
    s = file.read_text(encoding="utf-8-sig")
    hist = list(re.finditer(r"// +\| Charles Korthout +\| (\d+)\.(\d+) +\|.*", s))[-1]
    version = f"{hist[1]}.{int(hist[2])+1}"
    row = f"//                      | Charles Korthout | {version:<5} | 17-12-2026     | "
    row += "Trace QName resolution sites in a temporary build.".ljust(88) + " |"
    s = s[:hist.end()] + "\n" + row + s[hist.end():]
    old = '''ResolveTypeName(XElement element, string attribute = "type")
        => ResolveTypeQName(element, Collapse((string?)element.Attribute(attribute) ?? ""));'''
    new = '''ResolveTypeName(XElement element, string attribute = "type",
        [System.Runtime.CompilerServices.CallerFilePath] string file = "",
        [System.Runtime.CompilerServices.CallerMemberName] string caller = "",
        [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
        => ResolveTypeQName(element, Collapse((string?)element.Attribute(attribute) ?? ""),
            System.IO.Path.GetFileName(file) + ":" + line + ":" + caller + ":" +
            (element.Attribute(attribute) is null ? "absent" : "present"));'''
    check(s.count(old) == 1 and s.count('"Malformed type QName."') == 2, "Resolver drift")
    s = s.replace(old, new).replace("ResolveTypeQName(XElement element, string token)",
        'ResolveTypeQName(XElement element, string token, string trace = "")')
    s = s.replace('"Malformed type QName."', '"Malformed type QName." + " | " + trace')
    scalar = "private static NativeType ResolveScalarType(XElement declaration, NativeType decimalType, NativeType? stringType,\n        NativeType? booleanType, NativeType? integerType, Dictionary<XName, NativeType> simple)"
    marker = "if (IsDecimalType(declaration)) return decimalType;\n        var name = ResolveTypeName(declaration);"
    check(s.count(scalar) == 1 and s.count(marker) == 1, "Scalar resolver drift")
    s = s.replace(scalar, scalar[:-1] + ", [System.Runtime.CompilerServices.CallerMemberName] string source = \"\")")
    s = s.replace(marker, marker[:-2] + ', caller: source + "/ResolveScalarType");')
    file.write_text(s, encoding="utf-8")


DIAGNOSTIC = "Attribute without an explicit or inline type is outside this profile."


def diagnostic(work, original):
    file = work / "src/Bosak.Schema/Assessment/NativeDecimalSchema.cs"
    old = 'Require(parts.Length is 1 or 2 && parts.All(p => p.Length != 0), "Malformed type QName.",'
    new = '''Require(parts.Length is 1 or 2 && parts.All(p => p.Length != 0),
            token.Length == 0 && element.Name == Xs + "attribute" && element.Attribute("type") is null &&
            element.Attribute("ref") is null && element.Attribute("name") is not null && !element.Elements().Any()
                ? "''' + DIAGNOSTIC + '''" : "Malformed type QName.",'''
    check(original.count(old) == 1, "Diagnostic boundary drift")
    hist = list(re.finditer(r"// +\| Charles Korthout +\| (\d+)\.(\d+) +\|.*", original))[-1]
    version = f"{hist[1]}.{int(hist[2])+1}"
    row = f"//                      | Charles Korthout | {version:<5} | 17-12-2026     | "
    row += "Distinguish omitted types in a temporary message-only experiment.".ljust(88) + " |"
    s = original[:hist.end()] + "\n" + row + original[hist.end():]
    file.write_text(s.replace(old, new), encoding="utf-8")


def run(request, work):
    cases, counts = build_cases(request)
    data = work / "trials.json"
    data.write_text(json.dumps(cases), encoding="utf-8")
    subprocess.run(["git", "archive", "--format=zip", "-o", str(work / "base.zip"), BASE,
                    "--", "src", "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                    ".editorconfig"], cwd=A["ROOT"], check=True)
    with zipfile.ZipFile(work / "base.zip") as archive:
        archive.extractall(work)
    project = work / AUDIT.relative_to(A["ROOT"])
    project.mkdir(parents=True)
    for name in ("Review.csproj", "Program.cs"):
        shutil.copyfile(AUDIT / name, project / name)
    reports = []
    original_source = (work / "src/Bosak.Schema/Assessment/NativeDecimalSchema.cs").read_text(encoding="utf-8-sig")
    for mode in ("original", "trace", "diagnostic", "full"):
        if mode == "trace":
            instrument(work)
        if mode == "diagnostic":
            diagnostic(work, original_source)
        public = work / (mode + "-public.json")
        reasons = work / (mode + "-reasons.json")
        subprocess.run(["dotnet", "run", "--project", str(project / "Review.csproj"), "-c", "Release",
                        "-p:MinVerSkip=true", "--", str(request if mode == "full" else data), str(public), str(reasons)],
                       cwd=work, check=True, timeout=180)
        reports.append((read(public), read(reasons)))
    check(hashlib.sha256(public.read_bytes()).hexdigest() == A["PIN"]["outputSha256"], "Full public drift")
    check(reports[0][0] == reports[1][0] == reports[2][0], "Public behavior changed")
    by_group = {}
    for original, traced in zip(reports[0][1], reports[1][1], strict=True):
        message, _, site = traced["message"].partition(" | ")
        check(dict(traced, message=message) == original, "Changed diagnostic")
        by_group[original["id"]] = dict(original, site=site)
    for old, new in zip(reports[0][1], reports[2][1], strict=True):
        expected = DIAGNOSTIC if old["id"].startswith("original/") else old["message"]
        check(new == dict(old, message=expected), "Unexpected focused diagnostic")
    frozen = {}
    for case in csv.DictReader((AUDIT / "cases.csv").read_text(encoding="utf-8").splitlines()):
        group = case["case"].rsplit("/", 1)[0]
        frozen[group] = dict(id=group, reason=case["code"], stage=case["stage"],
                             message=DIAGNOSTIC if group in TARGETS else case["message"])
    check(len(reports[3][1]) == len(frozen) == 117 and all(r == frozen[r["id"]] for r in reports[3][1]),
          "Unexpected full diagnostic")
    return dict(probe=hashlib.sha256(Path(__file__).read_bytes().replace(b"\r\n", b"\n")).hexdigest(),
                diagnostic=DIAGNOSTIC, checkedGroups=len(frozen), publicSha256=hashlib.sha256(public.read_bytes()).hexdigest(), base=BASE, request=A["PIN"]["inputSha256"], counts=counts, public=reports[0][0],
                refusals=by_group)


def verify(result):
    check(result["base"] == BASE and result["request"] == A["PIN"]["inputSha256"] and
          result["publicSha256"] == A["PIN"]["outputSha256"], "Source or request")
    check(result["probe"] == hashlib.sha256(Path(__file__).read_bytes().replace(b"\r\n", b"\n")).hexdigest()
          and result["diagnostic"] == DIAGNOSTIC and result["checkedGroups"] == 117, "Probe identity")
    counts = result["counts"]
    check(set(counts) == set(TARGETS) and sum(counts.values()) == 19 and min(counts.values()) >= 1, "Targets")
    public, refusals = result["public"], result["refusals"]
    check(len(public) == 55 and len(refusals) == 51 and len({x["id"] for x in public}) == 55, "Matrix")
    passed = {"ctB111", "ctA047", "ctA048", "ctE007"}
    for row in public:
        mode, group = row["id"].split("/", 1)
        check(mode in MODES and group in TARGETS and row["caseId"] == TARGETS[group]["case"] and
              row["expected"] == TARGETS[group]["expected"], "Original identity")
        short = group.split("/")[-1]
        accepted = mode == "string" and short in passed
        for lane in ("scalar", "node"):
            check(row[lane + "Compile"] == ("Valid" if accepted else "Unsupported") and
                  row[lane + "Assessment"] == ("Valid" if accepted else None), row["id"])
        if accepted:
            continue
        reason = refusals[row["id"]]
        check(reason["id"] == row["id"] and reason["stage"] == "compile", "Refusal")
        if mode in ("original", "empty", "malformed"):
            check(reason["message"] == "Malformed type QName." and reason["reason"] == "ValueType", "QName")
            if mode == "original":
                caller = "CompileGlobalAttributeDeclarations" if short == "ctA049" else "CompileAttributes"
                check(reason["site"].endswith(":" + caller + "/ResolveScalarType:absent"), "Caller")
            else:
                check(reason["site"].endswith(":present"), "Supplied token")
        elif mode == "anySimpleType":
            check(reason["message"] == "The local type must resolve to an admitted scalar type.", "Type")
    print("11 originals and 44 synthetic controls matched. Full public hash matched.")
    print("Refusals by mode", Counter(k.split("/")[0] for k in refusals))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--request", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    if args.save and (not args.request or args.save.exists()):
        parser.error("Provide --request and a new output file")
    retained = HERE / "results.json"
    if args.request:
        with tempfile.TemporaryDirectory() as tmp:
            result = run(args.request.resolve(), Path(tmp))
        if not args.save:
            check(result == read(retained), "Changed observations")
    else:
        check(hashlib.sha256(retained.read_bytes().replace(b"\r\n", b"\n")).hexdigest()
              in (HERE / "README.md").read_text(encoding="utf-8"), "Receipt hash")
        result = read(retained)
    verify(result)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(result, f, indent=2)
            f.write("\n")
