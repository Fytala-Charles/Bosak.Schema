# Uniqueness of optional string attributes

18 December 2026. Recorded before implementation on Schema
[f08efffd](https://github.com/Fytala-Charles/Bosak.Schema/commit/f08efffd55cd660b3ceb349983e6d641d7f97b92)
following [PR 218](https://github.com/Fytala-Charles/Bosak.Schema/pull/218).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.11.1, 3.11.2 and 3.11.4 clauses 4.1 and 4.2 for identity
constraint mapping and qualification, and [Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.3.1 for string values. The [frozen fixture revision](../audit-97/FREEZE.json)
is separate. The original MS-IdentityConstraint2006-07-15/idF001 uses
xs:unique on .//uid with field @val. Its four values are distinct.

Extend the local attribute path to a single xs:unique in a schema
without a target namespace. Require one repeated global reference with
unbounded maximum in a root sequence. The selected owner must be
non-nillable with an anonymous empty complex type and one optional
unqualified local xs:string attribute. Keep existing capacity and XPath
limits. Exclude value constraints, wildcards, substitutions, custom XPath
defaults and additional fields from this change.

Only present attributes participate in uniqueness. Empty strings count
as values. Compare parsed strings ordinally within each document.
Preserve the existing key requirement for a present field and its
separate nillable owner support.

## Implementation

[Catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
and [direct compilation](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
recognize the same local attribute constraint. The [identity compiler](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
checks the selector and attribute against their declarations. It retains
the constraint category so the existing evaluator can skip missing fields
for uniqueness and require them for keys. The public API is unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/OptionalStringAttributeUniqueTests.cs)
exercise both native sessions, direct and catalog creation, missing
and empty attributes, duplicate values, character references, value
reads, XML export, recovery, cancellation and excluded shapes. The
existing 16-owner limit applies even when all attributes are absent.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,431 public tests passed without skips. The same 32,431 public tests
passed against the isolated 0.57.0-alpha.9.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only idF001 changed in 1,597
observations. Reversing that verdict restored the PR 218 audit hash.

The source and package audit hashes matched. Both sessions returned 51
expected valid and 29 expected invalid results. The 116 remaining refusals
across 103 groups include 47 at assembly and 69 at compilation. All
remaining diagnostics matched the post-218 replay.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.9.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/attrunique-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/attrunique-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/attrunique-feed" "-p:RestorePackagesPath=$PWD/obj/attrunique-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/optional-string-attribute-unique/verify.py $payload
```
