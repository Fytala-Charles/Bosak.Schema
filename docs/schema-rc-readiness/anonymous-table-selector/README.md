# Unprefixed uniqueness selectors on anonymous qualified tables

19 December 2026. Recorded before implementation on Schema
[ec761e8f](https://github.com/Fytala-Charles/Bosak.Schema/commit/ec761e8f3d0e0a075f606807ad800690f9dfb862)
following [PR 222](https://github.com/Fytala-Charles/Bosak.Schema/pull/222).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.11.2, 3.11.4, 3.11.6.2-3, 3.13.2 and 3.17.2 for identity
paths, XPath namespace defaults and uniqueness. The [frozen fixtures](../audit-97/FREEZE.json)
are separate. In MS-IdentityConstraint2006-07-15/idF028 and idF035,
the selector `.//t` selects no qualified t elements. The fields
`fooNS:row` and `fooNS:col2` resolve to a foreign namespace. No selected
owner needs a field value. Diagnostic copies are excluded from the audit.

Limit the new path to a single xs:unique with local XPath defaults,
an unprefixed descendant selector matching the owner local name and
one prefixed child field in a different namespace. Require a repeated
global owner with an anonymous complex type, a required repeated
qualified string row and an optional unqualified string attribute.
Retain existing table restrictions, including unbounded declared maxima
and runtime limits of 16 owners and 16 total rows. Exclude substitution
members, field wildcards, key constraints and explicit XPath defaults.
Preserve existing named tables and anonymous tables with unqualified rows.

## Implementation

[Reference compilation](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
allows a qualified row under the bounded anonymous table owner.
The [identity compiler](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
checks the owner local name and the foreign field namespace, then
retains the original expanded names. The existing evaluator validates
the whole instance before checking uniqueness. Public APIs are unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NativeRootStringIdentityConsumerTests.cs)
exercise both sessions and both creation routes. Duplicate rows and
multiple rows under a single owner pass with the empty selection.
Missing required rows, bad namespaces, unexpected attributes and nested
content fail validation. Capacity controls cover 16 and 17 owners and
17 total rows distributed over 16 owners.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,489 public tests passed without skips. The same 32,489 public tests
passed against the isolated 0.57.0-alpha.13.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only idF028 and idF035 changed in
1,597 observations. Reversing both verdicts restored the PR 222 audit hash.

The source and package audit hashes matched. Both sessions returned 58
expected valid and 32 expected invalid results. The 106 remaining refusals
across 93 groups include 37 at assembly and 69 at compilation. All
remaining diagnostics matched the post-222 replay.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.13.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/anonselector-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/anonselector-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/anonselector-feed" "-p:RestorePackagesPath=$PWD/obj/anonselector-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/anonymous-table-selector/verify.py $payload
```
