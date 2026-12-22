"""Reassess 25 refusals and compare singleton float and wildcard controls."""
import argparse
from collections import Counter
from copy import deepcopy
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-29-review/replay.py"))
read, check, digest, verify, trace = (prior[k] for k in ("read", "check", "digest", "verify", "trace"))


def controls(groups):
    by_id = {g["id"]: g for g in groups}
    source = by_id["TypeAlternativeTests/s3_12ii01"]
    uri = source["rootUri"]
    test = """<xs:alternative test="@type='float'" type="tns:floatType" />"""
    other = test.replace("'float'", "'other'")
    cases = [dict(id="original", instance=source["cases"][0]["instance"], expected="probe")]

    def add(label, content):
        xml = f'<t:root xmlns:t="http://xstest-tns">{content}</t:root>'
        cases.append(dict(id=label, instance=xml, expected="probe"))

    for label, attr in (("float", ' type="float"'), ("other", ' type="other"'),
                        ("case", ' type="Float"'), ("spaces", ' type=" float "'), ("absent", "")):
        for count in range(7):
            for value in ("1.5", "INVALID"):
                add(f"{label}-{count}-{value}", f"<elem1{attr}>{value}</elem1>" * count)
    for count in range(1, 6):
        for index in range(count):
            items = ['<elem1 type="float">1.5</elem1>'] * count
            items[index] = '<elem1 type="float">INVALID</elem1>'
            add(f"bad-{count}-{index}", "".join(items))
    for value in ("INF", "-INF", "NaN", "1e2", "", "1.5.0"):
        add("lexical-" + value, f'<elem1 type="float">{value}</elem1>')
    add("foreign", '<t:elem1 type="float">1.5</t:elem1>')
    add("mixed", '<elem1 type="float">1</elem1><elem1>INVALID</elem1>')
    for mode, table in (("single", test), ("duplicate", test * 2),
                        ("append", test + other), ("prepend", other + test)):
        trial = deepcopy(source)
        trial.update(id="float/" + mode, original=False, cases=cases)
        check(trial["documents"][uri].count(test) == 1, mode)
        trial["documents"][uri] = trial["documents"][uri].replace(test, table)
        yield trial

    source = by_id["wildcard/s3_10_1v02"]
    uri = source["rootUri"]
    cases = []
    for label, child in (("a", "<a>1</a>"), ("b", "<b>1</b>"), ("c", "<c>1</c>"),
                         ("d", "<d>1</d>"), ("invalid", "<b>x</b>"), ("unknown", "<other/>"),
                         ("excluded", '<b xmlns="b"/>'), ("foreign", '<b xmlns="z"/>')):
        for count in (0, 1, 2):
            xml = f'<root xmlns="a">{child * count}</root>'
            cases.append(dict(id=f"{label}-{count}", instance=xml, expected="probe"))
    for owner in ("named", "inline"):
        for names in ("exclude", "omit"):
            for bounds in ("repeated", "optional"):
                trial = deepcopy(source)
                key = f"wildcard/{owner}/{names}/{bounds}"
                trial.update(id=key, original=False, cases=cases)
                schema = source["documents"][uri]
                if owner == "inline":
                    start = schema.index('<complexType name="t">')
                    end = schema.index("</complexType>", start) + len("</complexType>")
                    body = schema[start:end].replace(' name="t"', "")
                    schema = schema[:start] + schema[end:]
                    schema = schema.replace('<element name="root" type="a:t"/>', '<element name="root">' + body + '</element>')
                if names == "omit":
                    schema = schema.replace(' notQName="a:a b a:c"', "")
                if bounds == "optional":
                    schema = schema.replace('maxOccurs="unbounded"', 'minOccurs="0"')
                trial["documents"][uri] = schema
                yield trial
                if key == "wildcard/inline/omit/optional":
                    absolute = schema.replace('notNamespace="b c"', 'notNamespace="urn:b urn:c"')
                    for prefix in ("a", "b", "c"):
                        absolute = absolute.replace(f'xmlns:{prefix}="{prefix}"', f'xmlns:{prefix}="urn:{prefix}"')
                    absolute = absolute.replace('targetNamespace="a"', 'targetNamespace="urn:a"')
                    for variant in ("absolute", "absolute-no-globals"):
                        probe = deepcopy(trial)
                        probe["id"] = key + "/" + variant
                        if variant == "absolute-no-globals":
                            for name in "abcd":
                                absolute = absolute.replace(f'<element name="{name}" type="integer"/>', "")
                        probe["documents"][uri] = absolute
                        for case in probe["cases"]:
                            for ns in ("a", "b", "z"):
                                case["instance"] = case["instance"].replace(f'xmlns="{ns}"', f'xmlns="urn:{ns}"')
                        yield probe


def validate(report):
    resolved = {"CTA/cta0012", "TypeAlternativeTests/s3_12ii05", "PopenContent/s3_4_1v11",
                "MS-Particles2006-07-15/particlesIc006"}
    previous = read(prior["HERE"] / "review.json")
    originals = [r for r in previous if "case" in r and r["id"] not in resolved]
    check(len(originals) == 25 and report[:25] == originals, "original refusal drift")
    check(Counter((r["phase"], r["expected"]) for r in originals) == {
        ("assembly", "valid"): 8, ("assembly", "invalid"): 5,
        ("compilation", "valid"): 9, ("compilation", "invalid"): 3}, "refusal inventory")
    for row in report[25:]:
        name = row["id"]
        floating = name.startswith("float/")
        admitted = (floating and name != "float/single") or "/absolute" in name
        check(row["outcome"] == ("Valid" if admitted else "Unsupported"), name)
        valid = set()
        if floating:
            valid.update(("lexical-INF", "lexical--INF", "lexical-NaN", "lexical-1e2", "mixed"))
            for selector in ("float", "other", "case", "spaces", "absent"):
                selected = selector == "float" or (selector == "other" and name != "float/duplicate")
                for count in range(1, 6):
                    valid.add(f"{selector}-{count}-1.5")
                    if not selected:
                        valid.add(f"{selector}-{count}-INVALID")
        else:
            for label in ("a", "b", "c", "d", "invalid", "unknown", "excluded", "foreign"):
                valid.add(label + "-0")
                if label != "excluded" and (label != "invalid" or name.endswith("-no-globals")):
                    valid.add(label + "-1")
        check(len(row["assessments"]) == (94 if floating else 24), name)
        for label, actual in row["assessments"].items():
            expected = ("Valid" if label in valid else "Invalid") if admitted else None
            check(actual == expected, (name, label, actual))
    check(Counter(v for r in report[25:] for v in r["assessments"].values()) ==
          {"Valid": 169, "Invalid": 161, None: 286}, "control totals")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "chapter-inheritance/package-replay.json")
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
    groups = read(request)
    verify(groups, rows)
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 105, "Invalid": 66, None: 25}, "inventory")
    ids = {r["id"] for r in rows if r["scalarCompile"] == "Unsupported"}
    selected = [g for g in groups if g["id"] in ids]
    check(len(ids) == len(selected) == 25 and all(len(g["cases"]) == 1 for g in selected), "refusals")
    check(all(r["scalarAssessment"] is None or r["scalarAssessment"].lower() == r["expected"]
              for r in rows), "wrong verdict")
    trials = list(controls(selected))
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 14 and len(results) == 616, "control inventory")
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
    validate(report)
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
    print("Verified both sessions on 196 originals and 616 controls, plus 39 compilation traces.")
