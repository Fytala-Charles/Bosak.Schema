# Optional string attributes in keys and references

19 December 2026. Recorded before implementation on Schema
[e173e947](https://github.com/Fytala-Charles/Bosak.Schema/commit/e173e947f48e6d90928ded3b3ee675c6ac3cd8e6).

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.2.4, 3.4.5.1, 3.5.4, 3.11.2, 3.11.4 and 3.11.6.2-3.
Bind a single local string field by name. A missing key field fails,
a missing unique field supplies no tuple, and an omitted fixed reference
attribute supplies its schema value. Preserve supplied fixed-value checks.
Keep the existing occurrence budgets and restrict new shapes to non-nillable
anonymous empty owners without namespaces. Exclude general defaults,
arbitrary paths, substitution and other types.

The [frozen inputs](../audit-97/FREEZE.json) are separate from adoption.
Target MS-IdentityConstraint2006-07-15 cases idG003, idH010 and idK004.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Implementation

[Reference compilation](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
retains the single-owner and paired occurrence budgets. The
[identity compiler](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
binds the declared field by expanded name. A key may use either of two
optional strings. In a pair the reference comes first in the sequence.
The target can have two optional strings, or the reference can have one
fixed string followed by a single-attribute key owner.
[Nested assessment](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
records the supplied value on its original owner. No public API changed.

The [consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NativeRootStringIdentityConsumerTests.cs)
cover absent and duplicate fields, unrelated values, unbound paths,
omitted and conflicting fixed values, lookup failures and readback.

## Local qualification

The Release build completed with zero warnings and errors. The 397 focused
tests passed, including named row regression coverage. All 2,445 internal
and 32,502 public tests passed without skips. The isolated local package
passed the same 32,502 public tests. No package was published.

The [verifier](verify.py) checked both source hosts, the restored package,
its consumer host and nine signed Core dependencies. Two runs verified
the [receipt](package-replay.json) and identical archive hash. Only idG003
and idH010 (invalid) and idK004 (valid) changed in 1,597 results since
PR 223. Both sessions agree. The frozen audit now has 59 expected valid
and 34 expected invalid results. The 103 remaining refusals across 90
groups include 37 at assembly and 66 at compilation.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.14.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/attr-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/attr-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/attr-feed" "-p:RestorePackagesPath=$PWD/obj/attr-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/attribute-key-references/verify.py $payload
```
