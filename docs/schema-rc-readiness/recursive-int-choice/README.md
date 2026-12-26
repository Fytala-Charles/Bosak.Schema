# Bounded recursive choices with an int leaf

26 December 2026. Recorded before implementation at
d753554cc8de6d39f90083b7faca7a7b7dc559f2.

## Scope and specification

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.4, 3.8, 3.9 and 4.2.2 govern declarations, complex
types, choices, particles and inclusion. [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4 covers derived integer types. The [original comparison](../xslt-beta12/plan.json)
uses fixture revision 8430f069f86a9b903d3e5d9508267bdaaf3ce770.
Keep the [previous investigation](../recursive-choice-review/README.md)
and signed comparison unchanged.

Limit the candidate to a single no-namespace global element of a
named complex type whose only particle is a zero-to-unbounded choice.
One required local branch refers to the same type and the other to
xs:int. Preserve local declarations and source order. Bound total
elements to 16 and depth to four, both including the root. Exceeding
either budget returns Unsupported. Other cycles, type combinations
and occurrence ranges retain their existing handling.

## Qualification

The [native compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
keeps the bundle as a local declaration of the owner type. Assessment
visits children in document order and reuses the plan for each bundle.
The int branch uses the standard scalar compiler and value checks.
The generic named-type cycle guard remains in place.

Both public sessions accepted the original included quantity document.
[Consumer tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/RecursiveIntChoiceTests.cs)
verify scalar reads, nested node paths, XML export and reuse after
invalid and over-capacity documents. [Internal tests](../../../tests/Bosak.Schema.Tests/RecursiveIntChoiceTests.cs)
check declaration identity, reversed branch order, renamed elements,
attributes, type restrictions and shared limits.

| Original model, per native session | Cases |
| --- | ---: |
| Valid including the original workload | 7 |
| Invalid including overflow, fractional input and undeclared content | 6 |
| Unsupported due to depth or total element count | 3 |

The deep input contains the root, three bundles and an item. Documents
with 16 or 17 items also exceed the budget once the root is included.
Strict XSLT accepts these three inputs. Keep the existing XSLT path for
such documents. The other eight schema controls retain their previous
outcomes and all 24 XSLT comparisons are unchanged.

Release passed 2,553 internal tests and 33,258 public consumer tests.
The isolated package passed the same 33,258 consumer tests. All 13
output hashes match the [previous audit](../recursive-root-group/package-replay.json).
Both sessions retain 122 valid and 74 invalid audit results. The
consumer workload is separate from the 196 audit cases. RC promotion
remains on hold pending scope and workload budget decisions.

A separate run of the [consumer comparison](../post-audit-review/README.md)
used the original plans with a temporary expectation adjustment for
the native recursive result. The two native sessions now report Valid
at assessment. All other original results, including the price workload,
matched across three processes per path. No timing target was applied.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.105.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ci105-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ci105-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ci105-feed" "-p:RestorePackagesPath=$PWD/obj/ci105-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/recursive-int-choice/verify.py $payload
```
