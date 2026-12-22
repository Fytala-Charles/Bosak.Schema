"""Compare inline and named title restrictions for s3_12v02."""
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
KEY = "TypeAlternativeTests/s3_12v02"


def controls(source):
    cases = [dict(id="original", instance=source["cases"][0]["instance"], expected="probe")]

    def add(label, content):
        xml = f'<t:root xmlns:t="http://xstest-tns">{content}</t:root>'
        cases.append(dict(id=label, instance=xml, expected="probe"))

    for label, attr in (("text", ' type="text"'), ("number", ' type="number"'),
                        ("mixed", ' type="mixed"'), ("absent", ""),
                        ("case", ' type="Number"'), ("spaces", ' type=" number "')):
        for count in range(7):
            for value in ("12", "abc"):
                add(f"{label}-{count}-{value}", f"<title{attr}>{value}</title>" * count)
    for count in range(1, 6):
        for index in range(count):
            items = ['<title type="text">abc</title>'] * count
            items[index] = '<title type="number">abc</title>'
            add(f"position-{count}-{index}", "".join(items))
    add("foreign", '<t:title type="number">12</t:title>')
    add("unknown", '<other type="text"/>')
    add("empty-number", '<title type="number"/>')
    add("decimal", '<title type="number">1.2</title>')
    add("signed", '<title type="number"> -12 </title>')
    add("empty-mixed", '<title type="mixed"/>')

    uri = source["rootUri"]
    schema = source["documents"][uri]
    blocks = {}
    for label in ("text", "number"):
        start = schema.index(f"""<xs:alternative test="@type='{label}'">""")
        end = schema.index("</xs:alternative>", start) + len("</xs:alternative>")
        blocks[label] = schema[start:end]

    def variant(name, text, number, order=None):
        trial = deepcopy(source)
        trial.update(id=name, original=False, cases=cases)
        body = schema
        branches = {}
        for label, mode in (("text", text), ("number", number)):
            block = blocks[label]
            replacement = block if mode == "inline" else ""
            if mode == "named":
                target = label + "Control"
                definition = block[block.index("<xs:complexType>"):block.index("</xs:alternative>")]
                definition = definition.replace("<xs:complexType>", f'<xs:complexType name="{target}">')
                body = body.replace("</xs:schema>", definition + "</xs:schema>")
                replacement = f"""<xs:alternative test="@type='{label}'" type="tns:{target}"/>"""
            branches[label] = replacement
        if order:
            branches["text"] = branches["text"].replace("@type='text'", "@type='number'")
            if order == "integer-first":
                branches["text"], branches["number"] = branches["number"], branches["text"]
        # Splice by original offsets so a swapped block cannot be replaced twice.
        for label in ("number", "text"):
            start = schema.index(blocks[label])
            body = body[:start] + branches[label] + body[start + len(blocks[label]):]
        trial["documents"][uri] = body
        return trial

    for text in ("inline", "named", "omit"):
        for number in ("inline", "named", "omit"):
            yield variant(f"{text}/{number}", text, number)
    for mode in ("inline", "named"):
        for order in ("integer-first", "string-first"):
            yield variant(f"{mode}/{order}", mode, mode, order)
    reverse = variant("reverse-union", "named", "named")
    reverse["documents"][uri] = reverse["documents"][uri].replace("xs:integer xs:string", "xs:string xs:integer")
    yield reverse


def validate(report):
    check(len(report) == 15 and report[0]["id"] == KEY and report[0]["expected"] == "valid",
          "original inventory")
    for row in report:
        name = row["id"]
        reason = None
        if name == KEY or "inline" in name.split("/"):
            reason = "Expected a finite local mixed alternative table."
        elif name == "reverse-union":
            reason = "Expected the ordered integer and string union."
        check(row["outcome"] == ("Unsupported" if reason else "Valid") and row["reason"] == reason, name)
        if name == KEY:
            continue
        numeric = name in ("named/named", "omit/named", "named/integer-first")
        if not reason:
            number = "Integer/7" if numeric else "String/007"
            check(row["values"] == ["String/007", number, "Integer/7", "String/abc", "String/007"], name)
        check(len(row["assessments"]) == 106, name)
        for case, actual in row["assessments"].items():
            invalid = case in ("foreign", "unknown") or "-0-" in case or "-6-" in case
            if numeric:
                invalid |= (case in ("empty-number", "decimal") or case.startswith("position-") or
                            case.startswith("number-") and case.endswith("-abc"))
            expected = None if reason else ("Invalid" if invalid else "Valid")
            check(actual == expected, (name, case, actual))
    counts = Counter(v for row in report[1:] for v in row["assessments"].values())
    check(counts == {"Valid": 414, "Invalid": 222, None: 848}, "control totals")


def typed_reads(trials, work):
    folder = work / "typed"
    folder.mkdir()
    shutil.copyfile(work / "Trace.csproj", folder / "Reads.csproj")
    shutil.copyfile(HERE / "Reads.cs", folder / "Reads.cs")
    for binary in work.glob("Bosak.*.dll"):
        shutil.copyfile(binary, folder / binary.name)
    subprocess.run(["dotnet", "build", "Reads.csproj", "-c", "Release", "--verbosity", "quiet"],
                   cwd=folder, check=True, timeout=120)
    host = folder / "bin/Release/net10.0"
    for binary in work.glob("Bosak.*.dll"):
        check(digest(binary) == digest(host / binary.name), "typed assembly mismatch")
    (folder / "input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", str(host / "Reads.dll"), "input.json", "values.json"],
                   cwd=folder, check=True, timeout=120)
    return read(folder / "values.json")


def run(payload, library, work):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    receipt = read(HERE.parent / "single-floating-alternative/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 105, "Invalid": 67, None: 24}, "inventory")
    selected = [g for g in groups if g["id"] == KEY]
    source, = selected
    trials = list(controls(source))
    (work / "controls.json").write_text(json.dumps(trials), encoding="utf-8")
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 14 and len(results) == 1484, "control inventory")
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
    admitted = {r["id"] for r in report if r["outcome"] == "Valid"}
    typed = typed_reads([g for g in trials if g["id"] in admitted], work)
    check(typed.keys() == admitted, "typed inventory")
    for row in report:
        if row["id"] in typed:
            row["values"] = typed[row["id"]]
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
    print("Verified both sessions on 196 originals and 1,484 controls, plus 15 compilation traces and 30 typed values.")
