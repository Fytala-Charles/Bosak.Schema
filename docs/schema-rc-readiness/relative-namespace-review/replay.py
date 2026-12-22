"""Isolate relative namespace names in four imported schema sets."""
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
NAMES = {
    "MS-Particles2006-07-15/particlesZ003": ("importedXSD",),
    "Notation/targetns00101m2": ("targetNS", "tck_test"),
    "anyAttribute/s3_10_6ii02": ("a", "b", "c"),
    "MS-Element2006-07-15/elemZ009": ("main", "a", "b"),
}


def rename(xml, mapping):
    # Rewrite namespace positions only. Preserve local names, QNames and catalog locations.
    def replace(match):
        attr, value = match.groups()
        tokens = value.split(" ")
        step = 2 if attr == "xsi:schemaLocation" else 1
        tokens[::step] = [mapping.get(token, token) for token in tokens[::step]]
        return f'{attr}="{" ".join(tokens)}"'

    return re.sub(r'\b(xmlns(?::\w+)?|targetNamespace|namespace|notNamespace|xsi:schemaLocation)="([^"]*)"',
                  replace, xml)


def particle_controls(source, trial, namespace, label):
    root = source["rootUri"]
    library, = set(source["documents"]) - {root}
    xml = trial["documents"][root]
    particle, = re.findall(r'<xsd:element ref="imp:foo"[^>]*/>', xml)
    wildcard = f'<xsd:any namespace="##local {namespace}" maxOccurs="10"/>'
    for owner, child in (("named", particle), ("inline", particle),
                         ("single", wildcard.replace(' maxOccurs="10"', '')), ("wildcard", wildcard)):
        schema = xml
        if owner != "named":
            replacement = (f'<xsd:element name="doc"><xsd:complexType><xsd:sequence>{child}'
                           '</xsd:sequence></xsd:complexType></xsd:element>')
            schema, count = re.subn(r'<xsd:complexType name="B">.*?<xsd:element name="doc"[^>]*/>',
                                    replacement, xml, flags=re.S)
            check(count == 1, "particle owner")
        for kind in ("implicit", "string"):
            probe = deepcopy(trial)
            probe["documents"][root] = schema
            if kind == "string":
                probe["documents"][library] = probe["documents"][library].replace(
                    'name="foo"', 'name="foo" type="xsd:string"')
            probe["id"] = source["id"] + f"/{label}/{owner}/{kind}"
            for case, content in (("missing", ""), ("text", "<p:foo>v</p:foo>"),
                                  ("nested", "<p:foo><child/></p:foo>"), ("local", "<foo/>"),
                                  ("undeclared", "<p:bar/>"), ("wrong", "<d:foo/>"),
                                  ("twice", "<p:foo/><p:foo/>")):
                instance = f'<d:doc xmlns:d="http://xsdtesting" xmlns:p="{namespace}">{content}</d:doc>'
                probe["cases"].append(dict(id=case, instance=instance, expected="probe"))
            yield probe


def controls(source):
    names = NAMES[source["id"]]
    for mask in range(1 << len(names)):
        chosen = [name for i, name in enumerate(names) if mask & (1 << i)]
        for prefix in (["urn:review:", "https://example.test/"] if len(chosen) == len(names) else ["urn:review:"]):
            mapping = {name: prefix + name for name in chosen}
            trial = deepcopy(source)
            label = "https" if prefix.startswith("https") else "+".join(chosen) or "original"
            trial.update(id=source["id"] + "/" + label, original=False)
            trial["documents"] = {uri: rename(xml, mapping) for uri, xml in source["documents"].items()}
            original = source["cases"][0]["instance"]
            xml = rename(original, mapping)
            reverse = {v: k for k, v in mapping.items()}
            check(rename(xml, reverse) == original, "instance rewrite")
            check({uri: rename(doc, reverse) for uri, doc in trial["documents"].items()} ==
                  source["documents"], "schema rewrite")
            trial["cases"] = [dict(id="fixture", instance=xml, expected="probe")]
            if names == ("importedXSD",) and label != "https":
                yield from particle_controls(source, trial, mapping.get(names[0], names[0]), label)
            else:
                yield trial


def validate(report):
    namespace = "Only absolute namespace URIs without whitespace are admitted."
    component = "Foreign component is outside the closed import profile."
    for row in report:
        name = row["id"]
        key = next(k for k in NAMES if name == k or name.startswith(k + "/"))
        label, *shape = name[len(key) + 1:].split("/")
        values = row.get("assessments", {})
        if label == "importedXSD" and shape[0] in {"single", "wildcard"}:
            check(row["outcome"] == "Valid", name)
            check(values == {
                "fixture": "Valid", "text": "Valid", "missing": "Invalid", "local": "Invalid",
                "undeclared": "Invalid", "wrong": "Invalid",
                "nested": "Unsupported" if shape[1] == "implicit" else "Invalid",
                "twice": "Valid" if shape[0] == "wildcard" else "Invalid",
            }, name)
            continue
        imports = NAMES[key][1:] or NAMES[key]
        absolute = label == "https" or set(imports) <= set(label.split("+"))
        check(row["outcome"] == "Unsupported" and row["phase"] == "assembly", name)
        check(row["reason"] == (component if absolute else namespace), name)
        check(all(value is None for value in values.values()), name)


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
    selected = [g for g in groups if g["id"] in NAMES]
    check(len(selected) == 4 and all(len(g["cases"]) == 1 for g in selected), "fixture inventory")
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
    check(len(trials) == 40 and len(results) == 152, "control inventory")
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
    print("Verified both sessions on 196 originals, 152 controls and 44 compilation traces.")
