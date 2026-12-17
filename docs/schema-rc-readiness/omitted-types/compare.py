"""Verify the message correction and separately measure an unshipped implicit-type variant."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
P = runpy.run_path(str(HERE / "replay.py"))
ROOT = P["A"]["ROOT"]
AUDIT = P["AUDIT"]
BASE = "1a418a4f3b22bf596c37638b757b368280361cd0"
FILE = Path("src/Bosak.Schema/Assessment/NativeDecimalSchema.cs")
check, read = P["check"], P["read"]


def digest(path):
    return hashlib.sha256(path.read_bytes().replace(b"\r\n", b"\n")).hexdigest()


def experiment(file):
    s = file.read_text(encoding="utf-8-sig")
    previous = next(x for x in s.splitlines() if "| 1.144 " in x)
    row = previous.split("Distinguish unsupported")[0].replace("1.144", "1.145")
    row += "Evaluate implicit local attributes in a temporary build.".ljust(88) + " |"
    marker = "var useAnySimpleType = ReferenceEquals(attribute, implicitAttribute) ||"
    check(s.count(marker) == 1, "Attribute routing drift")
    s = s.replace(previous, previous + "\n" + row)
    file.write_text(s.replace(marker, marker + '''
                (use == "optional" && ns.Length == 0 && attribute.Attribute("name") is not null &&
                 attribute.Attribute("type") is null && attribute.Attribute("ref") is null &&
                 !attribute.HasElements && !HasValueConstraint(attribute) && attribute.Attribute("inheritable") is null) ||'''),
                    encoding="utf-8")


EVIDENCE = """
            if (id is not null && id.StartsWith("MS-ComplexType2006-07-15/ct", StringComparison.Ordinal)
                && id.Split('/')[1] is "ctA047" or "ctA048" or "ctB111" or "ctE007")
            {
                if (sv == null || nv == null) throw new Exception("Missing public owner");
                var assembled = NativeDecimalSchema.AssembleCatalog(root, catalog, default).Value!;
                using var core = NativeDecimalSessionCore.CreateMixed(assembled.Text, options, default,
                    assembled.SimpleTypeNamespaces, assembled.ChameleonOrigins, assembled.RedefinedComplexBase).Value!;
                using var doc = core.Assess(xml, new DateTimeOffset(2026,1,1,0,0,0,TimeSpan.Zero), 0).Value!;
                var original = System.Xml.Linq.XElement.Parse(xml);
                var names = new List<string>();
                foreach (var fact in doc.Assessment.AttributeFacts)
                {
                    if (fact.NativeType.Name != "anySimpleType") continue;
                    var atom = fact.ReadTypedValue(default).Value.AtomicItems.Single();
                    var name = fact.ExpandedName;
                    var supplied = original.Attribute(name)!.Value;
                    var scalarValue = Enumerable.Range(0, sv.AttributeCount).Select(i => sv.ReadAttribute(i))
                        .Single(a => a.LocalName == name.LocalName && a.NamespaceUri == name.NamespaceName).Value;
                    var nodeValue = nv.ReadAttribute([], name.NamespaceName, name.LocalName);
                    if (fact.Declaration == null || !ReferenceEquals(fact.NativeType, fact.NativeDeclaration.Type) ||
                        !ReferenceEquals(fact.Type, atom.TypeEvidence.DeclaredType) ||
                        !ReferenceEquals(fact.Origin, atom.TypeEvidence.OriginalAssessment) ||
                        fact.NativeType.NamespaceUri != "http://www.w3.org/2001/XMLSchema" ||
                        atom.Value.SchemaTypeName != "untypedAtomic" || atom.Value.StringValue != supplied ||
                        scalarValue.StringValue != supplied || nodeValue.StringValue != supplied)
                        throw new Exception("Identity or typed value changed in " + id);
                    names.Add(name.LocalName);
                }
                evidence.Add(id, names);
            }
