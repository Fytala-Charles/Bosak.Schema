"""Isolate transitive substitution and occurrence limits in disallowedsubst00401m1."""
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
KEY = "ElemDecl/disallowedsubst00401m1"


NS = "ElemDecl/disallowedSubst"


def instances(source):
    yield dict(id="fixture", instance=source["cases"][0]["instance"], expected="probe")
    head, first, second = "<Head/>", "<Member1/>", "<Member2/>"
    for label, children in (
        ("empty", ""), ("head", head), ("first", first), ("second", second),
        ("alias", "<p:Member2/>"), ("foreign", '<Member2 xmlns="urn:other"/>'),
        ("local", '<Member2 xmlns=""/>'), ("unknown", "<Other/>"),
        ("repeat", second * 2), ("pair", first + second), ("reverse", second + first),
        ("mixed", head + first + second), ("head-pair", head * 2), ("head-three", head * 3),
        ("head-text", "<Head> 007 </Head>"), ("text", "<Member2> 007 </Member2>"),
        ("ordered", "<Member2>two</Member2><Member1>one</Member1>"),
        ("nested-head", "<Head><x/></Head>"), ("first-text", "<Member1>one</Member1>"),
        ("nested", "<Member2><x/></Member2>"), ("bad-tail", head + "<Other/>"),
        ("sixteen", second * 16), ("seventeen", second * 17),
        ("head-sixteen", head * 16), ("head-seventeen", head * 17),
    ):
        xml = f'<root xmlns="{NS}" xmlns:p="{NS}">{children}</root>'
        yield dict(id=label, instance=xml, expected="probe")


def controls(source):
    uri = source["rootUri"]
    original = source["documents"][uri]
    head = '<xsd:element name="Head"/>'
    first = '<xsd:element name="Member1" substitutionGroup="Head"/>'
    second = '<xsd:element name="Member2" substitutionGroup="Member1"/>'
    bound = ' maxOccurs="unbounded"'
    check(all(original.count(s) == 1 for s in (head, first, second, bound)), "fixture fragments")
    cases = list(instances(source))

    def variant(key, xml):
        return dict(source, id=key, original=False, documents={uri: xml}, cases=cases)

    for topology in ("chain", "siblings", "direct", "first", "independent", "head"):
        schema = original
        if topology in ("siblings", "direct"):
            schema = schema.replace(second, second.replace('substitutionGroup="Member1"', 'substitutionGroup="Head"'))
        if topology in ("direct", "head"):
            schema = schema.replace(first, "")
        if topology in ("first", "head"):
            schema = schema.replace(second, "")
        if topology == "independent":
            schema = schema.replace(' substitutionGroup="Head"', "").replace(' substitutionGroup="Member1"', "")
        for kind in ("implicit", "anyType", "string"):
            typed = schema if kind == "implicit" else schema.replace(head, f'<xsd:element name="Head" type="xsd:{kind}"/>')
            for limit, occurs in (("many", bound), ("one", ""), ("two", ' maxOccurs="2"'),
                                  ("sixteen", ' maxOccurs="16"')):
                yield variant(f"{topology}/{kind}/{limit}", typed.replace(bound, occurs))
    for leaf in ("anyType", "string"):
        for member in ("first", "second", "both"):
            xml = original
            for node in ([first, second] if member == "both" else [first if member == "first" else second]):
                xml = xml.replace(node, node[:-2] + f' type="xsd:{leaf}"/>')
            yield variant(f"typed/{leaf}/{member}", xml)
    for kind in ("implicit", "string"):
        xml = original.replace(bound, ' maxOccurs="2"')
        if kind == "string":
            xml = xml.replace(head, '<xsd:element name="Head" type="xsd:string"/>')
        for target in ("Head", "Member1"):
            name = f'name="{target}"'
            yield variant(f"block/{kind}/{target}", xml.replace(name, name + ' block="substitution"'))
        yield variant(f"middle/{kind}", xml.replace('ref="Head"', 'ref="Member1"'))
        yield variant(f"missing/{kind}", xml.replace(first, ""))
        yield variant(f"cycle/{kind}", xml.replace(first, first.replace('substitutionGroup="Head"', 'substitutionGroup="Member2"')))


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "elemz021f/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 116, "Invalid": 72, None: 8}, "inventory")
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
    check(len(trials) == 88 and len(results) == 2288, "control inventory")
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
        cases = [c for c in trial["cases"] if row["assessments"][c["id"]] == "Valid"]
        if cases:
            probes.append(dict(trial, cases=cases))
    values = prior["typed_reads"](probes, work)
    for row in report[1:]:
        if row["outcome"] == "Valid":
            row["values"] = {case: values.pop(row["id"] + "/" + case)
                             for case, verdict in row["assessments"].items()
                             if verdict == "Valid"}
    check(not values, "extra values")
    validate(report)
    return report


