"""Compare local source to both the published and post-210 observations."""
import argparse
import hashlib
from pathlib import Path
import runpy
import shutil
import tempfile

HERE = Path(__file__).resolve().parent
helpers = runpy.run_path(str(HERE.parent / "omitted-types/compare.py"))
read, check = helpers["read"], helpers["check"]
DLL = Path("src/Bosak.Schema/bin/Release/net10.0/Bosak.Schema.dll")


def verify(payload):
    prior = read(HERE.parent / "optional-group-attributes/package-replay.json")
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        (work / DLL).parent.mkdir(parents=True)
        shutil.copyfile(helpers["ROOT"] / DLL, work / DLL)
        shutil.copyfile(payload / DLL.name, work / "corrected.dll")
        changes = helpers["broad"](work, payload)
        folder = work / "broad"
        check(len(changes) == 5, "unexpected differences from beta.12")
        check(sum(len(read(p)) for p in folder.glob("*.baseline")) == 1597, "inventory drift")
        check(len(prior["outputs"]) == 13 and "audit196" in prior["outputs"], "run inventory drift")
        outputs = {}
        for key, digest in prior["outputs"].items():
            result = folder / (key + ".json")
            outputs[key] = hashlib.sha256(result.read_bytes()).hexdigest()
            if key != "audit196":
                check(outputs[key] == digest, key)
                continue
            rows = read(folder / "audit196.baseline")
            for delta in prior["changes"]:
                check(delta["run"] == key, "unexpected baseline change")
                rows[rows.index(delta["before"])] = delta["after"]
            for name in ("ctC001", "ctC008", "ctC012"):
                case = f"MS-ComplexType2006-07-15/{name}/{name}.v"
                row, = [r for r in rows if r["caseId"] == case]
                check(row["expected"] == "valid" and row["scalarCompile"] == row["nodeCompile"]
                      == "Unsupported", case)
                row.update(scalarCompile="Valid", nodeCompile="Valid",
                           scalarAssessment="Valid", nodeAssessment="Valid")
            check(len(rows) == 196 and rows == read(result), "unexpected audit delta")
            print("audit196 SHA-256", outputs[key])
        print("Verified 1,597 observations. Only ctC001, ctC008 and ctC012 changed since PR 210.")
        return outputs


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("payload", type=Path)
    verify(parser.parse_args().payload.resolve())
