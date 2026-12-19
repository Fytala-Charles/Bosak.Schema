# Required references to named all groups

19 December 2026. Recorded before implementation on Schema
[5e6a4236](https://github.com/Fytala-Charles/Bosak.Schema/commit/5e6a42369d5ab357a85d5417ad6150721a7bd1c2)
following the [model group review](../model-group-review/README.md).

## Adoption and scope

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.3.2, 3.7.2, 3.8.4, 3.8.6.1-4 and 3.9.4 for declarations,
group references, all-group validation, particle constraints and occurrence
bounds. The retained Structures SHA-256 is
5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a.
The [fixture freeze](../audit-97/FREEZE.json) is separate from adoption.

Limit this 0.57 development change to one named all group in a qualified
schema, referenced exactly once as the sole content of an anonymous
global element type. Admit 1 to 16 distinct required local elements
with implicit types and qualified names. Permit a second bare global
element. Keep optional or repeated references, nested groups, unused
all definitions, wildcards, typed members and choice groups outside
this profile. Preserve existing sequence handling and direct all rules.
Target particlesEa009 and particlesEa016. Both originals should compile
and return Invalid because a required member is missing.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Implementation

The [group resolver](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
checks the expanded reference name and binds the definition to the original
anonymous type. The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
passes that owner's original compositor to the
[all compiler](../../../src/Bosak.Schema/Assessment/NativeAll.cs).
Members retain their source namespace context. No public API changed.

The [consumer controls](../../../tests/Bosak.Schema.PublicConsumer.Tests/NamedAllGroupTests.cs)
cover both orders, missing and duplicate children, unknown names, wrong
namespaces, unresolved references, excluded shapes and capacity.
The [identity tests](../../../tests/Bosak.Schema.Tests/NativeModelGroupsIdentityTests.cs)
check qualified declarations in reverse order and disposal of the input.

## Local qualification

The Release build completed with zero warnings and errors. All 23 focused
tests passed. The full run passed 2,447 internal and 32,528 public tests.
The isolated 0.57.0-alpha.16.local package passed all 32,528 public tests
again. Neither run skipped tests. No package was published.

The [verifier](verify.py) checked both source hosts, the restored package,
its consumer host and nine signed Core dependencies. Two runs verified
the [receipt](package-replay.json) and identical archive hash. Only
particlesEa009 and particlesEa016 changed across 1,597 consumer results
and the 38 model group checks. Both sessions compiled the two original
schemas and rejected their incomplete instances. The source and package
audit hashes matched. The frozen audit now has 61 expected valid results,
36 expected invalid results and 99 refusals across 86 groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.16.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/namedall-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/namedall-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/namedall-feed" "-p:RestorePackagesPath=$PWD/obj/namedall-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/named-all-group/verify.py $payload
```