"""


def add_evidence(file):
    s = file.read_text()
    row = next(line for line in s.splitlines() if "Creation " in line)
    s = s.replace(row, row + "\n" + row.replace("0.1 ", "0.2 ").replace("Creation", "Evidence"))
    s = s.replace("    var rows =", "    var evidence = new Dictionary<string,List<string>>();\n    var rows =")
    s = s.replace("            rows.Add(", EVIDENCE + "            rows.Add(")
    s = s.replace("    return 0;", '    File.WriteAllText("evidence.json", JsonSerializer.Serialize(evidence));\n    return 0;')
    file.write_text(s)


def broad(work, payload):
    def sha(p):
        return hashlib.sha256(p.read_bytes()).hexdigest()

    pin = read(AUDIT.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    inputs = {sha(p): p for p in payload.glob("*.input.json")}
    folder = work / "broad"
    folder.mkdir()
    for name, value in pin["binaries"].items():
        check(sha(payload / name) == value, name)
        shutil.copyfile(payload / name, folder / name)
    changes = []
    for mode in ("corrected", "implicit"):
        if mode == "corrected":
            library = work / "corrected.dll"
        else:
            library = work / "src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll"
        shutil.copyfile(library, folder / "Bosak.Schema.dll")
        for key, info in pin["runs"].items():
            output = folder / (key + ".json")
            subprocess.run(["dotnet", str(folder / "Compare.dll"), str(inputs[info["inputSha256"]]),
                            str(output), str(info["year"])], cwd=folder, check=True, timeout=180)
            if mode == "corrected":
                check(sha(output) == info["outputSha256"], key)
                shutil.copyfile(output, folder / (key + ".baseline"))
            else:
                for old, new in zip(read(folder / (key + ".baseline")), read(output), strict=True):
                    check("error" not in new and old["caseId"] == new["caseId"], "Consumer drift")
                    if old != new:
                        changes.append(dict(run=key, before=old, after=new))
    return changes


def run(request, work):
    trials, _ = P["build_cases"](request)
    focused = work / "controls.json"
    focused.write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["git", "archive", "--format=zip", "-o", str(work / "base.zip"), BASE,
                    "--", "src", "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                    ".editorconfig", AUDIT.relative_to(ROOT).as_posix()], cwd=ROOT, check=True)
    with zipfile.ZipFile(work / "base.zip") as archive:
        archive.extractall(work)
    project = work / AUDIT.relative_to(ROOT)
    shutil.copyfile(ROOT / FILE, work / FILE)
    for name in ("Review.csproj", "Program.cs"):
        check(digest(project / name) == digest(AUDIT / name), "Probe drift")

    def assess(path):
        public, reasons = work / "public.json", work / "reasons.json"
        subprocess.run(["dotnet", "run", "--project", str(project / "Review.csproj"), "-c", "Release",
                        "-p:MinVerSkip=true", "--", str(path), str(public), str(reasons)],
                       cwd=work, check=True, timeout=180)
        return read(public), {r["id"]: r for r in read(reasons)}, hashlib.sha256(public.read_bytes()).hexdigest()

    baseline, reasons, sha = assess(request)
    check(sha == P["A"]["PIN"]["outputSha256"], "Full public outcomes")
    expected = {}
    for case in csv.DictReader((AUDIT / "cases.csv").read_text(encoding="utf-8").splitlines()):
        group = case["case"].rsplit("/", 1)[0]
        expected[group] = dict(id=group, reason=case["code"], stage=case["stage"],
                               message=P["DIAGNOSTIC"] if group in P["TARGETS"] else case["message"])
    check(reasons == expected and len(reasons) == 117, "Full diagnostic comparison")
    rows, diagnostics, _ = assess(focused)
    prior = read(HERE / "results.json")
    check(rows == prior["public"] and set(diagnostics) == set(prior["refusals"]), "Control drift")
    for key, row in prior["refusals"].items():
        old = {k: v for k, v in row.items() if k != "site"}
        if key.startswith("original/"):
            old["message"] = P["DIAGNOSTIC"]
        check(old == diagnostics[key], "Diagnostic drift " + key)

    shutil.copyfile(work / "src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll", work / "corrected.dll")
    experiment(work / FILE)
    add_evidence(project / "Program.cs")
    variant, refusals, _ = assess(request)
    changes = []
    for old, new in zip(baseline, variant, strict=True):
        check((old["id"], old["caseId"], old["expected"]) == (new["id"], new["caseId"], new["expected"]),
              "Case identity")
        check(new["scalarCompile"] == new["nodeCompile"] and new["scalarAssessment"] == new["nodeAssessment"],
              "Session disagreement")
        if old != new or reasons.get(old["id"]) != refusals.get(old["id"]):
            changes.append(dict(group=new["id"], case=new["caseId"], expected=new["expected"],
                                compile=new["scalarCompile"], assessment=new["scalarAssessment"],
                                refusal=refusals.get(new["id"], {}).get("message")))
    return dict(probe=digest(Path(__file__)), broad=broad(work, request.parent),
                attributes=read(work / "evidence.json"), base=BASE, source=digest(ROOT / FILE), publicSha256=sha, changes=changes)

def verify(result):
    check(result["base"] == BASE and result["source"] == digest(ROOT / FILE) and
          result["probe"] == digest(Path(__file__)), "Source identity")
    check(result["publicSha256"] == P["A"]["PIN"]["outputSha256"], "Audit output")
    names = {"ctB111": ["attrTest1", "attrTest2"], "ctA047": ["attrTest"],
             "ctA048": ["attrTest"], "ctE007": ["attrTest1", "attrTest2"]}
    check({k.split("/")[-1]: v for k, v in result["attributes"].items()} == names, "Typed attributes")
    changes = result["changes"]
    check(len(changes) == 7 and all(c["group"] in P["TARGETS"] for c in changes), "Scope")
    gains = {c["case"] for c in changes if c["assessment"] == "Valid" and c["expected"] == "valid"}
    check(len(gains) == 4 and len(result["broad"]) == 4, "Unexpected gains")
    check({c["after"]["caseId"] for c in result["broad"]} == gains, "Replay disagreement")
    for item in result["broad"]:
        check(item["run"] == "audit196" and item["after"]["expected"] == "valid", "Unexpected change")
        for lane in ("scalar", "node"):
            check(item["before"][lane + "Compile"] == "Unsupported" and
                  item["after"][lane + "Assessment"] == "Valid", "Unexpected verdict")
    print("Correction matches the frozen public replay. Temporary variant gains four valid cases.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--payload", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    retained = HERE / "comparison.json"
    if args.save and (not args.payload or args.save.exists()):
        parser.error("Provide --payload and a new output file")
    if args.payload:
        with tempfile.TemporaryDirectory() as tmp:
            result = run(args.payload.resolve() / "audit196.input.json", Path(tmp))
        if not args.save:
            check(result == read(retained), "Changed observations")
    else:
        check(digest(retained) in (HERE / "CORRECTION.md").read_text(encoding="utf-8"), "Result hash")
        result = read(retained)
    verify(result)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as f:
            json.dump(result, f, indent=2)
            f.write("\n")
