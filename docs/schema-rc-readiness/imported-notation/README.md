# Imported NOTATION enumeration in a named attribute owner

23 December 2026. Pre-implementation scope based on the
[notation review](../imported-notation-review/README.md)
at 85eca5b2419ea5dfdec38e938238d71906f9408a and main at 78ac314cd2f258bc19686cd8599e2d089ea99516.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.3, 3.4, 3.14 and 4.2 for attributes, elements,
complex types, notation declarations and imports. Adopt
[XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.3.19 and 4.3.5 for NOTATION and enumeration.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to one supplied import containing one notation
and an optional global string element. The entry may have a local
notation and one named type with a single optional attribute restricted
by one NOTATION enumeration. Its root uses that type or xs:string.
Preserve namespace spelling, including bounded relative tokens, and
resolve the enumeration at its facet. No external lookup, general
foreign components or notation resource resolution is added.

## Qualification

Notation/targetns00101m2 now validates in both sessions. The other
1,596 frozen results match the named wildcard package. The audit
has 109 valid, 69 invalid and 18 unsupported results. Ten assembly
and eight compilation refusals retain their previous reasons.

The first candidate exposed a collision between the entry and library
elements named a. Scalar root compilation now uses each declaration's
namespace for the lookup key and its plan. The notation registry also
reads the supplied namespace after attaching catalog metadata.

The [verifier](verify.py) checks 896 observations. Eight additional
variants compile across the two namespace forms, two root choices
and libraries with or without the global string element. The library
root is available only when declared. Both public sessions reproduce
38 typed reads and XML round trips, including four foreign QName
values on the active Picture type. The original fixture leaves that
type unused. An internal test checks the NOTATION kind and both root
declarations with a same-name local notation and a shadowed prefix.

An absent library remains outside the closed profile. A supplied
empty or element-only library fails the required notation check.
Duplicate notation declarations are invalid. Distinct additional
notations and non-string companions remain unsupported.

The Release build passed 2,486 internal and 33,207 consumer tests.
The isolated package passed all 33,207 consumer tests. Signed beta.12
remains the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.74.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ino74-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ino74-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ino74-feed" "-p:RestorePackagesPath=$PWD/obj/ino74-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/imported-notation/verify.py $payload
```
