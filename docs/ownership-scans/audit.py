"""Replay the published consumer with only its Schema implementation replaced."""
import argparse
from pathlib import Path
import shutil
import subprocess
import tempfile

from replay import FILE, PIN, ROOT, SCAN, check, digest


def audit(payload):
    receipt = PIN["signedReplay"]
    candidate = ROOT / "src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll"
    check(digest(ROOT / FILE, True) == SCAN, "Source drift")
    inputs = {digest(p): p for p in payload.glob("*.input.json")}
    with tempfile.TemporaryDirectory() as tmp:
        folder = Path(tmp)
        for name, expected in receipt["binaries"].items():
            check(digest(payload / name) == expected, name)
            shutil.copyfile(payload / name, folder / name)
        shutil.copyfile(candidate, folder / "Bosak.Schema.dll")
        for key, run in receipt["runs"].items():
            output = folder / (key + ".json")
            subprocess.run(["dotnet", str(folder / "Compare.dll"), str(inputs[run["inputSha256"]]),
                            str(output), str(run["year"])], check=True, timeout=240)
            check(digest(output) == run["outputSha256"], key)
        print("Matched", len(receipt["runs"]), "outputs for", digest(candidate))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    audit(parser.parse_args().payload.resolve())
