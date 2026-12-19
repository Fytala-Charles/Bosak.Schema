"""Compare named model groups with isolated inline controls on the PR 225 binary."""
import argparse
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
from xml.dom import minidom

HERE = Path(__file__).resolve().parent
XS = "http://www.w3.org/2001/XMLSchema"
ALL = {"particlesEa009", "particlesEa016"}
CHOICE = {"particlesEc016", "particlesEc033"}
NESTED = "particles00203m1"
CHILDREN = {
    "forward": ("<x:a1/><x:a2/>", "valid"),
    "reverse": ("<x:a2/><x:a1/>", "valid"),
    "empty": ("", "invalid"),
    "missing-first": ("<x:a2/>", "invalid"),
    "duplicate": ("<x:a1/><x:a1/><x:a2/>", "invalid"),
    "unknown": ("<x:a1/><x:a2/><x:other/>", "invalid"),
}


def check(condition, message):
    if not condition:
        raise ValueError(message)


def transform(xml, mode):
    if mode == "original":
        return xml
    with minidom.parseString(xml) as doc:
        definition, reference = doc.getElementsByTagNameNS(XS, "group")
        check(reference.getAttribute("ref").split(":")[-1] == definition.getAttribute("name"), "group name")
        particle, = [n for n in definition.childNodes if n.nodeType == n.ELEMENT_NODE]
        if mode.endswith("typed"):
            members = particle.getElementsByTagNameNS(XS, "element")
            check(len(members) == 2 and all(not n.hasAttribute("type") for n in members), "typed members")
            for member in members:
                member.setAttribute("type", "xsd:string")
        if mode != "typed":
            inline = particle.cloneNode(True)
            if not mode.startswith("single"):
                for key in ("minOccurs", "maxOccurs"):
                    if reference.hasAttribute(key):
                        inline.setAttribute(key, reference.getAttribute(key))
            reference.parentNode.replaceChild(inline, reference)
            if mode != "unused":
                definition.parentNode.removeChild(definition)
        return doc.toxml()


def variants(request):
    for group in request:
        name = group["id"].split("/")[-1]
        if name not in ALL | CHOICE | {NESTED}:
            continue
        modes = ["original", "inline"]
        if name != NESTED:
            modes += ["typed", "inline-typed"]
            modes += ["unused"] if name in ALL else ["single", "single-typed"]
        for mode in modes:
            trial = deepcopy(group)
            trial["id"] = mode + "/" + group["id"]
            uri = trial["rootUri"]
            trial["documents"][uri] = transform(trial["documents"][uri], mode)
            if mode.startswith("single") and name == "particlesEc033":
                trial["cases"][0]["expected"] = "invalid"
            if mode == "inline" and name in ALL:
                original, = group["cases"]
                for key, (content, expected) in CHILDREN.items():
                    xml = f'<x:doc xmlns:x="http://xsdtesting">{content}</x:doc>'
                    trial["cases"].append(dict(original, id=original["id"] + "/" + key,
                                               instance=xml, expected=expected))
            yield trial


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 38, "case inventory")
    for (group, case), row in zip(cases, rows, strict=True):
        mode, _, name = group.split("/")
        admitted = (name in ALL and mode in ("inline", "inline-typed") or
                    name in CHOICE and mode.startswith("single"))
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
    receipt = json.loads((HERE.parent / "local-implicit-string-attribute/package-replay.json").read_bytes())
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
    print("Verified 196 original results and 38 model group observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
