"""Select a static RC assessment sample from the pinned W3C Git checkout.
Copyright Fytala; SPDX-License-Identifier: Apache-2.0.
"""
import argparse
import collections
import hashlib
import importlib.util
import json
from pathlib import Path
import subprocess
from urllib.parse import quote, unquote, urljoin
from xml.etree import ElementTree as ET

REVISION = "7bc3365c652a322f3d762021b3879eb92dae7e30"
URI = f"https://raw.githubusercontent.com/w3c/xsdtests/{REVISION}/"
XSD = "{http://www.w3.org/2001/XMLSchema}"
TOKENS = {"1.1", "xml-1.0", "xml-1.0-5e"}
FEATURES = ("override", "assertion", "explicitTimezone", "defaultAttributes", "keyref")
COMPOSITION = {XSD + tag for tag in ("include", "import", "redefine", "override")}
FROZEN = (
    "docs/conformance-pilot/CASES.json",
    "docs/expanded-conformance/CASES.json",
    "docs/expanded-conformance/cohort2/CASES.json",
    "docs/coverage-driven-400/datatype-cohort/CASES.json",
)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def dump(path, value):
    path.write_bytes((json.dumps(value, indent=2) + "\n").encode())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--upstream", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--review87", action="store_true", help="Exclude all nine samples through Follow-up 73")
    mode.add_argument("--review", action="store_true", help="Exclude all eight samples through Follow-up 61")
    mode.add_argument("--follow-up", action="store_true", help="Select an independent sample after Delivery 49")
    args = parser.parse_args()
    strata_features, salt, prior_count = FEATURES, "delivery49", "six"
    extra = []
    if args.follow_up or args.review or args.review87:
        extra.append("docs/schema-rc-readiness/DELIVERY49-MANIFEST.json")
        strata_features = ("override", "assertion", "alternative", "openContent", "keyref")
        salt, prior_count = "followup61", "seven"
    if args.review or args.review87:
        extra.append("docs/schema-rc-readiness/FOLLOWUP61-MANIFEST.json")
        strata_features = ("assert", "assertion", "alternative", "openContent", "keyref")
        salt, prior_count = "followup73", "eight"
    if args.review87:
        extra.append("docs/schema-rc-readiness/FOLLOWUP73-MANIFEST.json")
        salt, prior_count = "followup87", "nine"
    up = args.upstream.resolve()
    repo = Path.cwd()
    git = ["git", "-c", f"safe.directory={up.as_posix()}", "-C", str(up)]
    if subprocess.check_output(git + ["rev-parse", "HEAD"], text=True).strip() != REVISION:
        raise ValueError("Unexpected upstream revision")
    if subprocess.check_output(git + ["status", "--porcelain", "--untracked-files=no"]):
        raise ValueError("Modified upstream checkout")
    loader = importlib.util.spec_from_file_location("pilot", repo / "tools/run-xsd-conformance-pilot.py")
    pilot = importlib.util.module_from_spec(loader)
    loader.loader.exec_module(pilot)
    tag = pilot.T
    href_key = pilot.L
    excluded = set()
    prior = set()
    for manifest in (*FROZEN, "docs/schema-rc-readiness/MANIFEST.json",
                     "docs/schema-rc-readiness/BETA11-BROADER-SAMPLE-MANIFEST.json", *extra):
        for case in read(repo / manifest)["cases"]:
            group = case.get("group") or case["id"].split("/", 2)[1]
            excluded.add((case["metadata"], group))
            prior.update([case["instance"], case["schema"], *case.get("documents", [])])
    tree = subprocess.check_output(git + ["ls-tree", "-rz", REVISION]).decode()
    objects = {}
    for entry in tree.rstrip("\0").split("\0"):
        info, path = entry.split("\t", 1)
        objects[path] = info.split()[-1]
    prior_blobs = {objects[path] for path in prior}

    def fresh(path):
        name = path.relative_to(up).as_posix()
        return name in objects and objects[name] not in prior_blobs

    def resolve(base, href):
        if not href or ":" in href or href.startswith(("/", "\\")):
            raise ValueError("non-local location")
        path = (base / unquote(href)).resolve()
        if not path.is_relative_to(up) or not path.is_file():
            raise ValueError("missing local dependency")
        return path

    def catalog(schema):
        documents = {}
        edges = []
        def visit(path):
            if path in documents:
                return
            raw = path.read_bytes()
            if len(raw) > 32768 or len(documents) == 12:
                raise ValueError("catalog capacity")
            raw.decode("utf-8-sig")
            root = ET.fromstring(raw)
            documents[path] = root
            for node in root:
                if node.tag in COMPOSITION:
                    child = resolve(path.parent, node.get("schemaLocation"))
                    owner_uri = URI + quote(path.relative_to(up).as_posix())
                    target_uri = URI + quote(child.relative_to(up).as_posix())
                    if urljoin(owner_uri, node.get("schemaLocation")) != target_uri:
                        raise ValueError("non-canonical dependency URI")
                    edges.append((path, child))
                    visit(child)
        visit(schema)
        return documents, edges

    def features(roots):
        found = set()
        for root in roots:
            if "defaultAttributes" in root.attrib:
                found.add("defaultAttributes")
            for node in root.iter():
                if node.tag in {XSD + feature for feature in strata_features}:
                    found.add(node.tag.removeprefix(XSD))
        return found

    def accepted(node):
        current = node.find(tag + "current")
        return current is not None and current.get("status") == "accepted" and pilot.applies(node, TOKENS)

    candidates = []
    skipped = collections.Counter()
    suite = ET.parse(up / "suite.xml")
    for metadata in sorted({node.attrib[href_key] for node in suite.findall(tag + "testSetRef")}):
        meta = resolve(up, metadata)
        try:
            test_set = ET.parse(meta).getroot()
        except (ET.ParseError, OSError):
            skipped["unreadable test set"] += 1
            continue
        if not pilot.applies(test_set, TOKENS):
            continue
        for group in test_set.findall(tag + "testGroup"):
            name = group.attrib["name"]
            if (metadata, name) in excluded or not pilot.applies(group, TOKENS):
                continue
            schemas = group.findall(tag + "schemaTest")
            if len(schemas) != 1 or not accepted(schemas[0]):
                continue
            schema_test = schemas[0]
            documents = schema_test.findall(tag + "schemaDocument")
            if len(documents) != 1:
                continue
            try:
                if pilot.expected_value(schema_test, TOKENS) != "valid":
                    continue
                schema = resolve(meta.parent, documents[0].attrib[href_key])
                roots, edges = catalog(schema)
                tags = features(roots.values())
                if not tags or not all(map(fresh, roots)):
                    continue
            except (ValueError, ET.ParseError, UnicodeError, OSError) as exc:
                reason = "invalid schema XML or encoding" if isinstance(exc, (ET.ParseError, UnicodeError)) else str(exc)
                skipped[reason] += 1
                continue
            instances = {}
            for instance in sorted(group.findall(tag + "instanceTest"), key=lambda item: item.attrib["name"]):
                docs = instance.findall(tag + "instanceDocument")
                if not accepted(instance) or len(docs) != 1:
                    continue
                try:
                    expected = pilot.expected_value(instance, TOKENS)
                    file = resolve(meta.parent, docs[0].attrib[href_key])
                    raw = file.read_bytes()
                    if len(raw) > 65536 or not fresh(file):
                        continue
                    raw.decode("utf-8-sig")
                except (ValueError, OSError):
                    continue
                instances.setdefault(expected, (instance.attrib["name"], file))
            if instances:
                candidates.append(dict(metadata=metadata,testSet=test_set.attrib["name"],group=name,
                    schemaTest=schema_test.attrib["name"],schema=schema,documents=list(roots),
                    edges=edges,features=sorted(tags),instances=instances))

    selected_groups = set()
    selected_schema = set()
    selected = []
    strata = []
    for feature in strata_features:
        eligible = [row for row in candidates if feature in row["features"]]
        eligible.sort(key=lambda row: (len(row["features"]), sha(
            f'{salt}-v1/{feature}/{row["metadata"]}/{row["group"]}'.encode())))
        chosen = []
        for row in eligible:
            key = row["metadata"],row["group"]
            if key in selected_groups or row["schema"] in selected_schema:
                continue
            selected_groups.add(key)
            selected_schema.add(row["schema"])
            chosen.append(row)
            if len(chosen)==6:
                break
        strata.append(dict(feature=feature,eligibleGroups=len(eligible),chosenGroups=len(chosen)))
        selected.extend((feature,row) for row in chosen)

    # Read the selected payloads from immutable Git blobs, independent of checkout line endings.
    files = sorted({str(path.relative_to(up).as_posix())
                    for _,row in selected for path in [*row["documents"],
                        *[instance[1] for instance in row["instances"].values()],up/row["metadata"]]})
    raw_batch = subprocess.check_output(git + ["cat-file", "--batch"],
        input="".join(f"{REVISION}:{name}\n" for name in files).encode())
    blobs = {}
    offset = 0
    for name in files:
        end = raw_batch.index(b"\n", offset)
        oid, kind, size = raw_batch[offset:end].split()
        assert kind==b"blob"
        start = end+1
        finish=start+int(size)
        content=raw_batch[start:finish]
        assert hashlib.sha1(f"blob {len(content)}\0".encode()+content).hexdigest()==oid.decode()
        blobs[name]=(oid.decode(),content)
        offset=finish+1
    assert offset==len(raw_batch)

    inputs = []
    request = []
    relative = lambda path:path.relative_to(up).as_posix()
    for feature,row in selected:
        key=f'{row["testSet"]}/{row["group"]}'
        rel_schema=relative(row["schema"])
        cases=[]
        for expected,(instance_id,path) in sorted(row["instances"].items()):
            case_id=f"{key}/{instance_id}"
            record=dict(id=case_id,feature=feature,expected=expected,instance=relative(path))
            cases.append(dict(id=case_id,instance=blobs[relative(path)][1].decode("utf-8-sig"),
                              expected=expected,schemaExpected="valid"))
            inputs.append(dict(**record,metadata=row["metadata"],schema=rel_schema,
                documents=sorted(map(relative,row["documents"])),features=row["features"]))
        request.append(dict(id=key,stage=f"{salt}-closed-catalog",original=True,rootUri=URI+quote(rel_schema),
            documents={URI+quote(relative(doc)):blobs[relative(doc)][1].decode("utf-8-sig") for doc in row["documents"]},
            cases=cases))
    args.output.mkdir(parents=True,exist_ok=True)
    dump(args.output/"MANIFEST.json",dict(revision=REVISION,configurationTokens=sorted(TOKENS),
        selection=f"At most six distinct groups per stratum, ordered by tracked feature count and salted stable hash, with one accepted instance per validity per group. Exclude prior groups and schema or instance Git blobs across {prior_count} samples.",
        strata=strata,cases=inputs,skippedSchemaCandidates=dict(skipped),
        files={name:dict(gitBlobSha1=oid,sha256=sha(data)) for name,(oid,data) in blobs.items()}))
    dump(args.output/"REQUEST.json",request)
    print(f"{len(selected)} groups, {len(inputs)} cases")
    for row in strata:
        print(row)


if __name__=="__main__":
    main()
