"""Reproduce the original public output, then trace selected first refusal messages."""
import argparse
import csv
import io
from collections import Counter
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
import xml.etree.ElementTree as ET
import zipfile

HERE = Path(__file__).resolve().parent
AUDIT = HERE.parent / "audit-97"
ROOT = HERE.parents[2]
BASE = "322348aba2eccf76d3c3a2c588e9e9ba8e30396f"


def read(p):
    return json.loads(p.read_bytes())


def check(ok, label):
    if not ok:
        raise ValueError(label)


PIN = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]["runs"]["audit196"]
REASONS = read(AUDIT / "REFUSALS.json")
CASES = read(AUDIT / "CASES.json")["rows"]
TRACE = {
    "NativeDecimalSchema": {
        "Unsupported schema attribute.": ('element.Name.LocalName + "/@" + refused?.Name.ToString()', 1),
        "Malformed type QName.": ('element.Name.LocalName + ":" + token + ":type=" + (element.Attribute("type") is null ? "absent" : "present") + ":name=" + (string?)element.Attribute("name")', 2),
        "Only absolute namespace URIs without whitespace are admitted.": ("value", 1),
        "Invalid decimal lexical form.": ("lexical", 1),
    },
    "NativeNestedSchema": {
        "Identity constraint path must name a prefixed child.": ('host.Name.LocalName + ":" + path', 2),
    },
    "NativeRootStringIdentity": {
        "Expected one identity-constraint name step.": ('host.Name.LocalName + ":" + token', 1),
    },
}


def trace(work):
    for name, changes in TRACE.items():
        p = work / "src/Bosak.Schema/Assessment" / (name + ".cs")
        s = p.read_text(encoding="utf-8-sig")
        hist = list(re.finditer(r"// +\| Charles Korthout +\| 0\.(\d+) +\|.*", s))[-1]
        version = "0." + str(int(hist[1]) + 1)
        row = f"//                      | Charles Korthout | {version:<5} | 17-12-2026     | "
        row += "Identify refusal context in a temporary audit export.".ljust(88) + " |"
        s = s[:hist.end()] + "\n" + row + s[hist.end():]
        for msg, (expr, count) in changes.items():
            literal = '"' + msg + '"'
            check(s.count(literal) == count, msg)
            s = s.replace(literal, literal + ' + " | " + ' + expr)
        p.write_text(s, encoding="utf-8")


def replay(request, work):
    sha = hashlib.sha256(request.read_bytes()).hexdigest()
    check(sha == PIN["inputSha256"] == read(AUDIT / "FREEZE.json")["request"], "Request identity")
    subprocess.run(["git", "archive", "--format=zip", "-o", str(work / "base.zip"), BASE,
                    "--", "src", "Directory.Build.props", "global.json", "LICENSE.md", "NOTICE",
                    ".editorconfig"], cwd=ROOT, check=True)
    with zipfile.ZipFile(work / "base.zip") as archive:
        archive.extractall(work)
    project = work / HERE.relative_to(ROOT)
    project.mkdir(parents=True)
    for name in ("Review.csproj", "Program.cs"):
        shutil.copyfile(HERE / name, project / name)
    outputs = []
    for mode in ("original", "details"):
        if mode == "details":
            trace(work)
        public = work / (mode + "-public.json")
        reasons = work / (mode + "-reasons.json")
        subprocess.run(["dotnet", "run", "--project", str(project / "Review.csproj"), "-c", "Release",
                        "-p:MinVerSkip=true", "--", str(request), str(public), str(reasons)],
                       cwd=work, check=True, timeout=180)
        check(hashlib.sha256(public.read_bytes()).hexdigest() == PIN["outputSha256"], mode + " public drift")
        outputs.append(read(reasons))
    details = {}
    for orig, extra in zip(*outputs, strict=True):
        message, _, value = extra["message"].partition(" | ")
        check(dict(extra, message=message) == orig, "Diagnostic changed")
        check(orig["id"] not in details, "Duplicate group")
        details[orig["id"]] = dict(orig, detail=value)
    # Reconcile empty QName tokens with the original declarations before any projection.
    groups = {g["id"]: g["documents"] for g in read(request)}
    for group, row in details.items():
        if row["message"] != "Malformed type QName.":
            continue
        prefix = "attribute::type=absent:name="
        check(row["detail"].startswith(prefix), "Unexpected QName source")
        name = row["detail"][len(prefix):]
        attrs = [a for xml in groups[group].values()
                 for a in ET.fromstring(xml).iter("{http://www.w3.org/2001/XMLSchema}attribute")
                 if a.get("name") == name and a.get("type") is None]
        check(attrs and all(len(a) == 0 for a in attrs), "Original attribute shape")
    return details

