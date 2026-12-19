# Bounded repetition of a named choice

19 December 2026. Recorded before implementation on Schema
[576ad2ac](https://github.com/Fytala-Charles/Bosak.Schema/commit/576ad2acdde24d77adb32865f75b60b48d78b1ef)
following the [choice investigation](../repeated-choice-review/README.md).

## Adoption and scope

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.3.2, 3.7.2, 3.8.4, 3.8.6.1, 3.8.6.3-4, 3.9.4 and 3.9.6.1
for element and group declarations, references, choice validation, unique
attribution and occurrence bounds. The retained Structures SHA-256 is
5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a.
The [fixture freeze](../audit-97/FREEZE.json) is separate from adoption.

Limit this 0.57 development change to one named choice and one global
element with an anonymous type in a schema with a target namespace and
qualified local elements. Its sole group reference has a positive minimum
and a finite maximum from 2 through 16, using the existing scalar sequence
limit. Each occurrence selects one of two distinct required local elements
of implicit type. Preserve declaration identity, document order and
existing terminal restrictions on attributes and descendants. Exclude
optional, unbounded, nested, ambiguous and typed alternatives. Preserve
ordinary choices, repeated records, sequence and all groups.

Target particlesEc016 and particlesEc033. Signed beta.12 remains the release
baseline. RC promotion stays on hold.

## Implementation

The [group resolver](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
retains the owner, compositor and reference bounds together. The
[nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
reserves space using the reference maximum. The
[choice evaluator](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
checks the total count and matches each expanded name against the two
original declarations. Each terminal still has bounds of one. No public
API changed.

The [consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/RepeatedNamedChoiceTests.cs)
check direct and catalog creation, alternating and repeated names, ordering,
namespace matching, unsupported content, compilation boundaries and
the 16-child limit. The [identity tests](../../../tests/Bosak.Schema.Tests/NativeModelGroupsIdentityTests.cs)
check declaration reuse across distinct nodes and disposal of the input.

## Local qualification

The Release build completed with zero warnings and errors. All 45 focused
tests passed. The full run passed 2,448 internal and 32,549 public tests.
The isolated 0.57.0-alpha.17.local package passed all 32,549 public tests
again. Neither run skipped tests. No package was published.

The [verifier](verify.py) checked both source hosts, the restored package,
its consumer host and nine signed Core dependencies. Two runs verified
the [receipt](package-replay.json) and identical archive hash. Only
particlesEc016 and particlesEc033 changed across 1,597 consumer results.
Both sessions also passed 38 model group checks and 430 choice observations,
including 86 assessments against the original repeated choice schemas.
The source and package audit hashes matched. The frozen audit now has
63 expected valid results, 36 expected invalid results and 97 refusals
across 84 groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.17.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ecgroup-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ecgroup-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ecgroup-feed" "-p:RestorePackagesPath=$PWD/obj/ecgroup-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/repeated-named-choice/verify.py $payload
```
