# Per-item type selection by attribute presence

25 December 2026. Scope recorded before implementation against the
[unbounded package](../unbounded-items/README.md) at 05c402125e508db16f98559ce54a1935f2476572.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2 through 3.5, 3.8, 3.9 and 3.12 govern attribute uses,
element declarations, derivation, occurrence and type alternatives.
The [product schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/product.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to the isolated numeric item wrapper with a two-entry
table on its local particle. The first test checks the unqualified
optional string attribute added by the short extension. The untested
default adds a required string child. Both extend the declared numeric
base directly. Use the original attributes of each item independently.
Keep the existing finite and unbounded processing limits. General XPath
tests, instance type overrides and nested purchase orders remain outside
this change.

## Resolution and assessment

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
binds the local declaration to the numeric base and registers both
alternatives with their resolved [extension plans](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs).
It reserves space for the larger child and attribute counts across
the two branches. Each original item selects its own governing type.
An empty id selects the short form. Without id, a description is required.
An item with both id and a description is invalid.

The [tests](../../../tests/Bosak.Schema.Tests/ItemSelectionTests.cs)
check mixed order, shared declaration identity, a renamed selector,
numeric failures, conflicting content, sibling paths, instance type
overrides and the 16/17 boundary.

## Qualification

The [replay](verify.py) derives expectations from the direct short and
long controls, adjusting the owner paths for mixed pairs. Eight additional
catalogs compile under named and inline owners with maxima of one, two,
16 and unbounded. The 224 additional assessments comprise 84 valid,
136 invalid and four unsupported at the processing limit. Each session
checks 1,793 observations, 2,352 attributes, 360 descriptions and 312
XML exports. The earlier order review also validates the isolated
original items collection.

All 1,597 frozen outcomes match the unbounded package. The complete
Assert/assert_019 fixture still stops at the ORDER extension. The audit
remains 190/196 with 118 valid matches, 72 invalid matches and six
unsupported cases. Signed beta.12 remains the release baseline. RC
promotion stays on hold.

The Release build passed 2,529 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.91.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/is91-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/is91-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/is91-feed" "-p:RestorePackagesPath=$PWD/obj/is91-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/item-selection/verify.py $payload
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
$v = "0.57.0-alpha.91.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/is91-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/is91-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/is91-feed" "-p:RestorePackagesPath=$PWD/obj/is91-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/item-selection/verify.py $payload
```
