"""Isolate local declarations and included substitution members in elemZ021f."""
import argparse
from collections import Counter
import json
from pathlib import Path
import runpy
import shutil
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "particlesdb006-review/replay.py"))
read, check, digest, verify, trace, compare = (
    prior[k] for k in ("read", "check", "digest", "verify", "trace", "compare"))
KEY = "MS-Element2006-07-15/elemZ021f"


def instances(source, ns):
    yield dict(id="fixture", instance=source["cases"][0]["instance"].replace('xmlns:f="foo"', f'xmlns:f="{ns}"'),
               expected="probe")
    for label, child in (
        ("head", "<e> 007 </e>"), ("string", "<e>abc</e>"), ("empty", "<e/>"),
        ("member", "<e1> +007 </e1>"), ("bad", "<e1>abc</e1>"), ("overflow", "<e1>2147483648</e1>"),
        ("alias", "<p:e1>42</p:e1>"), ("unqualified", '<e1 xmlns="">1</e1>'),
        ("foreign", '<e1 xmlns="urn:other">1</e1>'), ("absent", ""),
        ("both", "<e>1</e><e1>2</e1>"), ("repeat", "<e1>1</e1><e1>2</e1>"),
        ("nested", "<e><x/></e>"), ("other", "<other>1</other>"),
    ):
        yield dict(id=label, instance=f'<root xmlns="{ns}" xmlns:p="{ns}">{child}</root>', expected="probe")
    for label, tag, value in (("global-head", "e", "1"), ("global-text", "e", "abc"),
                              ("global-member", "e1", "123"), ("global-bad", "e1", "abc"),
                              ("global-overflow", "e1", "2147483648")):
        yield dict(id=label, instance=f'<{tag} xmlns="{ns}">{value}</{tag}>', expected="probe")


def controls(source):
    root = source["rootUri"]
    library, = source["documents"].keys() - {root}
    original = source["documents"][root]
    supplied = source["documents"][library]
    directive = '<xsd:include schemaLocation="test115044_inc.xsd"/>'
    local = '<xsd:element name="e" type="xsd:string"/>'
    global_e = '<xsd:element name="e" />'
    affiliation = ' substitutionGroup="foo:e"'
    member = '<xsd:element name="e1" type="xsd:int"' + affiliation + '/>'
    check(all(original.count(s) == 1 for s in (directive, local, global_e)) and
          supplied.count(member) == 1, "fixture fragments")

    def variant(key, xml, dep, ns="foo"):
        documents = {root: xml}
        if dep is not None:
            documents[library] = dep
        return dict(source, id=key, original=False, documents=documents, cases=list(instances(source, ns)))

    for location in ("chameleon", "projected-qualified", "targeted", "targeted-qualified", "entry"):
        for particle in ("local", "reference"):
            for head in ("implicit", "int", "integer"):
                for link in ("affiliated", "independent"):
                    for mode, ns in (("relative", "foo"), ("absolute", "urn:foo")):
                        xml = original.replace('"foo"', f'"{ns}"')
                        dep = supplied.replace('"foo"', f'"{ns}"')
                        if particle == "reference":
                            xml = xml.replace(local, '<xsd:element ref="e"/>')
                        if head != "implicit":
                            xml = xml.replace(global_e, f'<xsd:element name="e" type="xsd:{head}"/>')
                        if link == "independent":
                            dep = dep.replace(affiliation, "")
                        if location.endswith("-qualified"):
                            dep = dep.replace('<xsd:schema ', '<xsd:schema elementFormDefault="qualified" ')
                        if location.startswith("targeted"):
                            dep = dep.replace('<xsd:schema ', f'<xsd:schema targetNamespace="{ns}" ')
                        if location == "entry":
                            declaration = member if link == "affiliated" else member.replace(affiliation, "")
                            xml = xml.replace(directive, declaration.replace('<xsd:element ', f'<xsd:element xmlns:foo="{ns}" '))
                            dep = None
                        yield variant(f"{location}/{particle}/{head}/{link}/{mode}", xml, dep, ns)
    yield variant("edge/missing", original, None)
    yield variant("edge/empty", original, supplied.replace(member, ""))
    yield variant("edge/foreign", original, supplied.replace('<xsd:schema ', '<xsd:schema targetNamespace="urn:other" '))
    yield variant("edge/alias", original, supplied.replace("xmlns:foo", "xmlns:p").replace("foo:e", "p:e"))
    yield variant("edge/rebound", original, supplied.replace('xmlns:foo="foo"', 'xmlns:foo="urn:other"'))
    yield variant("edge/unbound", original, supplied.replace("foo:e", "missing:e"))
    yield variant("edge/string", original, supplied.replace("xsd:int", "xsd:string"))
    independent = supplied.replace(affiliation, "")
    yield variant("edge/plain", original, independent.replace(' type="xsd:int"', ""))
    yield variant("edge/plain-string", original, independent.replace("xsd:int", "xsd:string"))
    yield variant("edge/plain-integer", original, independent.replace("xsd:int", "xsd:integer"))
    yield variant("edge/implicit-member", original, supplied.replace(' type="xsd:int"', ""))
    yield variant("edge/duplicate", original, supplied.replace(member, member * 2))


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "groupb010v/package-replay.json")
    request = work / "audit196.input.json"
    shutil.copyfile(payload / request.name, request)
    check(digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, receipt["dllSha256"]
        shutil.copyfile(source, work / name)
        check(digest(work / name) == expected, name)

    rows = compare(work, request.name, "audit.json")
    check(digest(work / "audit.json") == receipt["outputs"]["audit196"], "audit output")
    groups = read(request)
    verify(groups, rows)
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 116, "Invalid": 71, None: 9}, "inventory")
    return observe(groups, rows, work)


