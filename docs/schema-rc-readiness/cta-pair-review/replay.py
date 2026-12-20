"""Isolate repeated decimal and switch-based conditional type assignment refusals."""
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
from xml.etree import ElementTree as ET

HERE = Path(__file__).resolve().parent
NUMERIC = "CTA/cta0002"
SWITCH = "CTA/cta0044"
NS = "http://cta0002/"
ORIGINAL = {NUMERIC: "repeat/decimal/enum/choose/", SWITCH: "wrapped/relative/prohibit/choose/"}


def check(condition, message):
    if not condition:
        raise ValueError(message)


def named(doc, tag, name):
    node, = [e for e in doc.getElementsByTagName("xs:" + tag) if e.getAttribute("name") == name]
    return node


def remove(node):
    node.parentNode.removeChild(node)


def variant(source, doc, prefix, probes):
    group = deepcopy(source)
    group["id"] = prefix + source["id"]
    if prefix != ORIGINAL[source["id"]]:
        group["original"] = False
        group["documents"][source["rootUri"]] = doc.toxml()
        for case in group["cases"]:
            case["expected"] = "probe"
    for label, xml in probes:
        group["cases"].append(dict(id=label, instance=xml, expected="probe", schemaExpected="valid"))
    return group


def numeric_probes(direct):
    for label, attrs, content in (
        ("absent", "", ""), ("zero", 'c:min="0"', ""), ("one", 'c:min="1"', ""),
        ("present", 'c:min="1"', "<e>2.5</e>"), ("two", 'c:min="2"', "<e>2</e>"),
        ("unqualified", 'min="1"', "<e>1</e>"), ("lexical", 'c:min="01"', ""),
        ("bad-number", "", "<e>1E2</e>"), ("repeat", "", "<e>1</e><e>2</e>"),
        ("wrong-child", "", "<x/>"),
    ):
        xml = f'<message xmlns="{NS}" xmlns:c="{NS}" {attrs}>{content}</message>'
        yield label, xml if direct else f'<messages xmlns="{NS}">{xml}</messages>'


def numeric(source):
    for wrapper, particle, attribute, selection in product(
            ("repeat", "bounded", "single", "direct"),
            ("decimal", "decimal-one", "string", "string-one"),
            ("enum", "integer"), ("choose", "unused", "required", "base")):
        doc = minidom.parseString(source["documents"][source["rootUri"]])
        message = named(doc, "element", "message")
        if wrapper == "direct":
            remove(named(doc, "element", "messages"))
        elif wrapper != "repeat":
            ref, = [n for n in doc.getElementsByTagName("xs:element") if n.hasAttribute("ref")]
            ref.setAttribute("maxOccurs", "3" if wrapper == "bounded" else "1")
        if selection != "choose":
            remove(message.getElementsByTagName("xs:alternative")[0])
        if selection == "required":
            message.setAttribute("type", "c2:treq")
        if selection == "base":
            remove(named(doc, "complexType", "treq"))
        for e in doc.getElementsByTagName("xs:element"):
            if e.getAttribute("name") == "e":
                e.setAttribute("type", "xs:" + particle.split("-")[0])
                if particle.endswith("-one"):
                    e.removeAttribute("maxOccurs")
        if attribute == "integer":
            minimum = named(doc, "attribute", "min")
            remove(minimum.getElementsByTagName("xs:simpleType")[0])
            minimum.setAttribute("type", "xs:integer")
        prefix = f"{wrapper}/{particle}/{attribute}/{selection}/"
        yield variant(source, doc, prefix, numeric_probes(wrapper == "direct"))


