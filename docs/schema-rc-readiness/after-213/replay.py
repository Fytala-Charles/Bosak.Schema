"""Replay the merged audit and check namespace, identity and choice diagnostics separately."""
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
BASE = "fb22bdd8a2787c253e0b3aa676afe05a9e846150"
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
        elif name in ("idF001", "idL001", "idL002"):
            yield variant("direct", source.replace('xpath=".//uid"', 'xpath="uid"'))
        elif name in ("idF027", "idF028", "idF035"):
            yield variant("qualified", source.replace('xpath=".//t"', 'xpath=".//myNS:t"'))
        elif name == "derivationmethod00102m2":
            absolute = source.replace('"derivationMethod"', '"urn:example:derivation"')
            tests = [dict(t, instance=t["instance"].replace('="derivationMethod', '="urn:example:derivation'))
                     for t in group["cases"]]
            yield variant("absolute", absolute, tests)
            plain = source.replace('xmlns="derivationMethod"', '').replace('targetNamespace="derivationMethod"', '')
            tests = [dict(t, instance=t["instance"].replace("<test:a", "<a").replace("</test:a>", "</a>"))
                     for t in group["cases"]]
            yield variant("plain", plain, tests)
            limits = [("omitted", "", "123", "valid"), ("lower", ' t="-2147483648"', "2147483647", "valid"),
                      ("upper", ' t="2147483647"', "-2147483648", "valid"),
                      ("small", ' t="-2147483649"', "123", "invalid"),
                      ("large", ' t="2147483648"', "123", "invalid"),
                      ("content", ' t="1"', "2147483648", "invalid"),
                      ("qualified", ' xmlns:p="urn:example" p:t="1"', "123", "invalid")]
            controls = [dict(group["cases"][0], id=key, instance=f"<a{attr}>{text}</a>", expected=expected)
                        for key, attr, text, expected in limits]
            yield variant("limits", plain, controls)


def run(work, request, mode):
    public = work / (mode + ".json")
    reasons = work / (mode + "-reasons.json")
    cmd = ["dotnet", "run", "--project", PROJECT, "-c", "Release", "-p:MinVerSkip=true",
           "-p:NuGetAudit=false"]
    if mode == "copies":
        cmd.append("--no-build")
    subprocess.run(cmd + ["--", request, public, reasons], cwd=work, check=True, timeout=240)
    if mode == "original":
        pin = json.loads((work / "docs/schema-rc-readiness/optional-singleton-sequence/package-replay.json").read_bytes())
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
    with (work / "docs/schema-rc-readiness/after-212/cases.csv").open(encoding="utf-8-sig") as source:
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
    check(set(old) == {"MS-ModelGroups2006-07-15/mgG007/mgG007.v",
                       "MS-ModelGroups2006-07-15/mgG008/mgG008.i"}, "delta")
    check(len(result) == 124 and len(reasons) == 110, "inventory size")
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
                        "docs/schema-rc-readiness/after-212/cases.csv",
                        "docs/schema-rc-readiness/optional-singleton-sequence/package-replay.json"], cwd=ROOT, check=True)
        with zipfile.ZipFile(work / "base.zip") as archive:
            archive.extractall(work)
        request = work / "request.json"
        request.write_bytes(data)
        originals = inventory(work, *run(work, request, "original"))
        request.write_text(json.dumps(list(probes(json.loads(data)))), encoding="utf-8")
        rows, reasons = run(work, request, "copies")
        check(len(rows) == 22 and len(reasons) == 6, "copy counts")
        copies = []
        for r in rows:
            reason = reasons.get(r["id"], {})
            copies.append(dict(case=r["caseId"], expected=r["expected"],
                               verdict=r["scalarAssessment"] or "Unsupported",
                               stage=reason.get("stage", ""), message=reason.get("message", "")))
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
