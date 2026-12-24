# Optional string extension of an empty numeric base

25 December 2026. Scope recorded before implementation against the
[ITEM review](../item-extensions-review/README.md) at 8b4465d493846e62d7106c2050b4c4f83a044e97.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2, 3.4 and 3.5 govern attribute declarations, complex type
derivation by extension and attribute uses. The [product schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/product.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.
Reuse the existing scalar validators without changing datatype semantics.

Limit admission to an isolated no-target-namespace schema with one root,
a named empty base with two optional local attributes (positiveInteger
and a named decimal restriction with minimum inclusive zero), and one
direct extension adding an optional local string. Preserve the resolved
type and inherited attribute identities. Reject duplicate names. Other
attribute layouts, description content, repeated items and alternative
selection remain outside this change.

## Resolution and assessment

The [compiler](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs)
resolves the named base before constructing the derived type. It keeps
the base attribute declarations, checks the added name for collisions
and appends the optional string declaration. Names are unrestricted by
the fixture spelling. The id attribute is an ordinary xs:string and
retains whitespace. The [focused tests](../../../tests/Bosak.Schema.Tests/ItemAttributeExtensionTests.cs)
exercise forward resolution, duplicate names, missing and cyclic bases,
optional fields, exact decimal values and the numeric restrictions.

## Qualification

The [replay](verify.py) uses the direct short control as the expectation
for all 27 assessments of the original attribute pair with its string
extension. Six valid instances supply eight additional typed attributes.
The other 30 catalogs keep their earlier results. Each public session
checks 811 observations, 86 attributes, 31 descriptions and 90 exports.
The earlier purchase order review also admits the isolated short type,
with 270 observations, 18 string values and 10 exports per session.

All 1,597 frozen outcomes match the buyer-choice package. The complete
Assert/assert_019 fixture still stops at the ORDER extension. The audit
remains 190/196 with 118 valid matches, 72 invalid matches and six
unsupported cases. Signed beta.12 remains the release baseline. RC
promotion stays on hold.

The Release build passed 2,518 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.87.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ia87-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ia87-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ia87-feed" "-p:RestorePackagesPath=$PWD/obj/ia87-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/item-attributes/verify.py $payload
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
$v = "0.57.0-alpha.87.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ia87-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ia87-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ia87-feed" "-p:RestorePackagesPath=$PWD/obj/ia87-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/item-attributes/verify.py $payload
```