FAMILIES = {
    "Unsupported schema attribute.": "Schema attributes",
    "Identity constraint path must name a prefixed child.": "Identity paths",
    "Only absolute namespace URIs without whitespace are admitted.": "Namespace URI policy",
    "Malformed type QName.": "Attribute type resolution",
    "Only element and group sequence members are admitted.": "Particles and occurrences",
    "Only nonempty sequence model groups are admitted.": "Particles and occurrences",
    "Element reference occurrence outside the sequence profile.": "Particles and occurrences",
    "Attribute-group redefine requires a self-reference and one added group reference.": "Catalog composition",
    "Unexpected schema child structure.": "Declaration structure",
    "Integer extension attributes are outside the profile.": "Derivation and facets",
    "Mixed content requires a supported sequence.": "Mixed content and alternatives",
    "Empty-owner attributes with structural assertions are excluded.": "Assertions and version conditions",
    "Version availability or extension condition outside this bounded profile.": "Assertions and version conditions",
    "Sequence restriction supports only local string particles with maximum one.": "Derivation and facets",
    "Expected a finite local mixed alternative table.": "Mixed content and alternatives",
    "Expected one identity-constraint name step.": "Identity paths",
    "Nonempty redefine requires one directive in the entry or middle integer schema.": "Catalog composition",
    "Redefine requires a bare restriction whose base names the original type.": "Catalog composition",
    "Chameleon types require a named scalar restriction base.": "Catalog composition",
    "Foreign component is outside the closed import profile.": "Catalog composition",
    "Namespace token is outside the bounded wildcard profile.": "Wildcards",
    "All requires direct scalar element members.": "Particles and occurrences",
    "Outer choice occurrence is outside the first phase.": "Particles and occurrences",
    "Invalid decimal lexical form.": "Assertions and version conditions",
    "Occurrence is not a bounded integer.": "Particles and occurrences",
    "Restriction facet is outside the profile.": "Derivation and facets",
    "Annotation parent is outside the profile.": "Declaration structure",
    "Expected the declared mixed type as default.": "Mixed content and alternatives",
    "Mixed lax content requires an optional wildcard and at most two attributes.": "Mixed content and alternatives",
    "Product extension requires a bare element-only sequence.": "Derivation and facets",
    "Inline and named types cannot coexist.": "Declaration structure",
    "Recursive complex types are outside the profile.": "Recursive types",
    "AnyType sequence restriction requires the admitted bounded qualified base.": "Derivation and facets",
    "No-namespace imports are outside this profile.": "Catalog composition",
    "Optional element wildcard requires an inline global owner.": "Wildcards",
    "Only direct admitted decimal simple-content bases are supported.": "Derivation and facets",
    "Identity-containing value constraints await separate adoption.": "Identity value constraints",
    "Only admitted anonymous scalar choice alternatives are supported.": "Particles and occurrences",
    "All member occurrence is outside the first phase.": "Particles and occurrences",
    "The substitution head must have an admitted simple type.": "Declaration structure",
}


def classify(details):
    check(set(FAMILIES) == set(REASONS["reasons"]), "Unclassified reason")
    output = io.StringIO()
    writer = csv.writer(output, lineterminator="\n")
    writer.writerow(["case", "category", "expected", "stage", "code", "family", "message", "trace"])
    messages, stages, counts = Counter(), Counter(), Counter()
    groups, expected, seen = set(), Counter(), set()
    for case, category, verdict, _, outcome in CASES:
        check(case not in seen, "Duplicate case")
        seen.add(case)
        group = case.rsplit("/", 1)[0]
        if outcome != "unsupported":
            check(group not in details and outcome == "match", case)
            continue
        check(group in details, "Missing group " + group)
        row = details[group]
        check(row["id"] == group, "Group identity")
        groups.add(group)
        message = row["message"]
        family = FAMILIES[message]
        trace_value = row["detail"]
        check(bool(trace_value) == any(message in changes for changes in TRACE.values()), case)
        if family == "Schema attributes":
            if trace_value.startswith("sequence/@"):
                family = "Particles and occurrences"
            elif trace_value == "any/@namespace":
                family = "Wildcards"
        writer.writerow([case, category, verdict, row["stage"], row["reason"], family, message, trace_value])
        counts[family, row["stage"], verdict] += 1
        stages[row["stage"]] += 1
        expected[verdict] += 1
        messages[message] += 1
    check(len(seen) == 196 and groups == set(details) and len(groups) == 117, "Inventory")
    check(stages == {"assembly": 50, "compile": 81} and messages == REASONS["reasons"], "Reasons")
    check(expected == {"valid": 81, "invalid": 50}, "Expectations")
    for f in sorted(set(k[0] for k in counts)):
        print(f, *[sum(n for (family, stage, v), n in counts.items() if family == f and label in (stage, v))
                   for label in ("assembly", "compile", "valid", "invalid")])
    return output.getvalue()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--request", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    if args.save and (not args.request or args.save.exists()):
        parser.error("Use --request and a new output file")
    if args.request:
        with tempfile.TemporaryDirectory() as tmp:
            details = replay(args.request.resolve(), Path(tmp))
        text = classify(details)
        if args.save:
            with args.save.open("x", encoding="utf-8", newline="") as stream:
                stream.write(text)
        else:
            check(text == (HERE / "cases.csv").read_text(encoding="utf-8"), "Changed replay")
    else:
        text = (HERE / "cases.csv").read_text(encoding="utf-8")
        check(hashlib.sha256(text.encode()).hexdigest() in (HERE / "README.md").read_text(encoding="utf-8"),
              "Retained table hash")
        details = {}
        for row in csv.DictReader(io.StringIO(text)):
            group = row["case"].rsplit("/", 1)[0]
            details[group] = dict(id=group, message=row["message"], reason=row["code"],
                                  stage=row["stage"], detail=row["trace"])
        check(classify(details) == text, "Mapping drift")
