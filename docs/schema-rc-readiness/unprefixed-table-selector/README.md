# Unprefixed uniqueness selectors on qualified tables

19 December 2026. Recorded before implementation on Schema
[dd360310](https://github.com/Fytala-Charles/Bosak.Schema/commit/dd360310550f6ca111844fd1c972b4427f214781)
following [PR 221](https://github.com/Fytala-Charles/Bosak.Schema/pull/221).
Signed beta.12 remains the release baseline. RC promotion stays on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.11.2, 3.11.4, 3.11.6.2-3, 3.13.2 and 3.17.2 for selector
mapping, XPath namespace defaults and uniqueness. The [frozen fixture](../audit-97/FREEZE.json)
is separate. In MS-IdentityConstraint2006-07-15/idF027 the schema
declares a default XML namespace and omits xpathDefaultNamespace.
The selector `.//t` denotes a no-namespace name. It selects none of the
qualified t elements. The prefixed field still resolves to the row
declaration. The earlier prefixed diagnostic copy is a separate control.

Limit the new path to a single xs:unique on the existing named qualified
string table. Require an unprefixed descendant name matching the owner's
local name and a prefixed child name matching the qualified row.
Retain the original selector namespace, validate the entire instance
and enforce 16 owners and 16 total rows even for an empty selection.
Keep explicit XPath defaults, anonymous tables, keys, wildcard fields,
other paths and substitution members outside this extension.

## Implementation

The [identity compiler](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
retains the selector as a no-namespace expanded name and resolves the
field using its own prefix. It verifies the named owner type and row
against the compiled table. The evaluator still validates all qualified
owners and rows before checking uniqueness. Public APIs are unchanged.

[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NativeRootStringIdentityConsumerTests.cs)
exercise both sessions and both creation routes. Duplicate qualified
rows pass with the unprefixed selector and fail with the matching
prefixed selector, with and without a default XML namespace. The tests
also check multiple rows per owner, missing rows, incorrect namespaces,
capacity and excluded XPath forms. The original anonymous owner cases
idF028 and idF035 retain their previous assembly refusals.

## Local qualification

The Release build completed without warnings or errors. All 2,445 internal
and 32,477 public tests passed without skips. The same 32,477 public tests
passed against the isolated 0.57.0-alpha.12.local package. No package was
published.

The [verifier](verify.py) checked the restored archive, both source test
hosts, the package host and nine Core dependencies. A second run reproduced
the [receipt](package-replay.json). Only idF027 changed in 1,597
observations. Reversing that verdict restored the PR 221 audit hash.

The source and package audit hashes matched. Both sessions returned 56
expected valid and 32 expected invalid results. The 108 remaining refusals
across 95 groups include 39 at assembly and 69 at compilation. All
remaining diagnostics matched the post-221 replay.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.12.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/localselector-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/localselector-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/localselector-feed" "-p:RestorePackagesPath=$PWD/obj/localselector-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/unprefixed-table-selector/verify.py $payload
```
