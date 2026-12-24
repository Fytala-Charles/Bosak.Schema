# Sequence and scalar choice

24 December 2026. Scope recorded before implementation against the
[purchase order review](../assert019-review/README.md) at af0a8814d17f0103baccef4418db5445c9b06a72.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.4, 3.8 and 3.9 cover element declarations, complex
types, choice and sequence validation and particle occurrence.
The [BUYER fixture](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/po.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to one named type and one root without a target namespace.
A required singleton choice selects either a required local string or a
sequence of two to eight local strings. Require distinct names, required
endpoints and singleton maxima. Interior fields may be optional. Preserve
physical order and declaration identity. Other group layouts, repeated
branches and general purchase order support remain outside this change.

## Resolution and assessment

The [choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
records the sequence declarations in order and stores the singleton
separately at the end of the same array. The first expanded name selects
the branch regardless of declaration order. The matcher skips only absent
optional fields, validates each present field through the scalar path and
requires all input children to be consumed. The [tests](../../../tests/Bosak.Schema.Tests/SequenceChoiceTests.cs)
cover both declaration orders, omitted fields, missing or repeated
children, foreign names, mixed alternatives and the eight-field bound.

## Qualification

The [replay](verify.py) compares the 68 purchase order catalogs against
the original review. Only the isolated BUYER changes. The sequence-only
control supplies the personal name expectations. The company branch
accepts Establishment. Six extra probes check the optional middle name,
an empty company string, swapped order, mixed branches, duplicate company
and a foreign namespace. Each session checks 270 observations, 18 ordered
string values and 10 XML exports.

All 1,597 frozen outcomes match the wildcard package. The complete
Assert/assert_019 fixture still stops at the extension check. The audit
remains 190/196 with 118 valid matches, 72 invalid matches and six
unsupported cases. Signed beta.12 remains the release baseline. RC
promotion stays on hold.

The Release build passed 2,515 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.86.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/bc86-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/bc86-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/bc86-feed" "-p:RestorePackagesPath=$PWD/obj/bc86-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/buyer-choice/verify.py $payload
```

## Resolution and assessment

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
checks missing heads and cycles before recognizing this shape.
One global owner contains an anonymous complex type and one sequence
referencing the head. All other globals are the head and its one or
two members. The head can omit its type or declare xs:anyType.
Members must omit their types. The two affiliations can form a chain
or name the same head. A substitution block on the head prevents
member matches. A block on an intermediate member, explicit member
types and references to the intermediate member remain outside this
extension.

[Reference compilation](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
checks that each member shares the head's type. During assessment the
engine uses each matched global declaration and its own assessment plan.
An initial implementation created temporary declarations that the
public provider could not look up. The corrected path keeps the
registered declarations, with a public-session regression test for
ordered values from successive members.

An explicit maximum of 16 makes a seventeenth child invalid. With
maxOccurs="unbounded" the same input is unsupported by the processing
limit. Nested element content under the tested leaves remains unsupported.

## Qualification

The [replay](verify.py) checks 88 catalogs. Thirty-three previously
unsupported variants now compile. The string controls supply expected
occurrence and value results. Separate checks retain the anyType
limits for nested children. Both sessions agree on 2,288 observations,
1,586 ordered child values and 606 XML exports each.

Both sessions validate the original Member2 through Member1 and Head.
The other 1,596 frozen outcomes stay unchanged. Sample coverage reaches
189/196 (96.4%) with 117 valid and 72 invalid matches. Three cases stop
during assembly and four during compilation with unchanged reasons.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

The Release build passed 2,509 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.86.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/bc86-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/bc86-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/bc86-feed" "-p:RestorePackagesPath=$PWD/obj/bc86-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/buyer-choice/verify.py $payload
```
