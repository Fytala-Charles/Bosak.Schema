# Inherited purchase order totals

25 December 2026. Scope recorded before implementation against the
[address rule package](../order-address-rule/README.md) at dff20ae5bcf5f0cd526d0e67d1a430d3043001f7.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2 through 3.5, 3.8, 3.9, 3.12 and 3.13 govern attribute uses,
element declarations, derivation, occurrence and type alternatives.
The [order schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/po.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Apply XSD Structures section 3.13 with [XPath 2.0, second edition,
14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
sections 3.2, 3.4 and 3.5 and [Functions and Operators, second edition,
14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/)
sections 6 and 15 (numeric operators and fn:sum).

Limit recognition to the existing order extension with its optional
address rule and one or both arithmetic expressions in source order.
Bind the names of the local declarations. Sum present item price
attributes once per item, ignoring quantity. Empty sums are zero.
Check tax as one tenth of the sum and bill as the sum plus the actual
tax. Align exact decimal coefficients without rounding. Keep the
16-item limit and existing input digit and scale limits. General XPath
arithmetic and other assertion shapes remain outside this change.

## Qualification

The Release build passed 2,537 internal tests and 33,256 public consumer
tests. The isolated package passed the same 33,256 consumer tests.

Both sessions compile and assess the unchanged
`Assert/assert_019/assert_019_2` as valid. Its prices 88.10 and 20 sum to
108.10, yielding tax 10.81 and bill 118.91. The quantity of two on the
second item does not multiply the price. All 16 combinations of assertion
subsets and required id settings compile. Each session matched 380
observations in the include review, including 60 extra arithmetic cases.
Tests cover absent prices, a 31-digit price, fractional tax, an incorrect
tax with a consistent bill and an incorrect bill with correct tax.

The initial replay stopped at the former Unsupported expectation for
the original order. The order inheritance, item selection and item
description verifiers now accept an optional fixture check. Their
defaults and historical receipts remain unchanged. The new verifier
checks the schema and instance against the source before applying the
new expectation. Both sessions matched 1,747 wrapper observations,
3,295 typed values and 216 exports. The frozen comparison confirms
only the original order changed across 1,597 results, by reproducing
the preceding audit hash with just that row restored in memory.

## Five remaining audit cases

The candidate covers 191/196 (97.45%) with 119 valid and 72 invalid
results. These are the first refusals in this audit, not a measure
of overall XSD conformance.

| Case | Expected | Remaining issue |
| --- | --- | --- |
| `suntest/xsd003a` | Valid | Recursive complex type through a repeating group |
| `MS-ModelGroups2006-07-15/mgO034` | Valid | Redefinition of an all group as a choice |
| `MS-Schema2006-07-15/schT10` | Valid | Attribute group restriction without self-reference |
| `MS-DataTypes2006-07-15/duration029_1997` | Invalid | Schema-level finalDefault restriction blocks duration assessment |
| `MS-SimpleType2006-07-15/stE071` | Invalid | Fixed value on a union containing IDREFS |

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.98.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/am98-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/am98-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/am98-feed" "-p:RestorePackagesPath=$PWD/obj/am98-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/order-amounts/verify.py $payload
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
$v = "0.57.0-alpha.98.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/am98-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/am98-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/am98-feed" "-p:RestorePackagesPath=$PWD/obj/am98-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/order-amounts/verify.py $payload
```
