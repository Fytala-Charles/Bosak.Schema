# Nested buyer choice in a direct order

25 December 2026. Scope recorded before implementation against the
[wrapper review](../order-wrapper-review/README.md) at e363014f28485bd43cda32bf35b2df00a5ec4a84.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2 through 3.5, 3.8 and 3.9 cover attribute uses, element
declarations, complex types, sequence and choice validation and particle
occurrence. The [order schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/po.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to one root without a target namespace. Its named
sequence begins with one required local element using the existing
[sequence or scalar choice](../buyer-choice/README.md), followed by
four required scalar fields. Allow one required string attribute or
none. Reserve the longest branch within the existing scalar budget.
Addresses, item collections, extensions and assertions remain outside
this step.

## Qualification

The Release build passed 2,531 internal tests and 33,256 public consumer
tests. The isolated package passed the same 33,256 consumer tests.
Only `direct/0/choice/0/none` and `direct/1/choice/0/none` changed
compilation outcome. These represent orders without an id declaration
and orders with a required id. Of 126 catalogs, 23 compile and 103
remain unsupported. Each session checks 1,575 observations and 88
exports containing 897 typed values (255 attributes and 642 fields).
The extra probes cover a middle name, missing last name, mixed branches
and repeated companies.

## Six remaining audit cases

All 1,597 frozen outcomes are unchanged. The 196-case audit covers
118 valid and 72 invalid cases (96.9%). These are the first refusals.
Later conditions may still block the original cases.

| Case | Expected | Stage | Current limit |
| --- | --- | --- | --- |
| `Assert/assert_019` | Valid | Compilation | Product extension needs a bare element-only sequence. The complete order also needs addresses, items and inherited assertions. |
| `suntest/xsd003a` | Valid | Compilation | A repeating group refers back to the root and requires a recursive complex type. |
| `MS-ModelGroups2006-07-15/mgO034` | Valid | Assembly | The group redefinition changes an all group to a choice. |
| `MS-Schema2006-07-15/schT10` | Valid | Assembly | The attribute group is restricted without a self-reference. It makes att2 required with a fixed value of bar. |
| `MS-DataTypes2006-07-15/duration029_1997` | Invalid | Assembly | The schema attribute `finalDefault="restriction"` blocks assessment before the duration `P1Y2M3DT` is checked. |
| `MS-SimpleType2006-07-15/stE071` | Invalid | Compilation | A fixed value of `a b` uses a union of gYearMonth, IDREFS and long. Identity-containing value constraints remain unsupported. |

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.92.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/nb92-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/nb92-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/nb92-feed" "-p:RestorePackagesPath=$PWD/obj/nb92-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/nested-buyer/verify.py $payload
```
