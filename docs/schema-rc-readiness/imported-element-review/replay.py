"""Compare imported element references with same-schema declarations and strict wildcards."""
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
KEY = "MS-Particles2006-07-15/particlesZ003"
ENTRY = "http://xsdtesting"
previous = runpy.run_path(str(HERE.parent / "relative-namespace-review/replay.py"))


def controls(source):
    root = source["rootUri"]
    library, = set(source["documents"]) - {root}
    for base in previous["controls"](source):
        if base["id"].endswith("/https"):
            continue
        label, owner, kind = base["id"].split("/")[-3:]
        if owner == "wildcard":
            continue
        foreign = "importedXSD" if label == "original" else "urn:review:importedXSD"

        def trial(name, target, documents):
            group = deepcopy(base)
            group.update(id=name, documents=documents)
            xml = group["cases"][0]["instance"]
            group["cases"] = [dict(id="fixture", instance=xml, expected="probe")]
            for case, child in (
                ("empty", "<p:foo/>"), ("text", "<p:foo> 007 </p:foo>"),
                ("alias", f'<q:foo xmlns:q="{target}"> 007 </q:foo>'),
                ("default", f'<foo xmlns="{target}"> 007 </foo>'),
                ("nested", "<p:foo><child/></p:foo>"), ("attribute", '<p:foo attr="1"/>'),
                ("missing", ""), ("twice", "<p:foo/><p:foo/>"), ("local", "<foo/>"),
                ("wrong-name", "<p:bar/>"), ("wrong-case", "<p:Foo/>"),
                ("other", '<foo xmlns="urn:other"/>'), ("entry", "<d:foo/>"),
                ("foreign", f'<foo xmlns="{foreign}"/>'),
                ("namespace-case", f'<foo xmlns="{target.upper()}"/>'),
            ):
                instance = f'<d:doc xmlns:d="{ENTRY}" xmlns:p="{target}">{child}</d:doc>'
                group["cases"].append(dict(id=case, instance=instance, expected="probe"))
            return group

        docs = base["documents"]
        yield trial(f"{label}/{owner}/{kind}", foreign, docs)
        if label == "original":
            if owner == "named" and kind == "implicit":
                for change in ("missing", "location", "mismatch"):
                    updated = docs.copy()
                    if change == "missing":
                        del updated[library]
                    elif change == "location":
                        updated[root] = docs[root].replace("particlesZ003.imp", "absent.imp")
                    else:
                        updated[library] = docs[library].replace(foreign, "urn:other")
                    yield trial(f"relative/named/{change}", foreign, updated)
            continue
        if owner != "single":
            schema = re.sub(r'<xsd:import [^>]*/>', '', docs[root])
            item, = re.findall(r'<xsd:element name="foo"[^>]*/>', docs[library])
            ref, = re.findall(r'<xsd:element ref="imp:foo"[^>]*/>', schema)
            for form in ("reference", "declaration"):
                particle = '<xsd:element ref="x:foo"/>' if form == "reference" else item
                local = schema.replace(ref, particle)
                if form == "reference":
                    local = local.replace("</xsd:schema>", item + "</xsd:schema>")
                yield trial(f"{form}/{owner}/{kind}", ENTRY, {root: local})
                if form == "reference" and owner == "named" and kind == "implicit":
                    for change, replacement in (
                        ("undeclared", 'ref="x:bar"'),
                        ("shadow", 'ref="x:foo" xmlns:x="urn:other"'),
                        ("alias", f'ref="i:foo" xmlns:i="{ENTRY}"'),
                        ("unbound", 'ref="i:foo"'),
                    ):
                        yield trial(f"binding/named/{change}", ENTRY, {root: local.replace('ref="x:foo"', replacement)})
        if owner == "inline" or kind == "string":
            continue
        for change in ("missing", "location", "mismatch", "renamed", "duplicate", "extra"):
            updated = docs.copy()
            if change == "missing":
                del updated[library]
            elif change == "location":
                updated[root] = docs[root].replace("particlesZ003.imp", "absent.imp")
            elif change == "mismatch":
                updated[library] = docs[library].replace(foreign, "urn:other")
            elif change == "renamed":
                updated[library] = docs[library].replace('name="foo"', 'name="bar"')
            else:
                extra = '<xsd:element name="foo"/>' if change == "duplicate" else '<xsd:element name="bar"/>'
                updated[library] = docs[library].replace("</xsd:schema>", extra + "</xsd:schema>")
            yield trial(f"catalog/{owner}/{change}", foreign, updated)


def validate(report):
    check(report[0]["id"] == KEY and report[0]["expected"] == "valid", "fixture")
    for row in report:
        name = row["id"]
        values = row.get("assessments", {})
        if name == KEY:
            source, owner, kind = "original", "named", "implicit"
        else:
            source, owner, kind = name.split("/")
            check(len(values) == 16, name)
        outcome, phase, reason = "Unsupported", "assembly", None
        if source == "original" or name == "relative/named/mismatch":
            reason = "Only absolute namespace URIs without whitespace are admitted."
        elif source == "relative" or source == "binding" and kind in {"undeclared", "shadow"}:
            phase, reason = "compilation", "Unresolved closed global element."
        elif name == "binding/named/unbound":
            outcome, phase, reason = "Invalid", "compilation", "Unbound element reference prefix."
        elif source == "catalog" and kind in {"missing", "location"}:
            reason = ("Strict wildcard requires matching supplied libraries." if owner == "single"
                      else "Schema document is absent from the closed catalog.")
        elif source == "catalog" and kind == "mismatch":
            outcome, reason = "Invalid", "Catalog source targetNamespace differs from its reference."
        elif name == "catalog/single/duplicate":
            outcome, reason = "Invalid", "Duplicate imported global element."
        elif source in {"catalog", "importedXSD"} and owner != "single":
            reason = "Foreign component is outside the closed import profile."
        if reason:
            check((row["outcome"], row["phase"], row["reason"]) == (outcome, phase, reason), name)
            check(all(v is None for v in values.values()), name)
            continue

        check(row["outcome"] == "Valid", name)
        accepted = {"empty", "text", "alias", "default"}
        accepted.update({"fixture", "foreign"} if owner == "single" else {"entry"})
        unsupported = {"attribute"}
        if kind != "string":
            unsupported.add("nested")
        reads = [f"{case}/String/ 007 " for case in ("text", "alias", "default")]
        if kind == "extra":
            accepted.add("wrong-name")
        if kind == "renamed":
            accepted, unsupported, reads = {"wrong-name"}, set(), ["wrong-name/String/"]
        check(row["values"] == reads, name)
        check(accepted | unsupported <= values.keys(), name)
        for case, actual in values.items():
            expected = "Valid" if case in accepted else "Unsupported" if case in unsupported else "Invalid"
            check(actual == expected, f"{name}/{case}")
    check(sum(len(r.get("values", [])) for r in report) == 37, "typed reads")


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
    receipt = read(HERE.parent / "required-address-wildcards/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 107, "Invalid": 68, None: 21}, "inventory")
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
    results = compare("controls.json", "results.json")
    verify(trials, results)
    check(len(trials) == 39 and len(results) == 624, "control inventory")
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
    print("Verified both sessions on 196 originals, 624 controls, 37 typed reads and 40 compilation traces.")
