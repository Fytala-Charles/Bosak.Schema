"""Cross-check omitted type substitutions with the prior offline catalog validator."""
from pathlib import Path
import sys

import verify

dossier = Path(__file__).resolve().parent.parent / "attribute-cases-review"
sys.path.insert(0, str(dossier))
import compare
import replay


def main(payload):
    request = payload / "audit196.input.json"
    pin = replay.read(dossier.parent / "BETA12-PUBLICATION.json")["signedReplay"]
    replay.check(replay.digest(request) == pin["runs"]["audit196"]["inputSha256"], "audit input")
    baseline = replay.read(dossier / "comparison.json")["results"]
    trials = replay.controls(replay.read(request))
    probes = list(verify.omitted(trials, vars(replay)))
    replay.check(len(probes) == 99 and sum(len(t["cases"]) for t in probes) == 873, "inventory")
    for trial in probes:
        name = trial["id"].split("/")[0]
        replay.check(compare.assess(trial) == baseline[name + "/choice/original/original"], trial["id"])
    print("Verified 873 offline outcomes across 99 type variants.")


if __name__ == "__main__":
    main(Path(sys.argv[1]))
