"""Replay the merged audit and check particle diagnostics separately."""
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
BASE = "29782922b35b289264f9425464f478357519f1b0"
PROJECT = "docs/schema-rc-readiness/audit-scope/Review.csproj"


def check(ok, label):
    if not ok:
        raise ValueError(label)


def probes(groups):
    for group in groups:
        name = group["id"].split("/")[-1]
        uri = group["rootUri"]
        source = group["documents"][uri]

        def variant(label, xml, cases=None):
            if xml == source:
                raise ValueError(name)
            tests = [dict(t, id=label + "/" + t["id"]) for t in (cases or group["cases"])]
            return dict(group, id=label + "/" + group["id"], documents={uri: xml}, cases=tests)

        if name == "mgJ023":
            xml = source.replace('<xsd:choice minOccurs="1" maxOccurs="2">', '<xsd:choice minOccurs="1">')
            xml = xml.replace('<xsd:element name="e1"/>', '<xsd:element name="e1" maxOccurs="2"/>')
            yield variant("branch", xml)
            controls = [dict(group["cases"][0], id=str(n), instance="<doc>" + "<e1/>" * n + "</doc>",
                             expected="valid" if n in (1, 2) else "invalid") for n in range(4)]
            yield variant("count", xml, controls)
            def case(key, content, expected):
                return dict(group["cases"][0], id=key, instance=f"<doc>{content}</doc>", expected=expected)

            yield variant("names", xml, [
                case("other", "<e2/>", "invalid"),
                case("foreign", "<e1 xmlns='urn:other'/>", "invalid"),
                case("text", "<e1>one</e1><e1>two</e1>", "valid")])
            pair = xml.replace("</xsd:choice>", '<xsd:element name="e2" maxOccurs="2"/></xsd:choice>')
            yield variant("alternatives", pair, [
                case("same", "<e2/><e2/>", "valid"),
                case("mixed", "<e1/><e2/>", "invalid")])
        elif name == "mgN002":
            flat = source.replace("<xsd:sequence>", "").replace("</xsd:sequence>", "")
            flat = flat.replace('<xsd:complexType name="foo">', '<xsd:complexType name="foo"><xsd:sequence>')
            flat = flat.replace("</xsd:complexType>", "</xsd:sequence></xsd:complexType>")
            yield variant("flatten", flat)
            orders = [("complete", "123456", "valid"), ("swap", "124356", "invalid"),
                      ("duplicate", "1234556", "invalid"), ("missing", "12356", "invalid")]
            yield variant("order", flat, [dict(group["cases"][0], id=key, expected=expected,
                instance="<doc>" + "".join(f"<e{i}/>" for i in order) + "</doc>") for key, order, expected in orders])
        elif name in ("wildG008", "wildG021"):
            qualified = name == "wildG021"
            before = '<xsd:any namespace="##targetNamespace"' + (' />' if qualified else '/>')
            ref = '<xsd:element xmlns:p="http://foobar" ref="p:bar"/>' if qualified else '<xsd:element ref="bar"/>'
            xml = source.replace(before, ref)
            yield variant("reference", xml)
            ns = ' xmlns="http://foobar"' if qualified else ''
            tests = [dict(group["cases"][0], id=key, expected=expected,
                          instance=f"<foo{ns}>{inner}</foo>")
                     for key, inner, expected in (("matching", "<bar/>", "valid"),
                                                  ("owner", "<foo><bar/></foo>", "invalid"))]
            yield variant("ref-" + name, xml, tests)
        elif name == "s3_4_6ii01":
            seq = source.replace("<all>", "<sequence>").replace("</all>", "</sequence>")
            yield variant("sequence", seq)
            cases = [dict(group["cases"][0], id=str(n), expected="valid" if n == 2 else "invalid",
                          instance='<p:root xmlns:p="http://xstest-tns/schema11_S3_4_6">' +
                                   '<a>1</a>' * n + '</p:root>') for n in range(4)]
            yield variant("exactly-two", seq, cases)


def run(work, request, mode):
    public = work / (mode + ".json")
    reasons = work / (mode + "-reasons.json")
    cmd = ["dotnet", "run", "--project", PROJECT, "-c", "Release", "-p:MinVerSkip=true",
           "-p:NuGetAudit=false"]
    if mode != "original":
        cmd.append("--no-build")
    subprocess.run(cmd + ["--", request, public, reasons], cwd=work, check=True, timeout=240)
    if mode == "original":
        pin = json.loads((work / "docs/schema-rc-readiness/namespaced-int-content/package-replay.json").read_bytes())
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
    with (work / "docs/schema-rc-readiness/after-213/cases.csv").open(encoding="utf-8-sig") as source:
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
    check(set(old) == {"CType/derivationmethod00102m2/Negative",
                       "CType/derivationmethod00102m2/Positive"}, "delta")
    check(len(result) == 122 and len(reasons) == 109, "inventory size")
    print(Counter(r["family"] for r in result), Counter(r["stage"] for r in result),
          Counter(r["expected"] for r in result))
    return result


CONTROLS = {
    "CAT-065": "tests/TestData/ChoiceAnyTypeTerminals/cases.json",
    "PT-016": "tests/TestData/Particles/case-plan.json",
}


def check_exclusions(work, request):
    groups = []
    for key, path in CONTROLS.items():
        cases = json.loads((work / path).read_bytes())["cases"]
        case, = [item for item in cases if item["id"] == key]
        check(case.get("compile", case.get("expectedCompile")) == "Unsupported", key)
        uri = f"https://example.org/{key}.xsd"
        groups.append(dict(id=key, rootUri=uri, documents={uri: case["schema"]},
                           cases=[dict(id=key, instance=case["instance"], expected="unsupported")]))
    request.write_text(json.dumps(groups), encoding="utf-8")
    rows, reasons = run(work, request, "exclusions")
    check(len(rows) == 2 and set(reasons) == set(CONTROLS), "choice exclusions")
    for d in reasons.values():
        check(d["stage"] == "compile" and d["reason"] == "DeclarationShape" and
              d["message"] == "Outer choice occurrence is outside the first phase.", d["id"])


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
                        ".editorconfig", *CONTROLS.values(), "docs/schema-rc-readiness/audit-scope",
                        "docs/schema-rc-readiness/after-213/cases.csv",
                        "docs/schema-rc-readiness/namespaced-int-content/package-replay.json"], cwd=ROOT, check=True)
        with zipfile.ZipFile(work / "base.zip") as archive:
            archive.extractall(work)
        request = work / "request.json"
        request.write_bytes(data)
        originals = inventory(work, *run(work, request, "original"))
        request.write_text(json.dumps(list(probes(json.loads(data)))), encoding="utf-8")
        rows, reasons = run(work, request, "copies")
        check(len(rows) == 26 and not reasons, "copy counts")
        copies = [dict(case=r["caseId"], expected=r["expected"], verdict=r["scalarAssessment"]) for r in rows]
        check_exclusions(work, request)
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
