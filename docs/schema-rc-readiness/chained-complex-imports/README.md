# Qualified sequence extension across two supplied imports

23 December 2026. Pre-implementation scope based on the
[chained import review](../chained-complex-import-review/README.md)
at 9428951fa40aa07e90244de431a9e8e22b1595d9 and main at 93ae1a7121bfd0ebf0bff3ae9bbe47d03ec64915.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4, 3.8, 3.9 and 4.2 for element declarations,
complex type extension, model groups, occurrence constraints and imports.
W3C fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to three supplied schemas with distinct namespaces
and qualified local elements. The root's named sequence requires one
child typed by the first import. That type extends the second import's
one-leaf sequence with one required leaf. Admit implicit anyType and
explicit xs:string leaves with existing assessment limits. Preserve
each declaration namespace, derivation and inherited order. Resolve
locations against each importing document in the closed catalog.
No general import traversal, network lookup or product rule changes.

## Qualification

The original elemZ009 validates in both sessions. The other 1,596
frozen results match the imported notation package. The audit has
110 valid, 69 invalid and 17 unsupported results. The remaining nine
assembly and eight compilation refusals retain their previous reasons.

The [verifier](verify.py) checks 800 observations and 22 typed reads
with both XML exports. Four chain variants now compile across relative
names and URNs with implicit anyType or explicit string leaves. They
accept the original order and reject reversed, repeated, missing or
incorrectly qualified children. Missing libraries remain unsupported.
Mismatched target namespaces at either edge are invalid. Other local
and shorter extension controls retain their original outcomes.

The internal test uses the same local type name in all three documents,
shadowed prefixes and two value leaves. It verifies the derived type's
base and the declaration selected at each position. Consumer tests
resolve the base location relative to the intermediate document and
reject the same filename supplied only next to the entry.

The Release build passed 2,487 internal and 33,224 consumer tests.
The isolated package passed all 33,224 consumer tests. Signed beta.12
remains the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.75.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ci75-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ci75-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ci75-feed" "-p:RestorePackagesPath=$PWD/obj/ci75-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/chained-complex-imports/verify.py $payload
```
