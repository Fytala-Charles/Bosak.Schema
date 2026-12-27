"""Compare the two exact package assemblies with the reviewed API and JSON contract."""
import argparse
import json
from pathlib import Path
import shutil
import subprocess
import tempfile

from measure import BASE, build, verify



def run(work, args):
    review = BASE / "path-qualification"
    expected = json.loads((review / "omission.json").read_bytes())
    hashes, path, host = build(work, args, review / "Client.cs.txt")
    payload = work / "options.json"
    output = work / "out.json"

    def invoke(action, *extra):
        subprocess.run(["dotnet", str(host / "Memory.dll"), str(path), str(output), action, *extra],
                       cwd=host, check=True, timeout=180)
        return json.loads(output.read_bytes())

    def load(name):
        for file in hashes[name]:
            shutil.copyfile(getattr(args, name) / file, host / file)
        verify(host, name)
        return invoke("api")[0]

    control = load("control")
    candidate = load("candidate")
    original, proposed = set(control["surface"]), set(candidate["surface"])
    if not original <= proposed or sorted(proposed - original) != expected["added"]:
        raise ValueError("Unexpected public member change")
    if control["json"] != candidate["json"] or control["json"] != expected["originalJson"]:
        raise ValueError("Default serialization changed")
    payload.write_text(control["json"], encoding="utf-8")
    if invoke("json", str(payload)) != expected["oldToNew"] or invoke("limits") != expected["limits"]:
        raise ValueError("Candidate reader or session limit drift")
    load("control")
    if invoke("json", str(payload)) != expected["omittedDefault"]["readers"]:
        raise ValueError("Legacy default reader drift")
    payload.write_text(json.dumps(dict(json.loads(control["json"]), AllowFourStepPaths=True)), encoding="utf-8")
    if invoke("json", str(payload)) != expected["newToOldTrue"]:
        raise ValueError("Legacy enabled reader drift")
    print(len(original), len(proposed), "members. JSON readers and session limits match the review.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("control", type=Path)
    parser.add_argument("candidate", type=Path)
    with tempfile.TemporaryDirectory() as tmp:
        run(Path(tmp), parser.parse_args())
