# A choice with one required local alternative

18 December 2026. Recorded before implementation on Schema
48046ee4532a3d79e93a1ef5246fcd9061357b1e following the
[post-214 review](../after-214/README.md). Target 0.57 development.
Signed beta.12 remains the release baseline. Keep RC promotion on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.3.2, 3.8.4.1-3 and 3.9.2, 3.9.4.2-3 for local declaration
mapping, choice recognition and particle occurrence bounds. The
[frozen test revision](../audit-97/FREEZE.json) is separate.

Admit one named type used by one global element without a target
namespace. Require one direct choice with explicit minimum one and
maximum two. Its only member must be a directly named local element
with implicit type and occurrence bounds. Each group occurrence consumes
exactly one element of the same declaration. Preserve the existing
[anyType terminal contract](../../choice-anytype-terminals/GUIDE.md)
for values and resource limits.

Keep multiple alternatives, references, nested groups, explicit member
bounds or types, application attributes and other repeated group bounds
outside this change. Preserve the existing non-repeated choice path.

## Implementation

[NativeChoice](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
checks the named type, global owner and sole member before admitting
the repeated group. The compiler retains the required group minimum
and passes its maximum to the terminal declaration. The original
selected-branch checks enforce the count and expanded names.
The API and instance evaluator remain unchanged.

The [tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/RepeatedSingletonChoiceTests.cs)
exercise both native sessions, direct and catalog creation, counts zero
through three, wrong names and namespaces, ordered reads, XML export,
unsupported terminal content, cancellation and excluded schema shapes.

## Local qualification

All 2,445 internal and 32,409 public tests passed without skips. The same
32,409 public tests passed against the restored 0.57.0-alpha.5.local
package. The [verifier](verify.py) checked the archive against the isolated
cache, the library against both source test hosts and the package test
host, and nine Core dependency hashes. A second run reproduced the
[receipt](package-replay.json).

Only mgJ023 gained a valid verdict in 1,597 observations. Reversing that
change recovered the PR 214 audit hash. The other 12 run hashes matched
unchanged. The source and package audit outputs matched. Both sessions
returned 49 expected valid and 26 expected invalid results with 121
refusals across 108 groups. CAT-065 and PT-016 retained their outer
choice compilation refusals. No package was published.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.5.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/choice-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/choice-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/choice-feed" "-p:RestorePackagesPath=$PWD/obj/choice-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/repeated-singleton-choice/verify.py $payload
```
