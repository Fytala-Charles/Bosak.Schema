"""Isolate occurrence, recursion and assertion failures without changing the audit."""
import argparse
from copy import deepcopy
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
from xml.etree import ElementTree as ET

HERE = Path(__file__).resolve().parent
prior = runpy.run_path(str(HERE.parent / "ordered-attribute-suffixes/verify.py"))
read, check, digest = (prior[k] for k in ("read", "check", "digest"))
tools = runpy.run_path(str(HERE.parent / "remaining-42-review/replay.py"))
XS = "{http://www.w3.org/2001/XMLSchema}"
ET.register_namespace("xs", XS[1:-1])


def variants(source):
    uri = source["rootUri"]
    for limit in ("unbounded", "1"):
        for expression in ("absolute", "relative", "absent"):
            trial = deepcopy(source)
            trial.update(id=f"recursive/{limit}/{expression}", original=False)
            schema = ET.fromstring(source["documents"][uri])
            particles = schema.findall(".//" + XS + "sequence/" + XS + "element")
            check(len(particles) == 4, "unexpected particle inventory")
            for particle in particles:
                particle.set("maxOccurs", limit)
            owner, = [t for t in schema.findall(XS + "complexType") if t.find(XS + "assert") is not None]
            assertion = owner.find(XS + "assert")
            check(assertion.get("test") == "count(//@attr1) eq 1", "unexpected assertion")
            if expression == "relative":
                assertion.set("test", "count(.//@attr1) eq 1")
            if expression == "absent":
                owner.remove(assertion)
            if (limit, expression) != ("unbounded", "absolute"):
                trial["documents"][uri] = ET.tostring(schema, encoding="unicode")
            trial["cases"][0]["expected"] = "probe"
            yield trial

    for name, test in (("absolute", "count(//@attr1) eq 1"), ("relative", "count(.//@attr1) eq 1"),
                       ("absent", None)):
        trial = deepcopy(source)
        trial.update(id="finite/" + name, original=False, cases=[])
        assertion = f'<xs:assert test="{test}"/>' if test else ""
        trial["documents"][uri] = f"""<xs:schema xmlns:xs="http://www.w3.org/2001/XMLSchema">
          <xs:element name="ele2"><xs:complexType><xs:sequence>
            <xs:element name="ele1"><xs:complexType>
              <xs:attribute name="attr1" type="xs:string"/>
            </xs:complexType></xs:element>
          </xs:sequence>{assertion}</xs:complexType></xs:element>
        </xs:schema>"""
        for key, child in (("zero", "<ele1/>"), ("one", '<ele1 attr1="2"/>'), ("wrong", "<other/>")):
            trial["cases"].append(dict(id=key, expected="probe", instance=f"<ele2>{child}</ele2>"))
        yield trial


def review(payload, folder):
    pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]["binaries"]
    for name, expected in pin.items():
        check(digest(payload / name) == expected, name)
        shutil.copyfile(payload / name, folder / name)
    audit = payload / "audit196.input.json"
    check(digest(audit) == "0daca516b77c400357d9ce003457c30c96cf112ef5d0d973959d8373ce4696c6", "audit input")
    identity = prior["package_identity"](prior["helpers"]["ROOT"])
    check(identity["dependencies"] == read(HERE.parent / "ordered-attribute-suffixes/package-replay.json")["dependencies"],
          "dependency drift")
    shutil.copyfile(prior["helpers"]["ROOT"] / prior["DLL"], folder / "Bosak.Schema.dll")
    check(digest(folder / "Bosak.Schema.dll") == identity["dllSha256"], "library drift")
    source, = [g for g in read(audit) if g["id"] == "assertion/d4_3_15ii32"]
    check(source["cases"][0]["expected"] == "invalid", "unexpected catalog verdict")
    root = ET.fromstring(source["cases"][0]["instance"])
    owner, = root.iter("ele2")
    counts = [sum("attr1" in e.attrib for e in scope.iter()) for scope in (root, owner)]
    check(counts == [2, 1], "whole-document and relative subtree counts")
    trials = list(variants(source))
    (folder / "input.json").write_text(json.dumps(trials), encoding="utf-8")
    subprocess.run(["dotnet", "Compare.dll", "input.json", "output.json", "2026"],
                   cwd=folder, check=True, timeout=180)
    results = read(folder / "output.json")
    tools["verify"](trials, results)
    check(len(results) == 15, "inventory")
    host = folder / "trace"
    host.mkdir()
    for binary in folder.glob("Bosak.*.dll"):
        shutil.copyfile(binary, host / binary.name)
    traces = tools["trace"](trials, host)
    for trial, trace in zip(trials, traces, strict=True):
        records = [r for r in results if r["id"] == trial["id"]]
        check(trace["id"] == trial["id"] and all(r["scalarCompile"] == trace["outcome"] for r in records),
              "trace mismatch")
        trace["assessments"] = {r["caseId"]: r["scalarAssessment"] for r in records}
        if trial["id"] == "finite/absent":
            check(trace["outcome"] == "Valid" and trace["assessments"] ==
                  {"zero": "Valid", "one": "Valid", "wrong": "Invalid"}, "finite controls")
        else:
            check(trace["outcome"] == "Unsupported" and trace["phase"] == "compilation" and
                  all(v is None for v in trace["assessments"].values()), "unexpected assessment")
    return traces


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        report = review(args.payload.resolve(), Path(tmp))
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as out:
            json.dump(report, out, indent=2)
            out.write("\n")
    else:
        check(report == read(HERE / "review.json"), "recursive review drift")
    print("Verified 15 observations across nine schemas in both sessions.")
