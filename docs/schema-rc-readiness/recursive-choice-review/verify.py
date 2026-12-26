"""Compare public outcomes and trace compilation against the retained candidate."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
BASE = HERE.parent
SOURCE = BASE / "xslt-beta12"


def read(path):
    return json.loads(path.read_bytes().decode("utf-8-sig"))


def digest(blob):
    return hashlib.sha256(blob).hexdigest()


def check(condition, message):
    if not condition:
        raise ValueError(message)


def make_plan():
    path = SOURCE / "plan.json"
    check(digest(path.read_bytes().replace(b"\r\n", b"\n")) ==
          "4262282c2233557f00487b17fdb0e9b8e6470c21004813cd3cda9d7255a1ae6e", "Original plan drift")
    plan = read(path)
    original, = [c for c in plan["cases"] if c["id"] == "recursive"]
    schema = plan["members"]["recursive"]
    scalar = schema.replace('type="Quantity"', 'type="xs:int"')
    record = schema.replace('type="Quantity"', 'type="Bundle"').replace(
        "</xs:schema>", '<xs:complexType name="Bundle"><xs:sequence><xs:element name="item" type="xs:int"/>'
        '</xs:sequence></xs:complexType></xs:schema>')
    members = {"recursive": schema, "scalar": scalar, "record": record}
    cases = [original, dict(original, id="self-closing", xml="<quantity/>")]
    for name, body in {
        "empty": "", "empty-bundle": "<bundle/>",
        "mixed-order": "<item>-2147483648</item><bundle/><item>2147483647</item>",
        "nested": "<bundle><bundle><item>+01</item></bundle></bundle>",
        "siblings": "<bundle/><bundle/><bundle/>",
        "four-levels": "<bundle><bundle><bundle><item>1</item></bundle></bundle></bundle>",
        "sixteen-items": "<item>1</item>" * 16,
        "seventeen-items": "<item>1</item>" * 17,
        "overflow": "<bundle><item>2147483648</item></bundle>",
        "text": "<bundle>text</bundle>", "unknown": "<other/>",
        "namespace": "<item xmlns='urn:other'>1</item>",
        "attribute": "<bundle extra='1'/>", "bad-int": "<item>1.5</item>",
    }.items():
        cases.append(dict(original, id=name, xml=f"<quantity>{body}</quantity>"))
    for name, definition in list(members.items()):
        xml = "<quantity><bundle>1</bundle></quantity>" if name == "scalar" else original["xml"]
        for limit in ("unbounded", "2", "1"):
            key = name if limit == "unbounded" else name + "-" + limit
            if key == "recursive":
                continue
            members[key] = definition.replace("unbounded", limit)
            cases.append(dict(original, id=key, member=key, xml=xml))
    for case in cases:
        if case["id"] == "scalar-1":
            case["native"] = "Valid"
        if case["id"] == "empty":
            case["xslt"] = "Changed"
        if case["id"] in {"overflow", "text", "unknown", "namespace", "attribute", "bad-int"}:
            case["xslt"] = "TransformError"
    return dict(plan, cases=cases, members=members)


def build(work, package, receipt, trace):
    project = work / ("trace" if trace else "public")
    project.mkdir()
    name = "Bosak.Schema.Tests" if trace else "CompareXslt"
    shutil.copyfile(HERE / "Trace.cs.txt" if trace else SOURCE / "Program.cs", project / "Program.cs")
    version = package.name.removeprefix("Bosak.Schema.").removesuffix(".nupkg")
    template = (SOURCE / "CompareXslt.csproj").read_text(encoding="utf-8-sig")
    csproj = project / (name + ".csproj")
    csproj.write_text(template.replace("[0.56.0-beta.12]", f"[{version}]"), encoding="utf-8")
    subprocess.run(["dotnet", "build", str(csproj), "-c", "Release", "-v:q",
                    "--source", str(package.parent), "-p:RestorePackagesPath=" + str(work / "cache"),
                    "-p:RestoreFallbackFolders=" + str(Path.home() / ".nuget/packages"),
                    "-p:NuGetAudit=false"], check=True, timeout=300)
    host = project / "bin/Release/net10.0"
    actual = {p.name: digest(p.read_bytes()) for p in host.glob("Bosak.X*.dll")}
    check(actual == receipt["dependencies"] and
          digest((host / "Bosak.Schema.dll").read_bytes()) == receipt["dllSha256"], "Payload drift")
    return host / (name + ".dll")


def run(package):
    receipt = read(BASE / "recursive-root-group/package-replay.json")
    check(package.name == receipt["package"] and digest(package.read_bytes()) == receipt["archiveSha256"],
          "Expected retained #339 archive")
    with zipfile.ZipFile(package) as archive:
        check(digest(archive.read("lib/net10.0/Bosak.Schema.dll")) == receipt["dllSha256"], "Assembly drift")
    plan = make_plan()
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp)
        path = work / "plan.json"
        path.write_text(json.dumps(plan), encoding="utf-8")
        trace = build(work, package, receipt, True)
        output = work / "trace.json"
        subprocess.run(["dotnet", str(trace), str(path), str(output)], check=True, timeout=120)
        diagnostics = read(output)
        public = build(work, package, receipt, False)
        results = {}
        for lane in ("scalar", "node", "xslt"):
            out = work / (lane + ".json")
            subprocess.run(["dotnet", str(public), str(path), lane, str(out)], check=True, timeout=120)
            data = read(out)
            check(data["lane"] == lane and [r["id"] for r in data["results"]] ==
                  [c["id"] for c in plan["cases"]], "Case inventory drift")
            check(all(r["match"] for r in data["results"]), f"Unexpected {lane} verdict")
            results[lane] = {r["id"]: [r["phase"], r["actual"]] for r in data["results"]}
            if lane == "xslt":
                details = {}
                for row in data["results"]:
                    info = row["details"]
                    if row["actual"] == "TransformError":
                        check(info["message"].startswith("XTTE1510:"), row["id"])
                        details[row["id"]] = "XTTE1510"
                    else:
                        details[row["id"]] = info["output"]
                check(details["empty"] == details["self-closing"] == "<quantity/>", "Empty serialization")
        check(results["scalar"] == results["node"], "Native sessions disagree")
        return {"archiveSha256": receipt["archiveSha256"], "diagnostics": diagnostics, "results": results, "xslt": details}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("package", type=Path)
    parser.add_argument("--save", type=Path)
    args = parser.parse_args()
    observed = run(args.package.resolve())
    if args.save:
        with args.save.open("x", encoding="utf-8", newline="\n") as stream:
            json.dump(observed, stream, indent=2)
            stream.write("\n")
    else:
        check(observed == read(HERE / "results.json"), "Diagnostic or outcome drift")
        print("All recorded outcomes and diagnostics reproduced.")
