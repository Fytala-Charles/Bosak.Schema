# Exactly two local integers in a single-member all group

18 December 2026. Recorded before implementation on Schema
[900f3eaa](https://github.com/Fytala-Charles/Bosak.Schema/commit/900f3eaad3d1be6d80050feb072ab21f7fe7ce92)
following [PR 215](https://github.com/Fytala-Charles/Bosak.Schema/pull/215).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.3.2, 3.8.4.1.3, 3.8.6.2 and 3.9.4 for local declarations,
all groups and particle counts. The separate [fixture revision](../audit-97/FREEZE.json)
includes RestrictionOfComplexTypes/s3_4_6ii01. Its only child falls
short of the required two despite the source comment describing excess.

Limit admission to a target namespace with one global root using one
named complex type. Require a single all group with default bounds and
one unqualified local element of built-in xs:integer with minimum and
maximum both two. Exclude extra schema attributes, explicit group bounds,
other members, references, open content and other types from this change.
Retain existing numeric and resource limits. No general type restriction
or derivation support is implied.

## Implementation

[NativeAll](../../../src/Bosak.Schema/Assessment/NativeAll.cs) keeps both
bounds on the original local declaration. The existing all evaluator
checks the count and validates each integer separately. Public APIs
and the evaluator are unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/SingletonAllCountTests.cs)
exercise both sessions and both creation routes, counts zero through
three, expanded names, invalid integers, physical order, XML export,
cancellation and excluded schema shapes.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,414 public tests passed without skips. The same 32,414 public tests
passed against the isolated 0.57.0-alpha.6.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only s3_4_6ii01 changed in 1,597
observations. Reversing that verdict restored the PR 215 audit hash.

The source and package audit hashes matched. Both sessions returned 49
expected valid and 27 expected invalid results. The 120 remaining refusals
across 107 groups include 50 at assembly and 70 at compilation. Each
retained its expectation, stage, code and diagnostic message from the
[earlier inventory](../after-214/cases.csv).

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.6.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/allpair-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/allpair-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/allpair-feed" "-p:RestorePackagesPath=$PWD/obj/allpair-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/singleton-all-count/verify.py $payload
```
