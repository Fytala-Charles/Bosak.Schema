"""Isolate the sequence wildcard limits in the original s3_10_1v02 catalog."""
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
KEY = "wildcard/s3_10_1v02"


def instances(source, prefix, excluded):
    original = source["cases"][0]["instance"]
    if not prefix:
        yield dict(id="fixture", instance=original, expected="probe")
    for label, content in (
        ("empty", ""), ("a", "<a>1</a>"), ("b", "<b>1</b>"), ("c", "<c>1</c>"),
        ("d", "<d> +007 </d>"), ("alias", "<p:b>1</p:b>"), ("bad", "<b>bad</b>"),
        ("unknown", "<u> raw </u>"), ("other", "<z:b>2</z:b>"), ("local", '<b xmlns="">3</b>'),
        ("excluded-b", "<b:x/>"), ("excluded-c", "<c:x/>"), ("repeat", "<b>1</b><b>2</b>"),
        ("pair", "<d>4</d><b>2</b>"), ("tail", "<b>1</b><c:x/>"), ("text", "abc"),
    ):
        xml = (f'<root xmlns="{prefix}a" xmlns:p="{prefix}a" xmlns:b="{excluded}b" '
               f'xmlns:c="{excluded}c" xmlns:z="{prefix}z">{content}</root>')
        yield dict(id=label, instance=xml, expected="probe")


def controls(source):
    uri = source["rootUri"]
    original = source["documents"][uri]
    start = original.index('<complexType name="t">')
    end = original.index('</complexType>') + len('</complexType>')
    owner = original[start:end]
    root = '<element name="root" type="a:t"/>'
    wildcard = '<any notNamespace="b c" notQName="a:a b a:c" processContents="lax" maxOccurs="unbounded"/>'
    check(original.count(root) == owner.count(wildcard) == 1, "fixture fragments")
    inline = original[:start] + original[end:].replace(
        root, '<element name="root">' + owner.replace(' name="t"', '') + '</element>')
    for location, entry in (("named", original), ("inline", inline)):
        for bounds, occurs in (("many", ' maxOccurs="unbounded"'), ("one", ""),
                               ("optional", ' minOccurs="0"'), ("star", ' minOccurs="0" maxOccurs="unbounded"')):
            for names, exclusions in (("both", ' notNamespace="b c" notQName="a:a b a:c"'),
                                      ("ns", ' notNamespace="b c"'), ("qname", ' notQName="a:a b a:c"'),
                                      ("none", "")):
                template = entry.replace(wildcard, f'<any{exclusions} processContents="lax"{occurs}/>')
                for mode, prefix, excluded in (("relative", "", ""), ("absolute", "urn:", "urn:"),
                                               ("target-only", "urn:", ""), ("list-only", "", "urn:")):
                    if names in ("qname", "none") and mode in ("target-only", "list-only"):
                        continue
                    schema = template
                    if prefix:
                        schema = schema.replace('xmlns:a="a"', 'xmlns:a="urn:a"')
                        schema = schema.replace('targetNamespace="a"', 'targetNamespace="urn:a"')
                    if excluded:
                        for name in "bc":
                            schema = schema.replace(f'xmlns:{name}="{name}"', f'xmlns:{name}="urn:{name}"')
                        schema = schema.replace('notNamespace="b c"', 'notNamespace="urn:b urn:c"')
                    yield dict(source, id=f"{location}/{bounds}/{names}/{mode}", original=False,
                               documents={uri: schema}, cases=list(instances(source, prefix, excluded)))


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "particlesdb006/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 114, "Invalid": 71, None: 11}, "inventory")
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
    check(len(trials) == 96 and len(results) == 1584, "control inventory")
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
        if row["outcome"] == "Valid":
            cases = [c for c in trial["cases"] if c["id"] in {"fixture", "a", "b", "c", "d", "alias"}
                     and row["assessments"][c["id"]] == "Valid"]
            probes.append(dict(trial, cases=cases))
    values = prior["typed_reads"](probes, work)
    for probe in probes:
        name = probe["id"]
        index_row = next(r for r in report if r["id"] == name)
        index_row["values"] = {c["id"]: values.pop(name + "/" + c["id"]) for c in probe["cases"]}
    check(not values, "extra values")
    validate(report)
    return report


def validate(report):
    fixture, *trials = report
    owner = "Optional element wildcard requires an inline global owner."
    check(fixture["id"] == KEY and fixture["expected"] == "valid" and fixture["outcome"] == "Unsupported"
          and fixture["phase"] == "compilation" and fixture["reason"] == owner, "original refusal")
    check(Counter(r["outcome"] for r in trials) == {"Valid": 2, "Unsupported": 94}, "schema inventory")
    for row in trials:
        key = row["id"]
        location, bounds, names, mode = key.split("/")
        if location == "named":
            reason = owner
        elif names in ("both", "qname"):
            reason = "Unsupported schema attribute."
        elif bounds == "star":
            reason = "Occurrence is not a bounded integer."
        elif bounds != "optional" or names == "none":
            reason = "Element wildcard must be optional, lax and negatively namespace constrained."
        elif mode in ("relative", "target-only"):
            reason = "Namespace token is outside the bounded wildcard profile."
        else:
            reason = None
        check(row["reason"] == reason, key)
        if reason:
            check(row["phase"] == "compilation" and row["outcome"] == "Unsupported"
                  and all(v is None for v in row["assessments"].values()), key)
            continue
        valid = {"empty", "a", "b", "c", "d", "alias", "unknown", "other", "local"}
        integers = {"a", "b", "c", "d", "alias"}
        if mode == "list-only":
            valid.add("fixture")
            integers.add("fixture")
        check(row["phase"] is None and row["outcome"] == "Valid", key)
        check(row["assessments"] == {case: "Valid" if case in valid else "Invalid"
                                    for case in valid | {"bad", "excluded-b", "excluded-c", "repeat",
                                                         "pair", "tail", "text"}}, key)
        check(row["values"] == {case: ["Integer/7" if case == "d" else "Integer/1"]
                                for case in integers}, key)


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
    print("Verified 196 original cases and 1,584 diagnostic observations.")
