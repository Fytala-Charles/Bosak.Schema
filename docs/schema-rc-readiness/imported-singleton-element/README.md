# Required imported global element in a named sequence

23 December 2026. Pre-implementation scope based on the
[direct import review](../imported-element-review/README.md)
at 3ed372595297d9bf2a8ccbcc1c144c67784401a3 and main at ff89ec3f0fa758441e28177604cf276f69f3c7f8.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4, 3.8, 3.9 and 4.2 for global element declarations,
complex types, sequences, reference particles and imports.
W3C fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to two supplied documents. The entry uses one named
sequence containing one required reference. The library supplies only
the referenced global with implicit anyType. Resolve the QName at the
reference and preserve the original declaration. Compare namespace
names literally, allowing bounded relative tokens in this import.
Keep catalog locations separate, with no fetching or general expansion
of relative namespaces, foreign types or anyType content.

## Qualification

The original particlesZ003 validates in both sessions. The other
1,596 frozen results match the required wildcard package. The audit
now has 108 valid, 68 invalid and 20 unsupported results. The historical
remaining-42 review also has an absolute namespace variant of this
case. The [verifier](verify.py) checks its five observations separately and preserves
the historical report.

The named implicit anyType controls now compile for both importedXSD
and its URN counterpart. Each admits exactly one correctly named child
and rejects a child in the entry namespace, a different local name,
an empty sequence or two occurrences. Nested content and undeclared
attributes remain unsupported. The inline owner and explicitly typed
library stay outside this addition.

A mismatched relative library namespace and a renamed global in the URN
library now produce invalid schema outcomes. Missing libraries remain
unsupported. Across the 624 controls, both sessions agree on all
outcomes and reproduce 43 typed reads with both XML exports.

Internal tests verify canonical global identity under prefix shadowing.
The Release build passed 2,484 internal and 33,180 consumer tests.
The isolated package passed all 33,180 consumer tests. Signed beta.12
remains the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.72.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/si72-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/si72-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/si72-feed" "-p:RestorePackagesPath=$PWD/obj/si72-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/imported-singleton-element/verify.py $payload
```
