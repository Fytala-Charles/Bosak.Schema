# Recursive choice width

26 December 2026. Recorded before implementation at
01797e6e89e60c33adb6fa808f8039576fdd9da7.

## Specification and scope

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.4, 3.8, 3.9 and 4.2.2 govern declarations, complex
types, choice, particles and inclusion. [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4 covers derived integer types. The existing
[recursive int choice](../recursive-int-choice/README.md) retains the
[fixture](../xslt-beta12/plan.json) from 8430f069f86a9b903d3e5d9508267bdaaf3ce770.

Adopt only the [four-level, 18-element trial](../recursive-capacity-review/README.md).
Count the root, all local containers and all leaves together. The
nineteenth element or fifth level returns Unsupported for capacity.
Keep the three-step node path contract, the general sequence limit,
query atom limits and all other schema shapes unchanged.

## Qualification

The [compiler and assessor](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
use one choice-specific limit for the compiled budget and the running
element count. With no bundles the root can hold 17 int leaves. A
bundle consumes one of those 17 positions.

Both public sessions matched the [69 recorded width cases](../recursive-capacity-review/capacity.json)
with 26 valid, seven invalid and 36 unsupported documents. Each session
read all 257 typed values and reproduced the XML of every valid document.
The [consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/RecursiveIntChoiceTests.cs)
also exercise individual item reads and session reuse. The
[internal tests](../../../tests/Bosak.Schema.Tests/RecursiveIntChoiceTests.cs)
verify that an invalid final leaf at the new limit receives a validity
verdict and excess depth or width receives a capacity refusal.

Of the [24 comparisons](../recursive-choice-review/README.md), only
the two documents containing 16 and 17 sibling items change for each
native session. Both move from Unsupported to Valid. The five-level
example remains Unsupported. The remaining seven compile refusals
are other schema shapes. All XSLT results are unchanged. The separate
[node path review](NODE-PATH-REVIEW.md) explains the depth limit.

Release passed 2,553 internal tests and 33,260 consumer tests. All
33,260 consumer tests also passed against the isolated package.
The [verifier](verify.py) checks all 13 frozen output hashes and the
196/196 audit (122 valid and 74 invalid).

## Local price comparison

Both routes passed both rounds of the [local price protocol](../recursive-capacity-review/README.md).
The [eight paired results](price.json) compare #342 as control with
the 18-element package. Changes below are percentages of each
control median for eight documents and 16 typed reads.

| Route | Round | Elapsed time | Caller-thread allocation |
| --- | ---: | ---: | ---: |
| Scalar | 1 | +1.66% | +0.02% |
| Scalar | 2 | -3.02% | +0.05% |
| Node | 1 | -2.70% | -0.04% |
| Node | 2 | -5.95% | -0.28% |

The limits were +15% time and +1% allocation. The comparison used
a temporary copy of the [price runner](../recursive-capacity-review/price.py)
with the control and candidate receipt folders set to
`recursive-int-choice` and `recursive-choice-width` respectively.
These results do not set production performance requirements.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.107.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/cw107-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/cw107-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/cw107-feed" "-p:RestorePackagesPath=$PWD/obj/cw107-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/recursive-choice-width/verify.py $payload
```
