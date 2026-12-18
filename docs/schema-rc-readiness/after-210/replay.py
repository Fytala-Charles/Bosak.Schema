"""Verify the frozen post-210 refusal inventory and separate diagnostic copies."""
import argparse
from collections import Counter
import csv
import hashlib
import io
import json
from pathlib import Path
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
BASE = "efcd448363732ae1c4a2af72149ebc092de75df1"
PROJECT = "docs/schema-rc-readiness/audit-scope/Review.csproj"


def check(ok, label):
    if not ok:
        raise ValueError(label)


def probes(groups):
    edits = {
        'ctC001 ctC008 ctC012': ('<xs:simpleContent id="foo123">', '<xs:simpleContent>'),
        'addB037 pscontents00301m2': ('<xsd:any namespace="##any"', '<xsd:any'),
        'idK004 idH010 idL088 idG003 QFE1700f3': ('maxOccurs="unbounded"', 'maxOccurs="4"'),
    }
    for g in groups:
        for names, (old, new) in edits.items():
            if g['id'].split('/')[-1] in names.split():
                docs = {uri: xml.replace(old, new) for uri, xml in g['documents'].items()}
                if docs == g['documents']:
                    raise ValueError(g['id'])
                yield dict(g, documents=docs)


def variants(group):
    uri = group["rootUri"]
    source = group["documents"][uri]
    for label, attributes, annotation in (
        ("omitted", "", ""),
        ("annotation", "", ' id="foo123"'),
        ("ordinary", ' id="foo123"', ""),
        ("padded", ' id="  foo123  "', ""),
        ("malformed", ' id="foo:123"', ""),
        ("empty", ' id=""', ""),
        ("collision", ' id=" foo123 "', ' id="foo123"'),
        ("distinct", ' id="foo123"', ' id="Foo123"'),
        ("qualified", ' xmlns:m="urn:test" m:id="foo123"', ""),
    ):
        xml = source.replace('<xs:simpleContent id="foo123">', f'<xs:simpleContent{attributes}>')
        xml = xml.replace("<xs:annotation>", f"<xs:annotation{annotation}>")
        yield dict(group, id=label, documents={uri: xml}, cases=[dict(group["cases"][0], id=label)])


def check_metadata(work, request, groups):
    source = next(g for g in groups if g["id"] == "MS-ComplexType2006-07-15/ctC012")
    request.write_text(json.dumps(list(variants(source))), encoding="utf-8")
    rows, reasons = run(work, request, "metadata")
    check(len(rows) == 9 and len(reasons) == 7, "metadata counts")
    check({r["id"] for r in rows if r["scalarAssessment"] == "Valid"} ==
          {"omitted", "annotation"}, "metadata controls")
    check(all(d["stage"] == "compile" and d["reason"] == "Attributes"
              for d in reasons.values()), "metadata refusal drift")


def run(work, request, mode):
    public = work / (mode + ".json")
    reasons = work / (mode + "-reasons.json")
    cmd = ["dotnet", "run", "--project", PROJECT, "-c", "Release", "-p:MinVerSkip=true",
           "-p:NuGetAudit=false"]
    if mode != "original":
        cmd.append("--no-build")
    subprocess.run(cmd + ["--", request, public, reasons], cwd=work, check=True, timeout=240)
    if mode == "original":
        pin = json.loads((HERE.parent / "optional-group-attributes/package-replay.json").read_bytes())
        check(hashlib.sha256(public.read_bytes()).hexdigest() == pin["outputs"]["audit196"], "public drift")
    rows = json.loads(public.read_bytes())
    diagnostics = json.loads(reasons.read_bytes())
    by_id = {d["id"]: d for d in diagnostics}
    check(len(by_id) == len(diagnostics), "duplicate diagnostic")
    check(set(by_id) == {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}, "group drift")
    for r in rows:
        check(r["scalarCompile"] == r["nodeCompile"] and
              r["scalarAssessment"] == r["nodeAssessment"], r["caseId"])
        expected = None if r["id"] in by_id else r["expected"].title()
        check(r["scalarAssessment"] == expected, r["caseId"])
    return rows, by_id


def inventory(work, rows, reasons):
    with (work / PROJECT).with_name("cases.csv").open(encoding="utf-8-sig") as source:
        old = {r["case"]: r for r in csv.DictReader(source)}
    result = []
    for row in rows:
        if row["id"] not in reasons:
            continue
        r = old.pop(row["caseId"])
        d = reasons[row["id"]]
        if row["id"] == "MS-Group2006-07-15/groupB010v":
            r.update(code="DeclarationShape", family="Particles and occurrences", trace="",
                     message="Expected an element-only sequence and root attributes.")
        elif r["family"] == "Attribute type resolution":
            r["message"] = "Attribute without an explicit or inline type is outside this profile."
        check((r["expected"], r["stage"], r["code"], r["message"]) ==
              (row["expected"], d["stage"], d["reason"], d["message"]), row["caseId"])
        result.append(r)
    check(set(old) == {f"MS-ComplexType2006-07-15/{x}/{x}.v" for x in ("ctB111", "ctE007")}, "delta")
    check(len(result) == 129 and len(reasons) == 115, "inventory size")
    print(Counter(r["family"] for r in result), Counter(r["stage"] for r in result),
          Counter(r["expected"] for r in result))
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("request", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    data = args.request.read_bytes()
    pin = json.loads((HERE.parent / "audit-97/FREEZE.json").read_bytes())
    check(hashlib.sha256(data).hexdigest() == pin["request"], "wrong frozen input")
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        subprocess.run(["git", "archive", "--format=zip", "-o", work / "base.zip", BASE,
                        "--", "src", "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                        ".editorconfig", PROJECT, str(Path(PROJECT).with_name("Program.cs")),
                        str(Path(PROJECT).with_name("cases.csv"))], cwd=ROOT, check=True)
        with zipfile.ZipFile(work / "base.zip") as archive:
            archive.extractall(work)
        request = work / "request.json"
        request.write_bytes(data)
        originals = inventory(work, *run(work, request, "original"))
        request.write_text(json.dumps(list(probes(json.loads(data)))), encoding="utf-8")
        rows, reasons = run(work, request, "copies")
        check(len(rows) == 11 and len(reasons) == 6, "copy counts")
        copies = [dict(case=r["caseId"], expected=r["expected"], verdict=r["scalarAssessment"],
                       message=reasons.get(r["id"], {}).get("message", "")) for r in rows]
        check_metadata(work, request, json.loads(data))
        for name, records in (("cases", originals), ("copies", copies)):
            output = io.StringIO()
            writer = csv.DictWriter(output, fieldnames=records[0].keys(), lineterminator="\n")
            writer.writeheader()
            writer.writerows(records)
            file = HERE / (name + ".csv")
            if args.write:
                file.write_text(output.getvalue(), encoding="utf-8", newline="\n")
            check(file.read_text(encoding="utf-8") == output.getvalue(), name + " drift")


if __name__ == "__main__":
    main()
