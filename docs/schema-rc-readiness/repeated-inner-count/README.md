# Even counts of repeated inner elements

20 December 2026. Pre-implementation adoption against
e1cfe9708ad353570f5c9890940540c6e624e2f7 following
the [assert004 investigation](../assert004-review/README.md).

Adopt the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.8.4, 3.9.4, 3.13.4.1 and 3.13.6.2 for sequence attribution,
occurrence and assertions. Use the [14 December 2010 XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
sections 3.2.1.1, 3.4 and 3.5 for child selection, arithmetic and comparisons
and the [same revision of Functions and Operators](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/)
for fn:count, numeric-mod and numeric-equal. The [inner assertions](../ASSERT005-ASSERTION-ADOPTION.md)
retain their original scope. The W3C fixture revision
7bc3365c652a322f3d762021b3879eb92dae7e30 is separate evidence.

Restrict admission to one count of the actual unqualified direct child
on the existing bounded inner series. Accept the original mod 2 = 0
and equivalent mod 2 eq 0 forms with an empty assertion namespace.
Ignore the Saxon message as diagnostic metadata. Preserve required
nonempty content, independent inner constraints, the three-owner and
16-leaf budgets. Exclude general XPath, other thresholds, arbitrary
foreign attributes and general repeated groups.

## Behavior

The compiler resolves the reference name and requires a match with the
unprefixed count argument. Repetition may be on the sequence or on its
only reference. After validation, every direct element has matched that
one particle. Counting the direct elements therefore implements the
assertion without including descendants, comments or whitespace.

In assert004 the two-child instance passes and the three-child instance
fails. An empty sequence violates the minimum. Four children exceed the
representation limit and return Unsupported. Two owners may each contain
four b descendants. Five split across two a elements in either owner
violate that owner's assertion. Removing the inner assertion leaves
the outer check in force.

Of the [1,200 investigation observations](../assert004-review/README.md)
per session, 480 reach assessment for the first time across 24 schemas.
There are 168 valid, 240 invalid and 72 unsupported assessments in that
subset. The other 720 observations retain their results, including the
wrong-name controls and singleton variants.

## Qualification

The Release build completed without warnings or errors. All 2,451 internal
and 32,674 public consumer tests passed. The isolated local package
0.57.0-alpha.26.local passed the same 32,674 consumer tests. No tests
were skipped. Nothing was published.

The [verifier](verify.py) reproduced the [package receipt](package-replay.json)
and matched both test hosts and the Release assembly. Nine Core dependencies
match signed beta.12. Across 1,597 results only the two assert004 instances
changed since PR 234. All 3,674 earlier controls retained their outcomes.
The frozen audit has 74 expected valid results, 48 expected invalid results
and 74 refusals across 71 groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.26.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/a4-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/a4-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/a4-feed" "-p:RestorePackagesPath=$PWD/obj/a4-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/repeated-inner-count/verify.py $payload
```
