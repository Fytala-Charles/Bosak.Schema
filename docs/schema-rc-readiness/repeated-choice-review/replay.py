"""Separate named group resolution, choice repetition and branch repetition after PR 226."""
import argparse
from copy import deepcopy
import hashlib
from itertools import product
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile
from xml.dom import minidom

HERE = Path(__file__).resolve().parent
review = runpy.run_path(str(HERE.parent / "model-group-review/replay.py"))
XS, check = review["XS"], review["check"]
BOUNDS = {"particlesEc016": (1, 2), "particlesEc033": (2, 4)}
MODES = ("original", "inline", "named-single", "single", "branch")
PREFIX = "MS-Particles2006-07-15/"


def transform(xml, mode, bounds):
    check(mode in MODES, "mode")
    with minidom.parseString(xml) as doc:
        definition, use = doc.getElementsByTagNameNS(XS, "group")
        check(definition.getAttribute("name") == "G" and use.getAttribute("ref") == "x:G", "reference")
        check((int(use.getAttribute("minOccurs") or 1), int(use.getAttribute("maxOccurs"))) == bounds,
              "reference bounds")
        if mode == "named-single":
            for key in ("minOccurs", "maxOccurs"):
                if use.hasAttribute(key):
                    use.removeAttribute(key)
            return doc.toxml()
    if mode != "branch":
        return review["transform"](xml, mode)
    with minidom.parseString(review["transform"](xml, "single")) as doc:
        choice, = doc.getElementsByTagNameNS(XS, "choice")
        children = choice.getElementsByTagNameNS(XS, "element")
        check([n.getAttribute("name") for n in children] == ["a", "b"], "members")
        for child in children:
            child.setAttribute("maxOccurs", str(bounds[1]))
        return doc.toxml()


def accepts(word, mode, bounds):
    low, high = bounds
    if mode in ("single", "named-single"):
        return len(word) == 1
    if mode == "branch":
        return 1 <= len(word) <= high and len(set(word)) == 1
    return low <= len(word) <= high


def variants(request):
    for group in request:
        name = group["id"].split("/")[-1]
        if group["id"] != PREFIX + name or name not in BOUNDS:
            continue
        bounds = BOUNDS[name]
        original, = group["cases"]
        with minidom.parseString(original["instance"]) as doc:
            word = "".join(n.localName for n in doc.documentElement.childNodes if n.nodeType == n.ELEMENT_NODE)
        check(word == ("a" if name == "particlesEc016" else "aba"), "original order")
        for mode in MODES:
            trial = deepcopy(group)
            trial["id"] = mode + "/" + group["id"]
            uri = trial["rootUri"]
            trial["documents"][uri] = transform(group["documents"][uri], mode, bounds)
            trial["cases"][0]["expected"] = "valid" if accepts(word, mode, bounds) else "invalid"

            def add(label, content, valid):
                xml = f'<x:doc xmlns:x="http://xsdtesting">{content}</x:doc>'
                trial["cases"].append(dict(original, id=original["id"] + "/" + label,
                                           instance=xml, expected="valid" if valid else "invalid"))

            for length in range(bounds[1] + 2):
                for sequence in product("ab", repeat=length):
                    add("".join(sequence) or "empty", "".join(f"<x:{c}/>" for c in sequence),
                        accepts(sequence, mode, bounds))
            add("unknown", "<x:c/>" * bounds[0], False)
            add("unqualified", "<a/>" * bounds[0], False)
            add("alias", '<p:a xmlns:p="http://xsdtesting"/>' * bounds[0],
                accepts("a" * bounds[0], mode, bounds))
            yield trial


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 430, "case inventory")
    check(len({(g, c["id"]) for g, c in cases}) == len(cases), "duplicate case")
    for (group, case), row in zip(cases, rows, strict=True):
        admitted = group.split("/")[0] in ("single", "branch")
        check("error" not in row and row["id"] == group and row["caseId"] == case["id"]
              and row["expected"] == case["expected"], "case identity")
        for session in ("scalar", "node"):
            check(row[session + "Compile"] == ("Valid" if admitted else "Unsupported") and
                  row[session + "Assessment"] == (case["expected"].capitalize() if admitted else None),
                  f"{group} {case['id']} {session} {row}")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(payload, library, work):
    pin = json.loads((HERE.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]
    receipt = json.loads((HERE.parent / "named-all-group/package-replay.json").read_bytes())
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
    print("Verified 196 original results and 430 choice observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
