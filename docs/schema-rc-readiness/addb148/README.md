# Metadata on included simple type libraries

23 December 2026. Pre-implementation review and adoption against
d774f99c69e24f9992a76b6f78e4a1691a43ddff and the identical engine
in the [chameleon union package](../chameleon-unions/package-replay.json)
at ec76e44db9150d7e3166e1a8a7fd3efd36c61ddb.

## Evidence before changing behavior

The [original entry](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/additional/test93276.xsd)
includes a no-namespace [library](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/additional/test93276_types.xsd)
with 14 named restrictions. The instance selects MA from an enumeration.
The library also defines two positiveInteger restrictions with totalDigits
of eight and twelve. Their declarations are compiled even when unused.

The [review](review.py) varies xml:lang, version, library namespace,
positiveInteger versus integer and four selected declarations. The
[original receipt](review.json) covers 64 catalogs with 17 inputs each.
Both public sessions agree. At assembly, 32 catalogs encounter xml:lang,
16 encounter version 1.0 and four reach the positiveInteger restriction.
The other 12 compile and yield 59 valid typed reads. Removing metadata
and supplying an explicit target namespace shows that the compiler
already checks positivity and both digit bounds. Replacing positiveInteger
with integer admits zero and negative one, so that substitution would
change the value space.

## Specification adoption and limits

Use [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.15, 3.16 and 4.2 for schema representation, type definitions
and inclusion. Use [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.4 and 4.3 for language, positiveInteger and totalDigits.
Both are the 5 April 2012 Recommendations. Retain the bounded language
check and empty reset from [XML 1.0 Fifth Edition, section 2.12](https://www.w3.org/TR/2008/REC-xml-20081126/#sec-lang-tag).

Limit additional version 1.0 and xml:lang metadata to projected
no-namespace libraries containing only named simple restrictions.
Preserve existing entry and explicit namespace policies. The version
label does not switch the language mode. No instance hint can fetch
a schema. Admit positiveInteger as a projected named restriction base
with existing bounds. Preserve eager compilation, source coordinates
and the original integer value space.

## Reproduce the original review

Set $payload to the signed beta.12 replay directory and $library to
the isolated alpha.76 Bosak.Schema.dll. The runner verifies the input,
assembly, dependency and audit hashes before comparing diagnostic results.

```powershell
python -B docs/schema-rc-readiness/addb148/review.py $payload $library
```

## Candidate qualification

The [verifier](verify.py) compares each projected library against its
earlier explicit-namespace control with the same base type and field.
All 32 projected variants compile, including 28 new admissions. All
32 explicit variants keep their prior outcomes. Across 1,088 diagnostic
observations the sessions agree on 190 successful typed reads and
both XML exports. The original instance keeps its location hint and
the typed value MA. For both positive restrictions, zero and negative
one remain invalid. The integer control admits both.

The original addB148 case now validates. All 1,596 other frozen results
match the previous package. The audit has 113 valid, 69 invalid and
14 unsupported cases. The six remaining assembly and eight compilation
refusals retain their previous reasons. Coverage reaches 182/196.

The Release build passed 2,494 internal tests and 33,243 consumer tests.
The isolated package passed all 33,243 consumer tests. Signed beta.12
remains the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.77.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ab77-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ab77-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ab77-feed" "-p:RestorePackagesPath=$PWD/obj/ab77-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/addb148/verify.py $payload
```
