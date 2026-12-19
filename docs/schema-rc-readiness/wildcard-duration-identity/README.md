# Relative wildcard namespaces and day-time duration keys

19 December 2026. Pre-implementation adoption against
37225f9888fdf6d29018d523f4579e34d9b61a2c following the
[wildcard and identity investigation](../wildcard-identity-review/README.md).

Use the 5 April 2012 [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.4.4, 3.10.2 through 3.10.4 for wildcard constraints and
assessment, 3.8.4 and 3.9.4 for sequence occurrences and 3.11.2 through
3.11.6 for selector, field, key and reference semantics. Use the
5 April 2012 [XSD 1.1 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
(SHA-256 cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8)
sections 2.2, 3.4.26 and 3.4.27 for equality and derived durations.

Limit new relative names to simple ASCII tokens on positive namespace
lists for empty skip owners without declared uses or name exclusions.
Retain existing namespace capacities and exact ordinal comparisons.
Limit new unbounded sequences to a required local dayTimeDuration
followed by repeated local dayTimeDuration values under the shared
16-scalar budget. Allow the standalone no-namespace pair with or without
one direct key and matching keyref using self fields. Exclude general
XPath selectors, mixed duration families and unconstrained repetition
outside this profile. Preserve all earlier adoption evidence.

## Behavior

For nsconstraint00302m1, the positive instance uses both listed
namespaces. A global date declaration in the target namespace cannot
admit an attribute outside the list. New relative tokens start with an
ASCII letter and continue with ASCII letters, digits, periods, hyphens
or underscores. The existing limit is eight tokens of up to 256
characters each. No base URI resolution or case folding occurs.

For zone301, P1DT5H equals both PT29H0M0.000S and P01DT300M.
PT29H0M0.001S fails the reference check. Both public sessions compare
exact seconds through the existing duration value representation.
The scalar budget counts the target and at most 15 references together.
Exceeding it returns Unsupported. The sequence without constraints
uses the same budget and permits unequal values.

## Qualification

The Release build had no warnings or errors. All 2,451 internal tests
and 32,586 public consumer tests passed. The isolated local package
0.57.0-alpha.20.local passed all 32,586 consumer tests. Neither
run skipped tests. No package was published.

The [verifier](verify.py) reproduced the [local package receipt](package-replay.json)
and matched the restored package assembly to both test hosts and the
source build. Nine Core dependencies match signed beta.12. The source
and package audits have identical hashes. Two runs found only four
changes across 1,597 results since PR 229, the positive and negative
instances of each group. The frozen audit now has 67 expected valid
results, 40 expected invalid results and 89 refusals across 79 groups.

The 234 focused controls include 54 newly assessed namespace cases
and 14 newly assessed day-time cases. The other 166 outcomes match
the investigation. The verifier also checked 38 model group, 430
repeated choice, 224 nested choice and 432 attribute group observations.
No frozen input or signed package changed.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.20.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/wid-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/wid-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/wid-feed" "-p:RestorePackagesPath=$PWD/obj/wid-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/wildcard-duration-identity/verify.py $payload
```
