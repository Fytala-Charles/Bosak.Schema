# Buyer and item alternatives in one direct order

25 December 2026. Scope recorded before implementation against the
[direct order items package](../order-items/README.md) at 1b98c71dd94c85e6bab6c340e7a76dd9dc443bff.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2 through 3.5, 3.8, 3.9 and 3.12 govern attribute uses,
element declarations, derivation, occurrence and type alternatives.
The [order schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/po.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Combine the [nested choice](../nested-buyer/README.md) with the direct
order item selector. Require a leading buyer with a three-field sequence
or a singleton string. Reserve up to 23 scalar values for that order only,
including four outer fields and up to 16 descriptions. Keep the 64-node
and 64-attribute ceilings. Exclude addresses, assertions and inherited
order types from this change.

## Qualification

The Release build passed 2,533 internal tests and 33,256 public consumer
tests. The isolated package passed the same 33,256 consumer tests.

Four additional direct orders compile with both alternatives, covering
a two-item maximum and an unbounded maximum, each with and without a
required order id. Of 126 catalogs, 31 compile and 95 remain unsupported.
Each session matched 1,627 observations and 136 exports with 1,639 typed
values (639 attributes and 1,000 fields). A three-part buyer with 16
descriptions reaches the 23-value limit. The seventeenth item in an
unbounded collection returns Unsupported. The third in a two-item
collection is invalid. Mixed buyer branches and missing last names fail.

All 1,597 frozen outcomes are unchanged. The [six remaining cases](../nested-buyer/README.md#six-remaining-audit-cases)
include the original purchase order. The [address controls](../order-wrapper-review/README.md)
still reject five fields per address with a middle name and six fields
per address without one. Check the combined node, attribute and scalar
limits before including both addresses. The wider scalar allowance here
applies only to the six-child order with both alternatives.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.94.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/bi94-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/bi94-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/bi94-feed" "-p:RestorePackagesPath=$PWD/obj/bi94-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/order-buyer-items/verify.py $payload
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
$v = "0.57.0-alpha.94.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/bi94-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/bi94-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/bi94-feed" "-p:RestorePackagesPath=$PWD/obj/bi94-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/order-buyer-items/verify.py $payload
```
