"""Isolate the sequence wildcard and open-content restriction in open022."""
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
KEY = "Open/open022"


NS = "http://open.com/"


def instances(source):
    yield dict(id="fixture", instance=source["cases"][0]["instance"], expected="probe")
    one = "<o:extra>42</o:extra>"
    for label, content in (
        ("empty", ""), ("one", one), ("pair", one + "<o:extra>97</o:extra>"),
        ("different", one + "<o:other> 007 </o:other>"), ("blank", "<o:extra/>"),
        ("alias", "<p:extra>42</p:extra>"), ("local", "<extra/>"), ("foreign", "<z:extra/>"),
        ("bad-first", "<extra/>" + one), ("bad-last", one + "<z:extra/>"),
        ("nested", "<o:extra><o:item/></o:extra>"), ("attribute", '<o:extra a="1"/>'),
        ("text", "abc"), ("whitespace", "  "), ("sixteen", one * 16), ("seventeen", one * 17),
    ):
        xml = f'<doc xmlns:o="{NS}" xmlns:p="{NS}" xmlns:z="urn:other">{content}</doc>'
        yield dict(id=label, instance=xml, expected="probe")


def controls(source):
    uri = source["rootUri"]
    original = source["documents"][uri]

    def fragment(start, end):
        first = original.index(start)
        return original[first:original.index(end, first) + len(end)]

    base = fragment('<xs:complexType name="B">', '</xs:complexType>')
    derived = fragment('<xs:complexType name="R">', '</xs:complexType>')
    sequence = fragment('<xs:sequence>', '</xs:sequence>')
    opened = fragment('<xs:openContent', '</xs:openContent>')
    empty = '<xs:sequence/>'
    doc = '<xs:element name="doc" type="R"/>'
    check(original.count(doc) == original.count(empty) == 1, "fixture fragments")
    cases = list(instances(source))

    def variant(key, xml):
        return dict(source, id=key, original=False, documents={uri: xml}, cases=cases)

    bases = {
        "original": base,
        "once": base.replace(' maxOccurs="unbounded"', ''),
        "required": base.replace(' minOccurs="0"', ''),
        "skip": base.replace('"lax"', '"skip"'),
        "strict": base.replace('"lax"', '"strict"'),
        "empty": base.replace(sequence, empty),
        "interleave": base.replace(sequence, opened),
        "interleave-empty": base.replace(sequence, opened + empty),
        "default": base.replace(sequence, opened.replace(' mode="interleave"', '')),
        "default-empty": base.replace(sequence, opened.replace(' mode="interleave"', '') + empty),
    }
    restrictions = {
        "original": derived,
        "default": derived.replace(' mode="interleave"', ''),
        "no-sequence": derived.replace(empty, ''),
        "default-only": derived.replace(' mode="interleave"', '').replace(empty, ''),
        "other": derived.replace(NS, "urn:other"),
        "wider": derived.replace(NS, "##any"),
        "strict": derived.replace('"lax"', '"strict"'),
        "suffix": derived.replace('"interleave"', '"suffix"'),
        "suffix-other": derived.replace('"interleave"', '"suffix"').replace(NS, "urn:other"),
        "suffix-wider": derived.replace('"interleave"', '"suffix"').replace(NS, "##any"),
        "suffix-strict": derived.replace('"interleave"', '"suffix"').replace('"lax"', '"strict"'),
        "suffix-skip": derived.replace('"interleave"', '"suffix"').replace('"lax"', '"skip"'),
        "closed": derived.replace(opened, ''),
        "absent": "",
    }
    for kind, body in bases.items():
        for label, restriction in restrictions.items():
            xml = original.replace(base, body).replace(derived, restriction)
            if not restriction:
                xml = xml.replace(doc, doc.replace('"R"', '"B"'))
            yield variant(f"{kind}/{label}", xml)
    for label, body in bases.items():
        inline = body.replace(' name="B"', '')
        xml = original.replace(base, '').replace(derived, '').replace(
            doc, '<xs:element name="doc">' + inline + '</xs:element>')
        yield variant("inline/" + label, xml)


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "transitive-anytype/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 117, "Invalid": 72, None: 7}, "inventory")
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
    check(len(trials) == 150 and len(results) == 2550, "control inventory")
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
    check(len(report) == 151, "report inventory")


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
    print("Verified 196 original cases and 2,550 diagnostic observations.")
