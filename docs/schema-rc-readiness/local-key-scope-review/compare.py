"""Cross-check the diagnostic variants offline with libxml2's XSD 1.0 validator."""
import argparse
from collections import Counter
import json
from pathlib import Path
from lxml import etree

import replay


class Catalog(etree.Resolver):
    def __init__(self, documents):
        self.documents = documents

    def resolve(self, url, public_id, context):
        if url not in self.documents:
            raise OSError("Document outside the supplied catalog")
        return self.resolve_string(self.documents[url].encode(), context, base_url=url)


def assess(trial):
    parser = etree.XMLParser(no_network=True, resolve_entities=False, load_dtd=False)
    parser.resolvers.add(Catalog(trial["documents"]))
    schema = etree.XMLSchema(etree.parse(trial["rootUri"], parser))
    return {case["id"]: "Valid" if schema.validate(etree.fromstring(case["instance"].encode(), parser))
            else "Invalid" for case in trial["cases"]}


def compare(payload):
    request = payload / "audit196.input.json"
    pin = replay.read(replay.HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    replay.check(replay.digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    groups = replay.read(request)
    trials = list(replay.controls(groups))
    replay.validate(groups, trials)
    native = replay.read(replay.HERE / "review.json")
    counts = Counter()
    report = {}
    for trial, receipt in zip(trials, native, strict=True):
        name = trial["id"]
        replay.check(name == receipt["id"], "variant order")
        results = assess(trial)
        report[name] = results
        for label, result in results.items():
            previous = receipt.get("assessments", {}).get(label, "Unsupported")
            counts[previous] += 1
            replay.check(previous in ("Unsupported", result), f"disagreement {name} {label}")
    replay.check(counts == {"Valid": 20, "Invalid": 105, "Unsupported": 2375}, "comparison inventory")
    # Each difference below is measured against the matching keyless schema.
    expected = {
        "full": {"bb": {"same-b-in-group"}},
        "optional": {"bb": {"same-b-in-group", "missing-b"}, "cc": {"missing-outer-c"},
                     "bc": {"missing-inner-c"}},
        "two-c": {"bb": {"same-b-in-group"}, "cc": {"same-c-in-outer"}, "bc": {"same-c-in-inner"}},
    }
    for shape, impacts in expected.items():
        keyless = report[shape + "/original/none"]
        for key in (*replay.KEYS, "all"):
            keyed = report[f"{shape}/original/{key}"]
            changed = {label for label in keyed if keyed[label] != keyless[label]}
            required = set().union(*impacts.values()) if key == "all" else impacts.get(key, set())
            replay.check(changed == required and all(keyed[label] == "Invalid" for label in changed),
                         f"scope disagreement {shape} {key}")
    return {"lxml": list(etree.LXML_VERSION), "libxml2": list(etree.LIBXML_VERSION), "results": report}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    evidence = compare(args.payload)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as output:
            json.dump(evidence, output, indent=2)
            output.write("\n")
    else:
        saved = replay.read(replay.HERE / "comparison.json")
        replay.check(saved["results"] == evidence["results"], "comparison drift")
    print("Verified 100 schemas and 2,500 assessments, including 125 native verdicts.")
