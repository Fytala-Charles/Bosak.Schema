# Finite repetition of a derived item type

25 December 2026. Scope recorded before implementation against the
[repetition review](../repeated-items-review/README.md) at 687f5fd3657d5d862b06c6cde5041c405fc3f481.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2 through 3.5, 3.8 and 3.9 cover inherited attributes,
element declarations, complex extension, sequences and occurrence.
The [product schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/product.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to one root with a named or anonymous sequence containing
one local particle with minimum one and maximum one through 16. Use
one fixed derived type from the [attribute](../item-attributes/README.md)
or [description](../item-description/README.md) profile. Preserve inherited
declarations, physical paths and typed values. Unbounded occurrences and
per-item type selection remain outside this change.

## Resolution and assessment

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
recognizes an isolated named or inline sequence wrapper. It passes the
local declaration to the [numeric base resolver](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs).
The existing sequence planner handles occurrence counts and sibling
paths. The [focused tests](../../../tests/Bosak.Schema.Tests/FiniteItemTests.cs)
check base identity, invalid later siblings, the 16/17 boundary and
independent price and description reads.

An initial occurrence check changed the diagnostic for unbounded items.
The corrected recognizer declines nonfinite maxima before the bounded
integer parser runs. All earlier refusal reasons are preserved.

## Qualification

The [replay](verify.py) compares both derived forms under both wrappers
at maxima 1, 2 and 16 with their direct declarations. Twelve catalogs
now compile, covering 336 additional assessments. The other 53 retain
their recorded results. Both sessions check 1,793 observations, 972
attributes, 132 descriptions and 150 exports each.

All 1,597 frozen outcomes match the description package. The complete
Assert/assert_019 fixture still stops at the ORDER extension. The audit
remains 190/196 with 118 valid matches, 72 invalid matches and six
unsupported cases. Signed beta.12 remains the release baseline. RC
promotion stays on hold.

The Release build passed 2,524 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.89.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/fi89b-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/fi89b-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/fi89b-feed" "-p:RestorePackagesPath=$PWD/obj/fi89b-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/finite-items/verify.py $payload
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
$v = "0.57.0-alpha.89.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/fi89b-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/fi89b-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/fi89b-feed" "-p:RestorePackagesPath=$PWD/obj/fi89b-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/finite-items/verify.py $payload
```
