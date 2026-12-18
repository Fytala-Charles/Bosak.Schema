# Uniqueness of repeated string values

18 December 2026. Recorded before implementation on Schema
[f14fa436](https://github.com/Fytala-Charles/Bosak.Schema/commit/f14fa4360c26485ef77a5c572867c0b91e888d1c)
following [PR 217](https://github.com/Fytala-Charles/Bosak.Schema/pull/217).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.11.1, 3.11.2 and 3.11.4 for selector and field mapping and
uniqueness, and [Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.3.1 for string values. The [frozen fixture revision](../audit-97/FREEZE.json)
is separate. In MS-IdentityConstraint2006-07-15, idL001 has four
distinct strings and idL002 repeats the value 11.

Extend the existing local string self-field path to one xs:unique
constraint on a root without a target namespace. Require an inline
complex type with a single sequence referencing an unbounded global
xs:string element. The selector must be .// followed by its unqualified
name and the field must be a single dot. The selected element has simple
content, so all matches are direct children in this shape.

Keep local XPath defaults and the existing limits on identity paths,
values and occurrences. Exclude nillable declarations, default or fixed
values, substitution members and instance type overrides from this
extension. Preserve whitespace and compare strings ordinally within
one document. Empty strings participate in uniqueness. Preserve key
semantics for xs:key and the separate typed anyType route.

## Implementation

[Catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
and [direct compilation](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
recognize the same local string constraint. The [identity compiler](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
checks the selector against the resolved reference and checks nillability
and value constraints on the global declaration. It retains the constraint
category for the existing per-document string comparison. The public API
and evaluator are unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/StringSelfUniqueTests.cs)
exercise both native sessions, direct and catalog creation, distinct and
duplicate strings, whitespace, comments, character references, empty
values, ordered reads, XML export, recovery, cancellation and exclusions.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,425 public tests passed without skips. The same 32,425 public tests
passed against the isolated 0.57.0-alpha.8.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only idL001 and idL002 changed in
1,597 observations. Reversing both verdicts restored the PR 217 audit hash.

The source and package audit hashes matched. Both sessions returned 50
expected valid and 29 expected invalid results. The 117 remaining refusals
across 104 groups include 48 at assembly and 69 at compilation. All
remaining diagnostics matched the post-217 replay.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.8.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/unique-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/unique-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/unique-feed" "-p:RestorePackagesPath=$PWD/obj/unique-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/string-self-unique/verify.py $payload
```
