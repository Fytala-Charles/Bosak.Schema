"""Isolate chapter defaults, selector types and inheritance in cta0012."""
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
KEY = "CTA/cta0012"


def controls(source):
    cases = [dict(id="original", instance=source["cases"][0]["instance"], expected="probe")]
    for lang in ("de", "fr", "it", "", "123"):
        attr = f' lang="{lang}"' if lang else ""
        for child in ("de", "fr", "en", "other"):
            xml = f"<doc{attr}><chap><{child}/></chap></doc>"
            cases.append(dict(id=f"{lang or 'absent'}-{child}", instance=xml, expected="probe"))
    for label, content in (
        ("missing", ""), ("empty", "<chap/>"), ("repeat", "<chap><de/></chap>" * 2),
        ("mixed", "<chap><de/></chap><chap><fr/></chap>"),
        ("local", '<chap lang="fr"><fr/></chap>'),
    ):
        cases.append(dict(id=label, instance=f'<doc lang="de">{content}</doc>', expected="probe"))

    uri = source["rootUri"]
    schema = source["documents"][uri]
    start = schema.index("<xs:alternative>")
    end = schema.index("</xs:alternative>", start) + len("</xs:alternative>")
    use = '<xs:attribute ref="lang" inheritable="false"/>'
    decl = '<xs:attribute name="lang" type="xs:language" inheritable="true"/>'
    check(schema.count(use) == schema.count(decl) == 1, "source attributes")

    def flag(value):
        return "" if value == "absent" else f' inheritable="{value}"'

    for mode, fallback in (("inline", schema[start:end]), ("error", '<xs:alternative type="xs:error"/>'),
                           ("implicit", "")):
        for kind in ("language", "string"):
            for declaration in ("true", "false", "absent", "local"):
                for usage in ("true", "false", "absent"):
                    trial = deepcopy(source)
                    name = f"{mode}/{kind}/{declaration}/{usage}"
                    trial.update(id=name, original=False, cases=cases)
                    body = schema[:start] + fallback + schema[end:]
                    typed = f'<xs:attribute name="lang" type="xs:{kind}"'
                    if declaration == "local":
                        body = body.replace(decl, "").replace(use, typed + flag(usage) + "/>")
                    else:
                        body = body.replace(decl, typed + flag(declaration) + "/>")
                        body = body.replace(use, '<xs:attribute ref="lang"' + flag(usage) + "/>")
                    trial["documents"][uri] = body
                    yield trial


def validate(report):
    check(len(report) == 73 and report[0]["id"] == KEY and report[0]["expected"] == "valid" and
          report[0]["reason"] == "Unsupported schema attribute.", "original refusal")
    for row in report[1:]:
        mode, kind, declaration, usage = row["id"].split("/")
        reason = None
        if declaration in ("true", "false"):
            reason = "Unsupported schema attribute."
        elif mode == "inline":
            reason = "Unexpected schema child structure."
        check(row["outcome"] == ("Unsupported" if reason else "Valid") and row["reason"] == reason,
              row["id"])
        valid = set()
        inherited = usage == "true"
        for lang in ("de", "fr", "it", "absent", "123"):
            if kind == "language" and lang == "123":
                continue
            if inherited and lang in ("de", "fr"):
                valid.add(f"{lang}-{lang}")
            elif mode == "implicit":
                valid.update(f"{lang}-{child}" for child in ("de", "fr", "en", "other"))
        if inherited or mode == "implicit":
            valid.add("repeat")
        if not inherited and mode == "implicit":
            valid.update(("original", "empty", "mixed"))
        check(len(row["assessments"]) == 26, row["id"])
        for case, actual in row["assessments"].items():
            expected = None if reason else ("Valid" if case in valid else "Invalid")
            check(actual == expected, (row["id"], case, actual))
    counts = Counter(v for row in report[1:] for v in row["assessments"].values())
    check(counts == {"Valid": 240, "Invalid": 384, None: 1248}, "control totals")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "conditional-error-alternative/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 104, "Invalid": 66, None: 26}, "inventory")
    selected = [g for g in groups if g["id"] == KEY]
    source, = selected
    trials = list(controls(source))
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 72 and len(results) == 1872, "control inventory")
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
    print("Verified both sessions on 196 originals and 1,872 controls, plus 73 compilation traces.")
