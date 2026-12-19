# One level of nested choices in a named group

19 December 2026. Recorded before implementation on Schema
[14a91fba](https://github.com/Fytala-Charles/Bosak.Schema/commit/14a91fba774fc7ebea49577665e572b33abe92f0)
following the [nested choice investigation](../nested-choice-review/README.md).

## Adoption and scope

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.3.2, 3.7.2, 3.8.4, 3.8.6.1, 3.8.6.3-4, 3.9.4 and 3.9.6.1
for declarations, group references, choice validation, unique attribution
and particle bounds. The retained Structures SHA-256 is
5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a.
Reuse the existing scalar validators for
[XSD 1.1 Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.3 and 3.4. The [fixture freeze](../audit-97/FREEZE.json)
is separate from adoption.

Limit this 0.57 development change to one global element with an anonymous
type and a single required reference to one named choice. Admit two
nonempty inner choices with at most 16 distinct unqualified local elements
in total. Each reference, inner choice and member must occur exactly
once when selected. Admit explicit built-in date, boolean, int and string
types. Preserve the existing namespace policy, original declarations and
scalar semantics. Exclude deeper nesting, mixed particles, optional or
repeated members, competing names, wildcards and value constraints.

Target MGroup/particles00203m1. The supplied date should pass and the
two-child instance should fail assessment. Signed beta.12 remains the
release baseline. RC promotion stays on hold.

## Implementation

The [group resolver](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
validates each inner choice and retains the original local declarations
in source order. The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
passes them to the [scalar choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs).
The existing compiler checks competing names and resolves types in the
original namespace context. No public API changed.

The [consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NestedTypedChoiceTests.cs)
check scalar readback, original XML, invalid instances, combined capacity,
competing names and unsupported shapes. The
[identity tests](../../../tests/Bosak.Schema.Tests/NativeModelGroupsIdentityTests.cs)
check declaration and type identity, assessment origin and disposal.

## Local qualification

The Release build completed with zero warnings and errors. All 66 focused
tests passed. The full run passed 2,451 internal and 32,567 public tests.
The isolated 0.57.0-alpha.18.local package passed all 32,567 public tests
again. Neither run skipped tests. No package was published.

The [verifier](verify.py) checked both source hosts, the restored package,
its consumer host and nine signed Core dependencies. Two runs verified
the [receipt](package-replay.json) and identical archive hash. Only the
two particles00203m1 cases changed across 1,597 consumer results. Both
sessions also passed 38 model group checks, 430 repeated choice checks
and 224 nested choice observations. The source and package audit hashes
matched. The frozen audit now has 64 expected valid results, 37 expected
invalid results and 95 refusals across 83 groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.18.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/nestgroup-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/nestgroup-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/nestgroup-feed" "-p:RestorePackagesPath=$PWD/obj/nestgroup-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/nested-typed-choice/verify.py $payload
```
