# Per-item type selection inside a direct order

25 December 2026. Scope recorded before implementation against the
[nested buyer package](../nested-buyer/README.md) at 26605794e176f95b5621e928d6ac09f3185f1e5b.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2 through 3.5, 3.8, 3.9 and 3.12 govern attribute uses,
element declarations, derivation, occurrence and type alternatives.
The [order schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/po.xsd)
is separately pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Accept the [existing selector](../item-selection/README.md) in a named
collection following a single simple field and preceding two price
fields and one string. The order can require one string attribute.
Reserve up to 16 descriptions plus the four outer values. Retain the
64-node and 64-attribute ceilings. No buyer, address, inherited order
or assertion support is added to this combination.

## Qualification

The Release build passed 2,532 internal tests and 33,256 public consumer
tests. The isolated package passed the same 33,256 consumer tests.

Four direct order variants now compile. Both a two-item maximum and
an unbounded maximum work with and without a required order id.
Of 126 catalogs, 27 compile and 99 remain unsupported. Both sessions
matched 1,595 observations and 108 exports containing 1,197 typed
values (425 attributes and 772 fields) each. A third item violates the
finite maximum. An unbounded collection accepts 16 descriptions and
returns Unsupported at 17. Empty collections, missing descriptions
and descriptions conflicting with a short item are invalid.

All 1,597 frozen outcomes are unchanged. The [six remaining cases](../nested-buyer/README.md#six-remaining-audit-cases)
still include the complete purchase order. Buyer and collection controls
qualify their respective shapes independently. Combining them requires
a separate check of the expanded representation limits.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.93.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/oi93-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/oi93-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/oi93-feed" "-p:RestorePackagesPath=$PWD/obj/oi93-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/order-items/verify.py $payload
```
