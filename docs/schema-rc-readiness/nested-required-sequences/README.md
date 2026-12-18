# Required nested sequences

18 December 2026. Recorded before implementation on Schema
[47c94637](https://github.com/Fytala-Charles/Bosak.Schema/commit/47c946371dd8fb85280dca13d515a97f9a327586)
following [PR 216](https://github.com/Fytala-Charles/Bosak.Schema/pull/216).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.3.2, 3.8.4.1.1 and 3.9.4 for local declarations, sequence
concatenation and particle counts. The [frozen fixture](../audit-97/FREEZE.json)
is separate. In MS-ModelGroups2006-07-15/mgN002 the original instance
omits the last required element e6. The [earlier diagnostic](../after-214/README.md)
used a modified schema. Qualification must use the original.

Limit the new path to one global root using one named complex type
without a target namespace. Require nonempty sequences with default
bounds at every level, at most three sequence levels including the outer
group, and up to 16 distinct required local elements with implicit type.
Preserve existing terminal content and resource limits. Exclude explicit
bounds, references, named group uses, other compositors, extra attributes
and typed members from the extension. These are implementation limits.

Each sequence occurs exactly once. Concatenate its original element
declarations in source order without copying or reparenting them.
Optional or repeated groups would require tracking group boundaries.

## Implementation

[NativeModelGroups](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
visits the required sequence tree in document order, retaining the original
XElement for each declaration. It checks cancellation per member and
applies a shared count across all branches. Named group resolution and
the existing sequence evaluator are unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NestedRequiredSequenceTests.cs)
exercise both native sessions, direct and catalog compilation, ordered
reads, export, omitted and duplicate children, cross-group swaps, wrong
namespaces, terminal content limits, cancellation and excluded shapes.
Capacity controls compile 16 leaves and refuse 17.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,420 public tests passed without skips. The same 32,420 public tests
passed against the isolated 0.57.0-alpha.7.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only mgN002 changed in 1,597
observations. Reversing that verdict restored the PR 216 audit hash.

The source and package audit hashes matched. Both sessions returned 49
expected valid and 28 expected invalid results. The 119 remaining refusals
across 106 groups include 50 at assembly and 69 at compilation. All
remaining diagnostics matched the post-216 replay.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.7.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/nestseq-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/nestseq-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/nestseq-feed" "-p:RestorePackagesPath=$PWD/obj/nestseq-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/nested-required-sequences/verify.py $payload
```
