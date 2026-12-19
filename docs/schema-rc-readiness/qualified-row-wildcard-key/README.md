# Wildcard key fields on qualified string rows

18 December 2026. Recorded before implementation on Schema
[78ebc727](https://github.com/Fytala-Charles/Bosak.Schema/commit/78ebc72793d3dcd4d0a23bb6ad544f3337eb39ff)
following [PR 219](https://github.com/Fytala-Charles/Bosak.Schema/pull/219).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.11.1, 3.11.2 and 3.11.4 for selector and field mapping,
field cardinality and key satisfaction, and [Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.3.1 for string values. The [frozen fixture revision](../audit-97/FREEZE.json)
is separate. In MS-IdentityConstraint2006-07-15, idL033 has distinct
keys and idL037 repeats a key. The diagnostic copies used after PR 219
are excluded from the audit.

Admit a single xs:key with a prefixed descendant selector and a bare
child wildcard field on the existing bounded qualified table shape.
Require a named owner type with one qualified required repeated local
xs:string row, one optional unqualified string attribute and no other
child declarations. The root sequence references the repeated global
owner. Both maxima must be unbounded. Preserve the existing runtime
limits of 16 owners and 16 total rows.

Bind the wildcard to the sole eligible row declaration. Exclude
substitution members, ambiguous owner and row names, nillability,
XPath default overrides, namespace wildcards and other field paths
from this extension. Each selected owner must supply exactly one row.
Attributes do not participate. Compare parsed strings ordinally within
one document. Preserve the separate xs:unique behavior.

## Implementation

[Catalog assembly](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
and [direct compilation](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
recognize the same bounded qualified table. The [identity compiler](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
resolves the selector against the owner and defers the wildcard until
it can inspect the compiled table. It then binds the original row name.
The existing evaluator rejects missing, multiple and duplicate key
values. The public API and evaluator are unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NativeRootStringIdentityConsumerTests.cs)
exercise both native sessions, direct and catalog creation, distinct and
duplicate strings, empty strings, whitespace, missing and multiple rows,
namespace mismatches, exclusions and the owner and row ceilings.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,447 public tests passed without skips. The same 32,447 public tests
passed against the isolated 0.57.0-alpha.10.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only idL033 and idL037 changed in
1,597 observations. Reversing both verdicts restored the PR 219 audit hash.

The source and package audit hashes matched. Both sessions returned 52
expected valid and 30 expected invalid results. The 114 remaining refusals
across 101 groups include 45 at assembly and 69 at compilation. All
remaining diagnostics matched the post-219 replay.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.10.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/wildkey-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/wildkey-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/wildkey-feed" "-p:RestorePackagesPath=$PWD/obj/wildkey-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/qualified-row-wildcard-key/verify.py $payload
```
