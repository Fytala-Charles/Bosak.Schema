"""Cross-check projected schemas in the closed offline XSD 1.0 validator."""
import argparse
from collections import Counter
import json
from pathlib import Path

import qualify as q
import compare


def compare_all(payload):
    request = payload / "audit196.input.json"
    pin = q.read(q.HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    q.check(q.digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    groups = q.read(request)
    trials = list(q.controls(groups))
    q.validate(groups, trials)
    native = q.read(q.HERE / "review.json")
    report = {}
    counts = Counter()
    seen = set()
    for trial, receipt in zip(trials, native, strict=True):
        name = trial["id"]
        q.check(name == receipt["id"], "trial order")
        results = compare.assess(trial)
        report[name] = results
        source = name.split("/")[0]
        if source not in seen:
            first = trial["cases"][0]
            q.check(results[first["id"]].lower() == first["expected"], name)
            seen.add(source)
        for label, expected in results.items():
            actual = receipt.get("assessments", {}).get(label, "Unsupported")
            counts[actual] += 1
            q.check(actual in ("Unsupported", expected), f"{name} {label}")
    q.check(counts == {"Valid": 242, "Invalid": 452, "Unsupported": 782}, "assessment inventory")
    for name in q.previous.REDEFINED:
        source = next(values for key, values in report.items() if key.startswith(name + "/"))
        for key, row in report.items():
            if key.startswith(name + "/") and ("fixed" in key or key.endswith("/full")) and (
                    "/plain/" not in key and "/self/" not in key):
                q.check(row == source, key)
    for key, row in report.items():
        if key.startswith("attgD005/") and "/mixed/" in key:
            q.check(row == report[key.replace("/mixed/", "/empty-sequence/")], key)
            optional = report[key.replace("/mixed/", "/optional/")]
            q.check({k for k in row if row[k] != optional[k]} == {"probe-13", "probe-14"}, key)
    return {"lxml": list(compare.etree.LXML_VERSION), "libxml2": list(compare.etree.LIBXML_VERSION),
            "results": report}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    evidence = compare_all(args.payload)
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as output:
            json.dump(evidence, output, indent=2)
            output.write("\n")
    else:
        q.check(evidence["results"] == q.read(q.HERE / "comparison.json")["results"], "comparison drift")
    print("Verified 1,476 comparisons including 694 definitive native verdicts.")
