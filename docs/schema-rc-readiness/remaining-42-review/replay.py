"""Reproduce the 42 unresolved cases on the named and grouped fixed integer package."""
import argparse
from copy import deepcopy
from xml.dom import minidom
from collections import Counter
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-68-review/replay.py"))
read, check, digest, verify, trace = (prior[k] for k in ("read", "check", "digest", "verify", "trace"))


def remaining(groups, rows):
    verify(groups, rows)
    check(len(groups) == len({g["id"] for g in groups}) == 178, "audit group inventory")
    check(Counter((r["scalarCompile"], r["scalarAssessment"]) for r in rows) ==
          {("Valid", "Valid"): 93, ("Valid", "Invalid"): 61, ("Unsupported", None): 42}, "audit totals")
    check(all(r["scalarAssessment"] is None or r["scalarAssessment"].lower() == r["expected"]
              for r in rows), "wrong verdict")
    ids = {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}
    selected = [g for g in groups if g["id"] in ids]
    check(len(ids) == len(selected) == 42 and all(len(g["cases"]) == 1 for g in selected), "group inventory")
    return selected


def controls(groups):
    by_name = {g["id"].split("/")[-1]: g for g in groups}

    def variant(name, label):
        group = deepcopy(by_name[name])
        group.update(id=label + "/" + group["id"], original=False)
        group["cases"][0]["expected"] = "probe"
        return group

    for name in ("assert024", "s3_3_4ii24"):
        group = variant(name, "without-assertions")
        uri = group["rootUri"]
        doc = minidom.parseString(group["documents"][uri])
        for node in doc.getElementsByTagNameNS("http://www.w3.org/2001/XMLSchema", "assert"):
            node.parentNode.removeChild(node)
        group["documents"][uri] = doc.toxml()
        if name == "assert024":
            for label, attributes in (
                    ("alias", 'xmlns:q="http://www.w3.org/2001/XMLSchema" name="q:element"'),
                    ("other-local", 'name="xsd:attribute"'),
                    ("other-namespace", 'xmlns:q="urn:other" name="q:element"'),
                    ("missing", ""), ("undeclared", 'name="p:element"')):
                xml = group["cases"][0]["instance"].replace('name="xsd:element"', attributes)
                group["cases"].append(dict(id=label, instance=xml, expected="probe"))
            bounded = deepcopy(group)
            bounded["id"] = "bounded/" + group["id"]
            bounded["documents"][uri] = group["documents"][uri].replace('maxOccurs="unbounded"', 'maxOccurs="2"')
            yield bounded
        else:
            for label, attributes in (("defaults", ""), ("matching", 'id_attr="abc" idref_attr="abc"'),
                                      ("wrong-id", 'id_attr="zxc"'), ("bad-id", 'id_attr="1"')):
                group["cases"].append(dict(id=label, instance=f"<root {attributes}/>", expected="probe"))
            strings = deepcopy(group)
            strings["id"] = "strings/" + group["id"]
            strings["documents"][uri] = group["documents"][uri].replace("xs:IDREF", "xs:string").replace("xs:ID", "xs:string")
            yield strings
        yield group

    for name, tokens in (("particlesZ003", ["importedXSD"]), ("targetns00101m2", ["targetNS0", "targetNS1"]),
                         ("s3_10_6ii02", ["a", "b", "c"]), ("elemZ009", ["main", "a", "b"])):
        group = variant(name, "absolute")
        mapping = {token: "urn:probe:" + token for token in tokens}

        def rewrite(xml):
            doc = minidom.parseString(xml)
            for element in doc.getElementsByTagName("*"):
                for key, value in list(element.attributes.items()):
                    if key == "xmlns" or key.startswith("xmlns:") or key in (
                            "targetNamespace", "namespace", "notNamespace", "xsi:schemaLocation"):
                        element.setAttribute(key, " ".join(mapping.get(v, v) for v in value.split()))
            return doc.toxml()

        group["documents"] = {k: rewrite(v) for k, v in group["documents"].items()}
        case = group["cases"][0]
        case["instance"] = rewrite(case["instance"])
        if name == "particlesZ003":
            for label, child in (("absent", ""), ("wrong", "<imp:bar/>"), ("text", "<imp:foo>abc</imp:foo>"),
                                 ("twice", "<imp:foo/><imp:foo/>")):
                check("<imp:foo/>" in case["instance"], "foreign child")
                group["cases"].append(dict(id=label, instance=case["instance"].replace("<imp:foo/>", child),
                                           expected="probe"))
        yield group

    for limit in ("1", "2", "4", "10"):
        group = variant("elemZ020", "limit-" + limit)
        uri = group["rootUri"]
        group["documents"][uri] = group["documents"][uri].replace('maxOccurs="1000"', f'maxOccurs="{limit}"')
        for label, content in (
                ("member", "<foo:foo>true</foo:foo>"), ("head", "<foo:e1>false</foo:e1>"),
                ("local", "<foo>123</foo>"), ("bad-member", "<foo:foo>123</foo:foo>"),
                ("bad-local", "<foo>true</foo>"), ("empty", ""), ("unknown", "<other/>")):
            xml = f'<foo:root xmlns:foo="foo">{content}</foo:root>'
            group["cases"].append(dict(id=label, instance=xml, expected="probe"))
        yield group


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "named-grouped-fixed-integers/package-replay.json")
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
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 12 and len(results) == 62, "control inventory")
    check(len({g["id"] for g in trials}) == len(trials), "duplicate control")
    check(len({(r["id"], r["caseId"]) for r in results}) == len(results), "duplicate observation")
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
    print("Verified both sessions on 196 originals and 62 controls, plus 42 scalar refusal traces.")
