"""Isolate imported integer attributes and wildcard exclusions in s3_10_6ii02."""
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
KEY = "anyAttribute/s3_10_6ii02"
rename = runpy.run_path(str(HERE.parent / "relative-namespace-review/replay.py"))["rename"]
BOTH = 'notNamespace="b a" notQName="c:a"'
RULES = {
    "both": BOTH,
    "namespace": 'notNamespace="b a"',
    "name": 'notQName="c:a"',
    "open": "",
    "foreign": 'notNamespace="b" notQName="c:a"',
    "target": 'notNamespace="a" notQName="c:a"',
    "positive": 'namespace="c" notQName="c:a"',
}


def instances(source, mapping):
    yield dict(id="fixture", instance=rename(source["cases"][0]["instance"], mapping), expected="probe")
    for case, attrs in (
        ("empty", ""), ("local", 'd="1"'), ("target", 'a:d="1"'), ("foreign", 'b:a="1"'),
        ("excluded", 'c:a="1"'), ("allowed", 'c:b="+007"'), ("alias", 'q:b="-02"'),
        ("alias-excluded", 'q:a="1"'), ("unknown", 'c:d="1"'), ("case", 'c:B="1"'),
        ("bad", 'c:b="1.5"'), ("text", 'c:b="abc"'), ("negative", 'c:b="-12"'),
        ("pair", 'c:b="1" c:a="1"'), ("reverse", 'c:a="1" c:b="1"'),
        ("cross", 'b:a="1" c:b="1"'), ("all", 'a:d="1" b:a="1" c:a="1" c:b="1"'),
        ("other", 'x:b="1"'), ("wrong-root", None),
    ):
        tag = "x:root" if attrs is None else "a:root"
        xml = f'<{tag} xmlns:a="a" xmlns:b="b" xmlns:c="c" xmlns:q="c" xmlns:x="urn:other" {attrs or ""}/>'
        yield dict(id=case, instance=rename(xml, mapping), expected="probe")


def controls(source):
    root = source["rootUri"]
    for mode, mapping in (("relative", {}), ("absolute", {n: "urn:review:" + n for n in "abc"})):
        cases = list(instances(source, mapping))
        for owner in ("named", "inline"):
            for rule, text in RULES.items():
                group = deepcopy(source)
                group.update(id=f"{mode}/{owner}/{rule}", cases=cases, original=False)
                docs = group["documents"]
                xml = docs[root]
                check(xml.count(BOTH) == 1, "wildcard source")
                xml = xml.replace(BOTH, text)
                if owner == "inline":
                    body, = re.findall(r'<complexType name="t">(.*?)</complexType>', xml, re.S)
                    xml = xml.replace(f'<complexType name="t">{body}</complexType>', "")
                    xml = xml.replace('<element name="root" type="a:t"/>',
                                      f'<element name="root"><complexType>{body}</complexType></element>')
                docs[root] = xml
                group["documents"] = {uri: rename(doc, mapping) for uri, doc in docs.items()}
                yield group
                if rule != "both":
                    continue
                if mode == "relative" and owner == "inline":
                    for subset in ("a", "b", "c", "ab", "ac", "bc"):
                        partial = {n: "urn:review:" + n for n in subset}
                        probe = deepcopy(group)
                        probe.update(id="partial/" + subset, cases=list(instances(source, partial)))
                        probe["documents"] = {uri: rename(doc, partial) for uri, doc in docs.items()}
                        yield probe
                if mode != "absolute":
                    continue
                standalone = deepcopy(group)
                entry, count = re.subn(r"<import [^>]*/>", "", group["documents"][root])
                check(count == 2, "import inventory")
                standalone.update(id="standalone/" + owner, documents={root: entry})
                yield standalone
                if owner != "inline":
                    continue
                for change in ("missing-b", "missing-c", "namespace", "string", "duplicate", "reverse"):
                    probe = deepcopy(group)
                    probe["id"] = "catalog/" + change
                    files = probe["documents"]
                    library, = [uri for uri in files if uri.endswith("ii02c.xsd")]
                    if change.startswith("missing"):
                        del files[next(uri for uri in files if uri.endswith("ii02" + change[-1] + ".xsd"))]
                    elif change == "namespace":
                        files[library] = files[library].replace("urn:review:c", "urn:review:C")
                    elif change == "string":
                        files[library] = files[library].replace('type="integer"', 'type="string"')
                    elif change == "duplicate":
                        files[library] = files[library].replace('name="a"', 'name="b"')
                    else:
                        first, second = re.findall(r"<import [^>]*/>", files[root])
                        files[root] = files[root].replace(first + "\n" + second, second + "\n" + first)
                    yield probe


def validate(report):
    failures = {
        "catalog/missing-b": ("Unsupported", "assembly", "Attribute import is absent from the closed catalog."),
        "catalog/missing-c": ("Unsupported", "assembly", "Attribute import is absent from the closed catalog."),
        "catalog/namespace": ("Invalid", "assembly", "Catalog source targetNamespace differs from its reference."),
        "catalog/string": ("Unsupported", "assembly", "Imported attributes require a direct integer type."),
        "catalog/duplicate": ("Invalid", "compilation", "Duplicate global attribute declaration."),
    }
    for row in report:
        name = row["id"]
        rule = name.split("/")[-1]
        refusal = failures.get(name)
        if name == KEY or name.startswith("relative/named/"):
            refusal = ("Unsupported", "assembly", "Only absolute namespace URIs without whitespace are admitted.")
        elif name.startswith("absolute/named/"):
            refusal = ("Unsupported", "assembly", "Foreign component is outside the closed import profile.")
        elif (name.startswith("relative/inline/") and rule in {"both", "namespace", "foreign", "positive"}
              or name.startswith("partial/") and "b" not in rule):
            refusal = ("Unsupported", "compilation", "Namespace token is outside the bounded wildcard profile.")
        cases = row.get("assessments", {})
        check(len(cases) == (0 if name == KEY else 20), name)
        if refusal:
            check((row["outcome"], row["phase"], row["reason"]) == refusal, name)
            check(all(v is None for v in cases.values()), name)
            continue
        check(row["outcome"] == "Valid", name)
        accepted = {"empty", "allowed", "alias", "negative"}
        if rule in {"open", "name", "foreign"}:
            accepted.add("target")
        if rule in {"open", "name", "target"}:
            accepted.update({"foreign", "cross"})
        if rule in {"open", "namespace"}:
            accepted.update({"excluded", "alias-excluded", "pair", "reverse"})
        if rule == "open":
            accepted.add("all")
        if name.startswith("standalone/"):
            accepted = {"empty"}
        else:
            check(row["values"] == ["allowed/Integer/7", "alias/Integer/-2", "negative/Integer/-12"], name)
        check({k for k, v in cases.items() if v == "Valid"} == accepted, name)
        check(set(cases.values()) == {"Valid", "Invalid"}, name)
    check(sum(len(r.get("values", [])) for r in report) == 42, "typed reads")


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
    receipt = read(HERE.parent / "imported-singleton-element/package-replay.json")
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
    check(Counter(r["scalarAssessment"] for r in rows) == {"Valid": 108, "Invalid": 68, None: 20}, "inventory")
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
    check(len(trials) == 42 and len(results) == 840, "control inventory")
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
    admitted = {r["id"] for r in report if r["outcome"] == "Valid" and not r["id"].startswith("standalone/")}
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
    print("Verified both sessions on 196 originals, 840 controls, 42 typed reads and 43 compilation traces.")
