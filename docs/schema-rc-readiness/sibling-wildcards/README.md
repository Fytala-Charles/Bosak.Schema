# Sibling exclusions in ordered and unordered wildcard particles

19 December 2026. Pre-implementation adoption against
e9cee760fba88e9d28bbbbc5be42b55403779d45 following the
[sibling wildcard investigation](../sibling-wildcard-review/README.md).

Use the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.6, 3.4.4.4, 3.8.4, 3.8.6, 3.9.4, 3.9.6, 3.10.2 and
3.10.4 for substitution membership, particle attribution, sequence
and all validation, occurrence bounds and wildcard exclusions.
The [wild074 interleave adoption](../WILD074-SIBLING-ADOPTION.md)
and original fixture revisions remain separate evidence.

Limit this change to a named no-namespace type with three singleton
string particles followed in the schema by a skip wildcard excluding
##definedSibling. In a sequence the three particles and at least one
wildcard child are required. In an all group all four are optional.
Count the wildcard separately and preserve the existing 16-child
assessment budget and text-only skipped leaves. Exclude general
QName lists, other namespace constraints and nested skipped content.

## Behavior

For wild071, A can take the place of a in the first position. Once b
and c have matched, another A cannot satisfy the wildcard. The required
tail rejects an early extra child or an empty tail. For wild072 the
declared children can appear in any order, with unrelated children
before, between or after them. Repeating a, or supplying a and A in
either order, exceeds the same particle maximum. The exclusion set
uses expanded names, so a foreign b can match the wildcard.

The wildcard maximum accepts 1 through 16 or the literal unbounded.
A finite occurrence violation within the 16-child budget is Invalid.
More than 16 total children is Unsupported. The public tests check
both creation modes, original XML and string values in document order.
The skipped leaf path retains its existing limits on application
attributes and descendants.

## Diagnostic matrix

Both sessions agree on all 576 observations. The first implementation
step changed only wild071 in the frozen audit. The second added wild072.
The original and bounded wildcard variants now reach assessment in all
three declaration forms from the investigation.

| Newly assessed controls | Valid | Invalid |
| --- | ---: | ---: |
| Sequence | 31 | 65 |
| All | 61 | 35 |

The remaining 384 observations retain their previous outcomes.
Explicit name lists and disjoint namespace variants still refuse
compilation. The closed and interleaved controls are unchanged.

## Qualification

The Release build had no warnings or errors. All 2,451 internal tests
and 32,619 public consumer tests passed. The isolated local package
0.57.0-alpha.23.local passed the same 32,619 consumer tests. Neither
run skipped tests. No package was published.

The [verifier](verify.py) reproduced the [package receipt](package-replay.json)
and matched the restored package assembly to both test hosts and the
source build. Nine Core dependencies match signed beta.12. The source
and package audits have identical hashes. Two runs found only four
changes across 1,597 results since PR 231. The earlier 1,730 controls
retained their outcomes alongside the 576 sibling wildcard checks.
The frozen audit has 71 expected valid results, 44 expected invalid
results and 81 refusals across 75 groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.23.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/sibl-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/sibl-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/sibl-feed" "-p:RestorePackagesPath=$PWD/obj/sibl-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/sibling-wildcards/verify.py $payload
```