def observe(groups, rows, work):
    selected = [g for g in groups if g["id"] == KEY]
    check(len(selected) == 1 and all(len(g["cases"]) == 1 for g in selected), "fixture inventory")
    trials = []
    for source in selected:
        variants = list(controls(source))
        check(variants[0]["documents"] == source["documents"], "original reconstruction")
        check(variants[0]["cases"][0]["instance"] == source["cases"][0]["instance"], "original instance")
        check(len({tuple(g["documents"].values()) for g in variants}) == len(variants), "distinct schemas")
        trials.extend(variants)
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare(work, "controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 132 and len(results) == 2640, "control inventory")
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
        check(all(r["scalarCompile"] == row["scalarCompile"] for r in results if r["id"] == name),
              "inconsistent control compilation")
        check(diagnostic["id"] == name and diagnostic["outcome"] == row["scalarCompile"], "trace disagreement")
        if row["scalarCompile"] == "Unsupported":
            check(diagnostic["reason"] and diagnostic["phase"], "missing reason")
        if name in original_ids:
            diagnostic.update(case=row["caseId"], expected=row["expected"], category=categories[row["caseId"]])
        else:
            diagnostic["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in results if r["id"] == name}
        report.append(diagnostic)
    probes = []
    for trial, row in zip(trials, report[1:], strict=True):
        cases = [c for c in trial["cases"] if not c["id"].startswith("global-")
                 and row["assessments"][c["id"]] == "Valid"]
        if cases:
            probes.append(dict(trial, cases=cases))
    values = prior["typed_reads"](probes, work)
    for row in report[1:]:
        if row["outcome"] == "Valid":
            row["values"] = {case: values.pop(row["id"] + "/" + case)
                             for case, verdict in row["assessments"].items()
                             if verdict == "Valid" and not case.startswith("global-")}
    check(not values, "extra values")
    validate(report)
    return report


def validate(report):
    fixture, *trials = report
    attribute = "Unsupported schema attribute."
    check(fixture["id"] == KEY and fixture["expected"] == "invalid" and
          (fixture["phase"], fixture["outcome"], fixture["reason"]) ==
          ("assembly", "Unsupported", attribute), "original refusal")
    check(Counter(r["outcome"] for r in trials) == {"Valid": 42, "Invalid": 1, "Unsupported": 89},
          "schema inventory")
    for row in trials:
        key = row["id"]
        phase, outcome, reason = "assembly", "Unsupported", attribute
        edge = key.startswith("edge/")
        if edge:
            if key in ("edge/missing", "edge/empty"):
                phase, outcome, reason = None, "Valid", None
                particle, head, link = "local", "implicit", "independent"
            elif key == "edge/foreign":
                outcome, reason = "Invalid", "Catalog source targetNamespace differs from its reference."
            elif key == "edge/plain":
                reason = "Unexpected schema child structure."
        else:
            location, particle, head, link, mode = key.split("/")
            if location == "targeted":
                reason = "Per-source form/assertion contexts differ."
            elif location in ("targeted-qualified", "entry"):
                if head == "implicit" and link == "affiliated":
                    phase = "compilation"
                    reason = "The substitution head must have an admitted simple type."
                else:
                    phase, outcome, reason = None, "Valid", None
        check((row["phase"], row["outcome"], row["reason"]) == (phase, outcome, reason), key)
        results = row["assessments"]
        check(len(results) == 20, key)
        if outcome != "Valid":
            check(all(v is None for v in results.values()) and "values" not in row, key)
            continue
        expected = dict.fromkeys(results, "Invalid")
        expected["global-head"] = "Valid"
        if not edge:
            expected["global-member"] = "Valid"
        if head == "implicit":
            expected["global-text"] = "Valid"
            if particle == "reference":
                expected["nested"] = "Unsupported"
        if particle == "local" or head == "implicit":
            values = {"head": ["String/ 007 "], "string": ["String/abc"], "empty": ["String/"]}
        else:
            values = {"head": ["Integer/7"]}
            if link == "affiliated":
                values.update(fixture=["Integer/123"], member=["Integer/7"], alias=["Integer/42"])
        expected.update(dict.fromkeys(values, "Valid"))
        check(results == expected and row["values"] == values, key)
    check(sum(len(r.get("values", {})) for r in trials) == 118, "typed reads")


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
    print("Verified 196 original cases and 2,640 diagnostic observations.")
