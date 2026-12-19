"""Isolate compilation boundaries in the two frozen particles00203m1 cases."""
import argparse
from copy import deepcopy
import hashlib
from itertools import product
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
from xml.dom import minidom

HERE = Path(__file__).resolve().parent
XS = "http://www.w3.org/2001/XMLSchema"
TARGET = "MGroup/particles00203m1"
CONTROLS = {
    "leap": ("<date>2000-02-29</date>", "valid"),
    "boolean": ("<marked>1</marked>", "valid"),
    "integer": ("<num>-2147483648</num>", "valid"),
    "empty": ("", "invalid"),
    "unknown": ("<other/>", "invalid"),
    "qualified": ("<test:num>1</test:num>", "invalid"),
    "duplicate": ("<num>1</num><num>2</num>", "invalid"),
    "pair": ("<date>2000-01-01</date><marked>0</marked>", "invalid"),
    "reverse": ("<num>1</num><marked>true</marked>", "invalid"),
    "bad-date": ("<date>2001-02-29</date>", "invalid"),
    "bad-boolean": ("<marked>yes</marked>", "invalid"),
    "overflow": ("<num>2147483648</num>", "invalid"),
}


def check(condition, message):
    if not condition:
        raise ValueError(message)


def transform(xml, inline, flat, absolute, strings):
    if not any((inline, flat, absolute, strings)):
        return xml
    with minidom.parseString(xml) as doc:
        definition, use = doc.getElementsByTagNameNS(XS, "group")
        check(definition.getAttribute("name") == use.getAttribute("ref") == "G1", "reference")
        outer, left, right = doc.getElementsByTagNameNS(XS, "choice")
        leaves = list(outer.getElementsByTagNameNS(XS, "element"))
        check([n.getAttribute("name") for n in leaves] == ["date", "marked", "num"], "member order")
        if strings:
            for leaf in leaves:
                leaf.setAttribute("type", "xsd:string")
        if flat:
            for leaf in leaves:
                outer.appendChild(leaf)
            for child in (left, right):
                outer.removeChild(child)
        if inline:
            use.parentNode.replaceChild(outer, use)
            definition.parentNode.removeChild(definition)
        if absolute:
            for name in ("targetNamespace", "xmlns"):
                doc.documentElement.setAttribute(name, "urn:particles")
        return doc.toxml()


def variants(request):
    original, = [g for g in request if g["id"] == TARGET]
    for inline, flat, absolute, strings in product((False, True), repeat=4):
        group = deepcopy(original)
        group["id"] = "/".join(("inline" if inline else "named", "flat" if flat else "nested",
                                 "absolute" if absolute else "relative", "strings" if strings else "typed"))
        uri = group["rootUri"]
        group["documents"][uri] = transform(group["documents"][uri], inline, flat, absolute, strings)
        for key, (content, expected) in CONTROLS.items():
            if strings and key in ("bad-date", "bad-boolean", "overflow"):
                expected = "valid"
            instance = f'<test:a xmlns:test="particles">{content}</test:a>'
            group["cases"].append(dict(group["cases"][0], id=TARGET + "/" + key,
                                       instance=instance, expected=expected))
        if absolute:
            for case in group["cases"]:
                case["instance"] = case["instance"].replace('xmlns:test="particles"', 'xmlns:test="urn:particles"').replace(
                    'xsi:schemaLocation="particles ', 'xsi:schemaLocation="urn:particles ')
        yield group


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 224, "case inventory")
    check(len({(g, c["id"]) for g, c in cases}) == len(cases), "duplicate case")
    for (group, case), row in zip(cases, rows, strict=True):
        admitted = group.startswith("inline/flat/")
        check("error" not in row and row["id"] == group and row["caseId"] == case["id"]
              and row["expected"] == case["expected"], "case identity")
        for session in ("scalar", "node"):
            check(row[session + "Compile"] == ("Valid" if admitted else "Unsupported") and
                  row[session + "Assessment"] == (case["expected"].capitalize() if admitted else None),
                  f"{group} {case['id']} {session}")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(payload, library, work):
    pin = json.loads((HERE.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]
    receipt = json.loads((HERE.parent / "repeated-named-choice/package-replay.json").read_bytes())
    request = payload / "audit196.input.json"
    check(digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, receipt["dllSha256"]
        shutil.copyfile(source, work / name)
        check(digest(work / name) == expected, name)

    def compare(source, output):
        subprocess.run(["dotnet", str(work / "Compare.dll"), str(source), str(output), "2026"],
                       cwd=work, check=True, timeout=180)

    compare(request, work / "audit.json")
    check(digest(work / "audit.json") == receipt["outputs"]["audit196"], "audit output")
    trials = list(variants(json.loads(request.read_bytes())))
    controls = work / "controls.json"
    controls.write_text(json.dumps(trials), encoding="utf-8")
    compare(controls, work / "results.json")
    verify(trials, json.loads((work / "results.json").read_bytes()))
    print("Verified 196 original results and 224 nested choice observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
