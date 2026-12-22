"""Isolate nested address alternatives for s3_12ii04."""
import argparse
from collections import Counter
from copy import deepcopy
import json
from pathlib import Path
import re
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "remaining-29-review/replay.py"))
read, check, digest, verify, trace = (prior[k] for k in ("read", "check", "digest", "verify", "trace"))
KEY = "TypeAlternativeTests/s3_12ii04"


def controls(source):
    uri = source["rootUri"]
    schema = source["documents"][uri]
    cases = [dict(id="original", instance=source["cases"][0]["instance"], expected="probe")]

    def add(label, items):
        xml = '<ns:invoice xmlns:ns="tns">' + items + '</ns:invoice>'
        cases.append(dict(id=label, instance=xml, expected="probe"))

    us = "<state>TX</state><currency>USD</currency><zip>123</zip>"
    ca = "<province>ON</province><currency>CAD</currency><postal>456</postal>"
    prefix = "A<street/>B"
    for country in ("us", "can", "other", "absent"):
        attr = "" if country == "absent" else f' country="{country}"'
        for label, content in (
            ("empty", ""), ("text", "A"), ("street", prefix),
            ("us", us), ("can", ca), ("prefix-us", prefix + us), ("prefix-can", prefix + ca),
            ("double-us", "<street/><city/>" + us), ("extra-can", prefix + ca + "<extra/>"),
            ("bad-us", prefix + us.replace("123", "A123")), ("bad-can", prefix + ca.replace("456", "X")),
            ("overflow", prefix + us.replace("123", "2147483648")),
            ("shadow", "<state/>" + us), ("duplicate-currency", prefix + us.replace("state", "currency")),
        ):
            add(country + "-" + label, f'<item><address{attr}>{content}</address></item>')

    a = f'<address country="us" type="shipping">{prefix}{us}</address>'
    b = f'<address country="can" type="billing">{prefix}{ca}</address>'
    add("no-item", "")
    add("no-address", "<item/>")
    add("bad-type", "<item>" + a.replace("shipping", "unknown") + "</item>")
    add("two-items", f"<item>{a}</item><item>{b}</item>")
    add("two-addresses", f"<item>{a}{b}</item>")
    add("three", f"<item>{a}{b}</item><item>{b}</item>")
    add("small-four", "<item>" + "<address><street/></address>" * 4 + "</item>")
    add("repeated", f"<item>{a}{b}</item><item>{b}{a}</item>")
    add("late-error", f"<item>{a}{b}</item><item>{b}{a.replace('123', 'X')}</item>")
    add("qualified", "<item>" + a.replace("state", "ns:state") + "</item>")

    def trial(label, xml):
        group = deepcopy(source)
        group.update(id=label, original=False, cases=cases)
        group["documents"][uri] = xml
        return group

    yield trial("implicit", schema)
    for label, attrs in (("one", 'minOccurs="1"'), ("two", 'minOccurs="2"'),
                         ("optional", 'minOccurs="0"'), ("bounded", 'minOccurs="0" maxOccurs="1"'),
                         ("required-bounded", 'minOccurs="1" maxOccurs="1"'),
                         ("strict", 'minOccurs="0" processContents="strict"'),
                         ("local", 'minOccurs="0" namespace="##local"')):
        if "maxOccurs" not in attrs:
            attrs += ' maxOccurs="unbounded"'
        if "processContents" not in attrs:
            attrs += ' processContents="lax"'
        xml, count = re.subn(r"<xs:any\s+[^>]*>", f"<xs:any {attrs}>", schema)
        check(count == 1, "wildcard")
        yield trial(label, xml)
        if label == "optional":
            for name in ("item", "address"):
                limited, count = re.subn(f'(<xs:element name="{name}"[^>]*?)maxOccurs="unbounded"',
                                         r'\g<1>maxOccurs="1"', xml)
                check(count == 1, name)
                yield trial(name, limited)


def validate(report):
    optional = {"optional", "bounded", "item", "address"}
    valid = {"us-us", "us-prefix-us", "can-can", "can-prefix-can",
             "absent-empty", "absent-text", "absent-street"}
    unbounded = {"us-double-us", "absent-us", "absent-can", "absent-prefix-us", "absent-prefix-can",
                 "absent-bad-us", "absent-bad-can", "absent-overflow", "absent-shadow",
                 "absent-duplicate-currency"}
    for row in report:
        name = row["id"]
        outcomes = row.get("assessments", {})
        if name not in optional:
            check(row["outcome"] == "Unsupported" and all(v is None for v in outcomes.values()), name)
            if name in {KEY, "implicit", "one", "two", "required-bounded"}:
                check(row["reason"].startswith("Mixed lax content requires an optional wildcard"), name)
            continue
        check(row["outcome"] == "Valid", name)
        accepted = valid.copy()
        unsupported = set()
        if name != "bounded":
            accepted.update(unbounded)
            unsupported.update({"us-extra-can", "can-double-us", "absent-double-us", "absent-extra-can"})
        if name != "item":
            accepted.add("two-items")
        if name != "address":
            accepted.update({"two-addresses", "small-four"})
        if name in {"bounded", "optional"}:
            accepted.add("three")
            unsupported.add("repeated")
        check(accepted | unsupported <= outcomes.keys(), name)
        for case, actual in outcomes.items():
            expected = "Valid" if case in accepted else "Unsupported" if case in unsupported else "Invalid"
            check(actual == expected, f"{name}/{case}: expected {expected}, observed {actual}")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "mixed-title-restrictions/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 107, "Invalid": 67, None: 22}, "inventory")
    selected = [g for g in groups if g["id"] == KEY]
    source, = selected
    trials = list(controls(source))
    check(trials[0]["documents"] == source["documents"], "original reconstruction")
    check(len({g["documents"][source["rootUri"]] for g in trials}) == 10, "distinct schemas")
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 10 and len(results) == 670, "control inventory")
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
    print("Verified both sessions on 196 originals, 670 controls and 11 compilation traces.")
