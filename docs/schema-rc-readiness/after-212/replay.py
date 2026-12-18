"""Replay the merged audit and check singleton particle diagnostics separately."""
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
BASE = "7cfb2efcfd4d8bae3ded2e82144b493ce7606a49"
PROJECT = "docs/schema-rc-readiness/audit-scope/Review.csproj"


def check(ok, label):
    if not ok:
        raise ValueError(label)


def probes(groups):
    for group in groups:
        name = group["id"].split("/")[-1]
        uri = group["rootUri"]
        source = group["documents"][uri]
        if name in ("mgG007", "mgG008", "mgJ023"):
            bound = 'minOccurs="0"' if name != "mgJ023" else 'maxOccurs="2"'
            xml = source.replace('<xsd:sequence minOccurs="0">', '<xsd:sequence>')
            xml = xml.replace('<xsd:choice minOccurs="1" maxOccurs="2">', '<xsd:sequence>')
            xml = xml.replace('</xsd:choice>', '</xsd:sequence>')
            xml = xml.replace('<xsd:element name="e1"/>', f'<xsd:element name="e1" {bound}/>')
        elif name == "mgN002":
            xml = source.replace("<xsd:sequence>", "").replace("</xsd:sequence>", "")
            xml = xml.replace('<xsd:complexType name="foo">', '<xsd:complexType name="foo"><xsd:sequence>')
            xml = xml.replace("</xsd:complexType>", "</xsd:sequence></xsd:complexType>")
        elif name == "derivationmethod00102m2":
            xml = source.replace('base="xsd:int"', 'base="xsd:integer"')
            xml = xml.replace('name="t" type="xsd:int"/>',
                              'name="t" type="xsd:integer"/><xsd:attribute name="probe" type="xsd:string"/>')
        else:
            continue
        if xml == source:
            raise ValueError(name)
        yield dict(group, documents={uri: xml})
        if name == "mgG007":
            for label, minimum, expected in (("optional", "0", "valid"), ("required", "1", "invalid")):
                variant = xml.replace('minOccurs="0"', f'minOccurs="{minimum}"')
                case = dict(group["cases"][0], id=f"control/{label}/empty", instance="<doc/>", expected=expected)
                yield dict(group, id=f"control/{label}", documents={uri: variant}, cases=[case])


def run(work, request, mode):
    public = work / (mode + ".json")
    reasons = work / (mode + "-reasons.json")
    cmd = ["dotnet", "run", "--project", PROJECT, "-c", "Release", "-p:MinVerSkip=true",
           "-p:NuGetAudit=false"]
    if mode == "copies":
        cmd.append("--no-build")
    subprocess.run(cmd + ["--", request, public, reasons], cwd=work, check=True, timeout=240)
    if mode == "original":
        pin = json.loads((work / "docs/schema-rc-readiness/simple-content-id/package-replay.json").read_bytes())
        check(hashlib.sha256(public.read_bytes()).hexdigest() == pin["outputs"]["audit196"], "public drift")
    rows = json.loads(public.read_bytes())
    diagnostics = json.loads(reasons.read_bytes())
    by_id = {d["id"]: d for d in diagnostics}
    check(len(by_id) == len(diagnostics), "duplicate diagnostic")
    check(set(by_id) == {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}, "group drift")
    for row in rows:
        expected = None if row["id"] in by_id else row["expected"].title()
        check(row["scalarCompile"] == row["nodeCompile"] == ("Unsupported" if expected is None else "Valid")
              and row["scalarAssessment"] == row["nodeAssessment"] == expected, row["caseId"])
    return rows, by_id


def inventory(work, rows, reasons):
    with (work / "docs/schema-rc-readiness/after-210/cases.csv").open(encoding="utf-8-sig") as source:
        old = {r["case"]: r for r in csv.DictReader(source)}
    result = []
    for row in rows:
        if row["id"] not in reasons:
            continue
        r = old.pop(row["caseId"])
        d = reasons[row["id"]]
        check((r["expected"], r["stage"], r["code"], r["message"]) ==
              (row["expected"], d["stage"], d["reason"], d["message"]), row["caseId"])
        result.append(r)
    check(set(old) == {f"MS-ComplexType2006-07-15/{x}/{x}.v" for x in ("ctC001", "ctC008", "ctC012")}, "delta")
    check(len(result) == 126 and len(reasons) == 112, "inventory size")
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
                        ".editorconfig", "docs/schema-rc-readiness/audit-scope",
                        "docs/schema-rc-readiness/after-210/cases.csv",
                        "docs/schema-rc-readiness/simple-content-id/package-replay.json"], cwd=ROOT, check=True)
        with zipfile.ZipFile(work / "base.zip") as archive:
            archive.extractall(work)
        request = work / "request.json"
        request.write_bytes(data)
        originals = inventory(work, *run(work, request, "original"))
        request.write_text(json.dumps(list(probes(json.loads(data)))), encoding="utf-8")
        rows, reasons = run(work, request, "copies")
        check(len(rows) == 8 and not reasons, "copy counts")
        copies = [dict(case=r["caseId"], expected=r["expected"], verdict=r["scalarAssessment"]) for r in rows]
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
