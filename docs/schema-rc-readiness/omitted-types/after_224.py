"""Replay the eleven historical omission groups and isolate two local attribute cases."""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
probe = runpy.run_path(str(HERE / "replay.py"))
check, read = probe["check"], probe["read"]
receipt = read(HERE.parent / "attribute-key-references/package-replay.json")
pin = read(HERE.parent / "BETA12-PUBLICATION.json")["signedReplay"]
targets = {"ctA047", "ctA048"}
controls = {
    "absent": ("<root>simpleContent</root>", "Valid"),
    "spaces": ('<root attrTest="  a  b  ">simpleContent</root>', "Valid"),
    "unknown": ('<root other="test">simpleContent</root>', "Invalid"),
    "child": ("<root><child/></root>", "Invalid"),
}


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def run(payload, library, work):
    request = payload / "audit196.input.json"
    cases, _ = probe["build_cases"](request)
    for name, expected in pin["binaries"].items():
        source = payload / name
        if name == "Bosak.Schema.dll":
            source, expected = library, receipt["dllSha256"]
        shutil.copyfile(source, work / name)
        check(digest(work / name) == expected, name)

    def compare(source, result):
        output = work / result
        subprocess.run(["dotnet", str(work / "Compare.dll"), str(source), str(output), "2026"],
                       cwd=work, check=True, timeout=180)
        return read(output)

    compare(request, "audit.json")
    check(digest(work / "audit.json") == receipt["outputs"]["audit196"], "Frozen audit drift")
    for group in cases:
        mode, _, name = group["id"].split("/")
        if name in targets and mode in ("original", "string"):
            original, = group["cases"]
            group["cases"] = [original] + [
                dict(original, id=original["id"] + "/" + key, instance=xml, expected=outcome.lower())
                for key, (xml, outcome) in controls.items()
            ]
    source = work / "controls.json"
    source.write_text(json.dumps(cases), encoding="utf-8")
    rows = compare(source, "results.json")
    verify_controls(cases, rows)


def verify_controls(cases, rows):
    expected = [(group["id"], case) for group in cases for case in group["cases"]]
    check(len(rows) == len(expected) == 71, "Unexpected control inventory")
    for row, (group_id, case) in zip(rows, expected, strict=True):
        mode, _, name = group_id.split("/")
        admitted = (mode in ("original", "string") and name in {"ctB111", "ctE007"} or
                    mode == "string" and name in targets)
        check("error" not in row and row["id"] == group_id and row["caseId"] == case["id"]
              and row["expected"] == case["expected"], "Control identity drift")
        for session in ("scalar", "node"):
            check(row[session + "Compile"] == ("Valid" if admitted else "Unsupported") and
                  row[session + "Assessment"] == (case["expected"].capitalize() if admitted else None),
                  f"{group_id} {case['id']} {session}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    parser.add_argument("library", type=Path)
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as tmp:
        run(args.payload.resolve(), args.library.resolve(), Path(tmp))
        print("Verified 196 frozen results, 55 historical controls and 16 additional instance checks.")