def switch_probes(direct, ns):
    for label, attrs, content in (
        ("true", 'switch="t"', "<t/>"), ("false", 'switch="f"', "<f/>"),
        ("true-r", 'switch="t" r="a"', "<t/>"), ("false-r", 'switch="f" r="a"', "<f/>"),
        ("wrong-t", 'switch="t"', "<f/>"), ("wrong-f", 'switch="f"', "<t/>"),
        ("empty", 'switch="t"', ""), ("fallback", 'switch="other" r="a"', "<t/><f/>"),
        ("absent", "", ""), ("order", "", "<f/><t/>"),
    ):
        xml = f'<a xmlns="{ns}" {attrs}>{content}</a>'
        yield label, xml if direct else f'<top xmlns="{ns}">{xml}</top>'


def switches(source):
    for wrapper, namespace, selection in product(
            ("wrapped", "direct"), ("relative", "no-default", "target", "absolute"),
            ("choose", "unused", "fixed-t", "fixed-f", "base")):
        for policy in (("allow",) if selection == "base" else ("prohibit", "allow")):
            doc = minidom.parseString(source["documents"][source["rootUri"]])
            root = doc.documentElement
            ns = "urn:abc" if namespace == "absolute" else "abc"
            if namespace == "no-default":
                root.removeAttribute("xpathDefaultNamespace")
            if namespace == "target":
                root.setAttribute("xpathDefaultNamespace", "##targetNamespace")
            if namespace == "absolute":
                for attr in ("xmlns", "targetNamespace", "xpathDefaultNamespace"):
                    root.setAttribute(attr, ns)
            if wrapper == "direct":
                remove(named(doc, "element", "top"))
            element = named(doc, "element", "a")
            if selection != "choose":
                for alternative in list(element.getElementsByTagName("xs:alternative")):
                    remove(alternative)
            for suffix in ("t", "f"):
                restriction = named(doc, "complexType", "aType_" + suffix)
                if selection == "base":
                    remove(restriction)
                elif suffix == "f" and policy == "allow":
                    attr = named(restriction, "attribute", "r")
                    attr.removeAttribute("use")
                    attr.setAttribute("type", "xs:string")
            if selection.startswith("fixed-"):
                element.setAttribute("type", "aType_" + selection[-1])
            prefix = f"{wrapper}/{namespace}/{policy}/{selection}/"
            yield variant(source, doc, prefix, switch_probes(wrapper == "direct", ns))


def reductions(source):
    numeric_case = source["id"] == NUMERIC
    doc = minidom.parseString(source["documents"][source["rootUri"]])
    if numeric_case:
        remove(named(doc, "element", "messages"))
        for e in doc.getElementsByTagName("xs:element"):
            if e.getAttribute("name") == "e":
                e.setAttribute("type", "xs:string")
                e.removeAttribute("maxOccurs")
        attr = named(doc, "attribute", "min")
        remove(attr.getElementsByTagName("xs:simpleType")[0])
        attr.setAttribute("type", "xs:integer")
        attr.setAttribute("form", "unqualified")
        selector = doc.getElementsByTagName("xs:alternative")[0]
        selector.setAttribute("test", "@min=1")
        name, element, child, ns = "min", "message", "e", NS
    else:
        remove(named(doc, "element", "top"))
        doc.documentElement.removeAttribute("xpathDefaultNamespace")
        for restriction in doc.getElementsByTagName("xs:restriction"):
            for attr in list(restriction.getElementsByTagName("xs:attribute")):
                remove(attr)
        selector, second = doc.getElementsByTagName("xs:alternative")
        remove(second)
        remove(named(doc, "complexType", "aType_f"))
        attr = named(doc, "attribute", "switch")
        name, element, child, ns = "switch", "a", "t", "abc"

    def probes():
        for label, value, content in (
            ("absent", None, ""), ("zero", "0", ""), ("one", "1", ""),
            ("false", "false", ""), ("true", "true", ""), ("bad", "x", ""),
            ("present", "true", f"<{child}/>"), ("optional", "false", f"<{child}/>"),
            ("duplicate", "true", f"<{child}/><{child}/>"), ("unknown", "true", "<other/>"),
        ):
            attribute = "" if value is None else f' {name}="{value}"'
            yield label, f'<{element} xmlns="{ns}"{attribute}>{content}</{element}>'

    if not numeric_case:
        yield variant(source, doc, "reduced/two-attributes/", probes())
        remove(named(doc, "attribute", "r"))
    else:
        yield variant(source, doc, "reduced/local-integer/", probes())
    attr.setAttribute("type", "xs:boolean")
    yield variant(source, doc, "reduced/comparison/", probes())
    selector.setAttribute("test", f"@{name} cast as xs:boolean")
    yield variant(source, doc, "reduced/cast/", probes())
    derived = selector.getAttribute("type")
    remove(selector)
    yield variant(source, doc, "reduced/unused/", probes())
    named(doc, "element", element).setAttribute("type", derived)
    yield variant(source, doc, "reduced/fixed/", probes())


