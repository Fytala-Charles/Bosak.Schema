# Single-document simple content ID support

18 December 2026. Recorded before the experiment on Schema
efcd448363732ae1c4a2af72149ebc092de75df1. The 0.57 development candidate adopts the same
limits on 72cf246a41cafd0845677d74fd73c33eb10f5013 before implementation.
Signed beta.12 remains the release baseline.

## Sources and intended limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#element-simpleContent)
sections 3.4.2, 3.3.4.5 and 3.15.2 for simpleContent, validation-root ID
uniqueness and annotations. Use [XSD 1.1 Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#ID)
sections 3.4.7 and 3.4.8 for NCName and ID including whitespace collapse.
The frozen W3C test revision is separate from the specification pins.

Limit admission to the direct native mixed profile or its one-document
catalog equivalent. Require a no-namespace schema containing a named
complex type followed by its one global element. The simpleContent wrapper
may have an unqualified ID and a leading annotation. Require an empty
extension of xs:string. Check ID collisions with annotations before losing
document scope. No composition, version controls, restrictions, application
attributes, foreign metadata or general schema ID support. Leave instance
typing and ID tables unchanged.

## Candidate results

The [consumer verifier](verify.py) reproduced 1,597 observations across
13 runs using the retained beta.12 payload. Relative to the
[post-210 receipt](../optional-group-attributes/package-replay.json),
only ctC001, ctC008 and ctC012 changed. Both native sessions assessed
all three original instances as valid. The first two share the same schema
text. The audit now has 46 expected valid and 24 expected invalid results,
with 126 refusals across 112 groups. The other 12 run outputs matched
the prior hashes. Signed beta.12 remains the published baseline.

The source check occurs before conditional selection. The annotation
visitor validates the ID against its existing document-local set after
checking annotations. Catalog compilation skips a second admission on
the assembled text. The guard excludes catalogs with additional documents,
including unused entries. Callers supplying the same schema with an
extra catalog entry can therefore see Unsupported instead of Valid.

The [tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/SimpleContentIdTests.cs)
exercise both session types and both routes, ID lexical errors and
collisions, opaque payloads, annotation order, invalid instance children,
version filtering, cancellation and split catalogs and unused entries. A malformed or duplicate wrapper
ID in scope now returns Invalid at schema creation. No instance is assessed
in that case. The local package remains unpublished.

## Local package qualification

The candidate passed 2,445 internal and 32,392 public tests. The same
32,392 public tests passed against the restored package. No failures or
skips occurred. A second replay reproduced all saved outputs.

The local package used version 0.57.0-alpha.2.local. Its 13 output
hashes and nine Core dependency hashes match the trial. The local
archive and DLL have distinct hashes for this build. The original trial
also rejected simulated cache and dependency drift.

The version override is for local qualification only. The [package
verifier](verify_package.py) compares the feed archive with the restored
cache, checks the package reference, guide, source DLL, both source test
hosts and the package test host. It checks all nine Core dependency hashes
against the signed beta.12 replay before comparing the 13 consumer runs.
The [receipt](package-replay.json) identifies the original local build.
Later rebuilds may have different archive and DLL hashes. Each run checks
the current binaries against each other and compares every output digest
with the receipt. The package tests repeat the public portion of the
source suite.

The original trial used efcd4483. PR 211 merged at 72cf246a and
changed only workflows, handovers and audit material. No ID code is
included in that merge. Signed beta.12 remains the release baseline.

Use a clean candidate checkout, the pinned SDK and cached dependencies.
Set `$payload` to the retained signed beta.12 replay directory containing
Compare.dll and the frozen input files.

```powershell
$v = "0.57.0-alpha.2.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/id-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/id-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/id-feed" "-p:RestorePackagesPath=$PWD/obj/id-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/simple-content-id/verify_package.py $payload
```

The candidate audit output SHA-256 is
`5a6637f27fe9954d06036a9fca88f633ca2500133edec6808600d91b4cc3aeea`.
