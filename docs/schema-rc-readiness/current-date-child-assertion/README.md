# Current date compared with a required date child

21 December 2026. Pre-implementation scope based on the
[QName candidate](../qname-attribute-assertions/README.md)
at 2abc6eeb8db15ba5b07eea449dec1ac163651cfe and main at bd70b6cdd289acb6620ee3f1e0209c24cd217b51.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4 and 3.13 for typed child values, complex type validity and assertion evaluation.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the extension to current-date() gt child on a no-namespace
root with a single required, non-nillable local xs:date child and
no application attributes. Reuse the existing date comparison and
assessment context. No new date parsing, general XPath evaluation,
nested owners or system clock access.

## Implementation and tests

The compiler binds the assertion to the required child name and delegates
the reversed comparison to the existing strict date comparator. Assessment
reads the typed date and uses the caller's context on each call. The tests
reuse both sessions across midnight on leap day, exercise explicit and
implicit offsets, read the typed value and check XML export. Missing,
repeated or malformed values fail. Unsupported controls cover different
operators, other child names, namespace mismatches and optional, repeated
or nillable declarations.

## Six assertion cases

The [replay](verify.py) records [32 observations across 23 schemas](review.json).
It verifies both public sessions and captures the first native profile
exception separately. Modified variants are diagnostic controls. The
original audit inputs and historical receipts remain unchanged.

| Case | Finding |
| --- | --- |
| d4_3_15v13 | The original and inline type accept the original and earlier dates and reject a future date and a malformed date. Removing the assertion admits the future date. |
| d4_3_15ii32 | Bounding the particles exposes recursive types. Removing the assertion alone retains the occurrence refusal. |
| vc_005 | Removing lowercase maxversion alone lets the parity assertion reject 301. Removing lowercase minversion alone does not permit compilation. Removing both controls and the assertion admits 301. |
| assert_016 | Removing the assertion facet exposes the base attribute restriction. Removing both assertions still leaves that restriction. |
| assert_026 | Removing annotations exposes the structural assertion grammar. Removing both assertions and the notes admits the original instance. |
| assert_015 | Integer extension attributes block all four variants, including the bounded and assertion-free controls. |

Next review the treatment of foreign metadata on xs:totalDigits in
[conditional inclusion](../../../src/Bosak.Schema/Assessment/NativeConditionalInclusion.cs).
Keep minVersion and maxVersion case-sensitive. Test a value beyond
three digits as well as odd and even values to distinguish suppression
of the facet from ignoring an unknown metadata attribute.

## Qualification

The audit now has 96 expected valid results, 62 expected invalid
results and 38 compiler refusals. The verifier restores the former
d4_3_15v13 refusal in memory and checks the [previous audit digest](../qname-attribute-assertions/package-replay.json).
All other 1,596 outcomes across 13 frozen runs match. Historical
control matrices remain unchanged.

Release built with zero warnings and errors. All 2,462 internal and
32,929 public tests passed. The isolated package passed the same
32,929 public tests. No tests were skipped. The feed and restored
archive matched, all test hosts used the packaged assembly and all
nine Core hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.51.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/dca-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/dca-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/dca-feed" "-p:RestorePackagesPath=$PWD/obj/dca-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/current-date-child-assertion/verify.py $payload
```