def validate(report):
    fixture, *trials = report
    simple = "The substitution head must have an admitted simple type."
    check(fixture["id"] == KEY and fixture["expected"] == "valid" and
          (fixture["phase"], fixture["outcome"], fixture["reason"]) ==
          ("compilation", "Unsupported", simple), "original refusal")
    check(Counter(r["outcome"] for r in trials) == {"Valid": 39, "Invalid": 4, "Unsupported": 45},
          "schema inventory")
    for row in trials:
        key = row["id"]
        shape, kind, *option = key.split("/")
        independent = shape in ("head", "independent")
        limit = "two" if shape in ("block", "middle") else next(iter(option), "")
        phase, outcome, reason = "compilation", "Unsupported", simple
        if shape == "missing":
            outcome, reason = "Invalid", "The substitution head is absent from the closed schema."
        elif shape == "cycle":
            outcome, reason = "Invalid", "Circular substitution affiliations are invalid."
        elif independent and kind != "string" and limit == "many":
            reason = "Element reference occurrence outside the sequence profile."
        elif independent or kind == "string" and shape != "typed":
            phase, outcome, reason = None, "Valid", None
        check((row["phase"], row["outcome"], row["reason"]) == (phase, outcome, reason), key)
        results = row["assessments"]
        check(len(results) == 26, key)
        if outcome != "Valid":
            check(all(v is None for v in results.values()) and "values" not in row, key)
            continue
        expected = dict.fromkeys(results, "Invalid")
        values = {}
        maximum = {"one": 1, "two": 2, "sixteen": 16, "many": 16}[limit]
        blocked = shape == "block" and option == ["Head"]
        first = not independent and not blocked and shape != "direct"
        second = not independent and not blocked and shape != "first"

        def accept(case, *items):
            if len(items) <= maximum:
                expected[case] = "Valid"
                values[case] = ["String/" + value for value in items]
            elif limit == "many":
                expected[case] = "Unsupported"

        if shape != "middle":
            accept("head", "")
            accept("head-text", " 007 ")
            for label, count in (("pair", 2), ("three", 3), ("sixteen", 16), ("seventeen", 17)):
                accept("head-" + label, *([""] * count))
            if kind != "string":
                expected["nested-head"] = "Unsupported"
        if first:
            accept("first", "")
            accept("first-text", "one")
        if second:
            for label in ("fixture", "second", "alias"):
                accept(label, "")
            accept("text", " 007 ")
            accept("repeat", "", "")
            accept("sixteen", *([""] * 16))
            accept("seventeen", *([""] * 17))
        if first and second:
            accept("pair", "", "")
            accept("reverse", "", "")
            accept("ordered", "two", "one")
            if shape != "middle":
                accept("mixed", "", "", "")
        check(results == expected and row["values"] == values, key)
    check(sum(len(r.get("values", {})) for r in trials) == 265 and
          sum(len(v) for r in trials for v in r.get("values", {}).values()) == 698, "typed reads")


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
    print("Verified 196 original cases and 2,288 diagnostic observations.")
