# Qualified string row field paths

19 December 2026. Recorded before implementation on Schema
[868feed2](https://github.com/Fytala-Charles/Bosak.Schema/commit/868feed2002b97d2cc349a9da1211a72a1b41415)
following [PR 220](https://github.com/Fytala-Charles/Bosak.Schema/pull/220).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.11.2, 3.11.4 and 3.11.6.2-3 for mapping, field cardinality,
key and uniqueness comparisons and the selector and field XPath subsets.
Use [Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.3.1 for string values. The [fixture revision](../audit-97/FREEZE.json)
is separate. Diagnostic copies from the post-220 review do not count.

Extend the [bounded qualified table](../qualified-row-wildcard-key/README.md)
only for a prefixed descendant owner selector and one qualified string
row declaration. The named owner has no other child declarations or
substitution members. Its row is a terminal and cannot share its name.
The child and descendant steps therefore reach the same string rows.
Retain the 16-owner and 16-total-row limits, single-field cardinality,
local XPath defaults and per-document comparison.

| Original | Constraint | Field | Expected |
| --- | --- | --- | --- |
| idL012 | unique | `*` | Invalid |
| idL015 | unique | `myNS:*` | Invalid |
| idL029 | key | `child::myNS:row` | Valid |
| idL030 | key | `.//myNS:row` | Valid |
| idL038 | key | `myNS:*` | Valid |

The previous WildcardKeyExclusions case for `t:*` becomes a positive
binding control. Keep foreign and unbound wildcard prefixes unsupported.
Do not generalize to arbitrary paths, open tables, attribute wildcards
or anonymous owner types. The earlier qualification remains historical.

## Implementation

The [identity compiler](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
resolves wildcard prefixes in the field's namespace context. It checks
the namespace against the selector and verifies the owner and its single
qualified row against the compiled table. Named key steps must resolve
to that row. The original constraint category determines whether a key
or uniqueness check applies. Public APIs and the evaluator are unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NativeRootStringIdentityConsumerTests.cs)
exercise both native sessions, direct and catalog creation, distinct and
duplicate strings, whitespace, missing and multiple rows, capacity,
foreign and unbound prefixes, and excluded field expressions.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,461 public tests passed without skips. The same 32,461 public tests
passed against the isolated 0.57.0-alpha.11.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only the five listed cases changed
in 1,597 observations. Reversing them restored the PR 220 audit hash.

The source and package audit hashes matched. Both sessions returned 55
expected valid and 32 expected invalid results. The 109 remaining refusals
across 96 groups include 40 at assembly and 69 at compilation. All
remaining diagnostics matched the post-220 replay.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.11.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/rowpath-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/rowpath-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/rowpath-feed" "-p:RestorePackagesPath=$PWD/obj/rowpath-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/qualified-row-field-paths/verify.py $payload
```