def variants(original):
    for name, generate in ((NUMERIC, numeric), (SWITCH, switches)):
        source, = [g for g in original if g["id"] == name]
        yield from generate(source)
        yield from reductions(source)


def validate_inputs(trials, original):
    check(len(trials) == len({g["id"] for g in trials}) == 210, "schema inventory")
    for name, prefix in ORIGINAL.items():
        source, = [g for g in original if g["id"] == name]
        trial, = [g for g in trials if g["id"] == prefix + name]
        check(source["documents"] == trial["documents"] and source["cases"] == trial["cases"][:2],
              "original schema and instances")
    for group in trials:
        ET.fromstring(group["documents"][group["rootUri"]])
        check(len(group["cases"]) == len({c["id"] for c in group["cases"]}) == 12, "case inventory")
        for case in group["cases"]:
            ET.fromstring(case["instance"])


def outcomes(group, case):
    label = case["id"]
    if group.startswith("reduced/"):
        mode = group.split("/")[1]
        if mode not in {"cast", "unused", "fixed"}:
            return "Unsupported", None
        valid = (label in {"present", "optional"} or
                 mode != "fixed" and label in {"absent", "zero", "false"} or
                 mode == "unused" and label in {"one", "true"})
    elif group.endswith(NUMERIC):
        wrapper, particle, attribute, selection, _ = group.split("/", 4)
        if selection != "base" or wrapper == "repeat" or (
                wrapper == "bounded" and not particle.endswith("-one")):
            return "Unsupported", None
        valid = (label in {"absent", "zero", "one", "present", "lexical"} or
                 label == "two" and attribute == "integer" or
                 label == "bad-number" and particle.startswith("string") or
                 label == "repeat" and not particle.endswith("-one"))
    else:
        wrapper, namespace, _, selection, _ = group.split("/", 4)
        if selection != "base" or namespace == "relative":
            return "Unsupported", None
        valid = label != "order" and (not label.startswith(SWITCH + "/") or
                                      wrapper == "wrapped" and namespace != "absolute")
    return "Valid", "Valid" if valid else "Invalid"


def verify(trials, rows):
    cases = [(group["id"], case) for group in trials for case in group["cases"]]
    check(len(cases) == len(rows) == 2520, "row inventory")
    for (group, case), row in zip(cases, rows, strict=True):
        check("error" not in row and row["id"] == group and row["caseId"] == case["id"]
              and row["expected"] == case["expected"], "case identity")
        for session in ("scalar", "node"):
            check((row[session + "Compile"], row[session + "Assessment"]) == outcomes(group, case),
                  f"{group} {case['id']} {session}")


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(payload, library, work):
    pin = json.loads((HERE.parent / "BETA12-PUBLICATION.json").read_bytes())["signedReplay"]
    receipt = json.loads((HERE.parent / "repeated-inner-count/package-replay.json").read_bytes())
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
    original = json.loads(request.read_bytes())
    trials = list(variants(original))
    validate_inputs(trials, original)
    controls = work / "controls.json"
    controls.write_text(json.dumps(trials), encoding="utf-8")
    compare(controls, work / "results.json")
    verify(trials, json.loads((work / "results.json").read_bytes()))
    print("Verified 196 original results and 2520 CTA observations in both sessions.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
