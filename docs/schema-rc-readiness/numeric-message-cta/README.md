# Qualified integer selection on decimal sequences

20 December 2026. Pre-implementation adoption against 93651245 following
the [CTA review](../cta-pair-review/README.md).

Adopt the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2.2.2, 3.3.4.1, 3.4.6, 3.8.4, 3.9.4, 3.12.2 and 3.12.4
for attribute qualification, restriction, occurrence and type selection.
Use the [5 April 2012 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.3.3, 3.4.13 and 4.3.5 for decimal, integer and enumeration,
and [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
sections 3.2.1.1 and 3.5.2 for attribute selection and general comparison.
The separate fixture revision is 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to a standalone qualified model with one optional integer
attribute and one decimal child particle. Its restriction raises the
minimum from zero to one and retains the maximum and attribute. Accept
one qualified attribute equality to 1, with the original type as fallback.
Limit repeated wrappers to 16 messages and 16 decimal leaves in total.
Exclude general XPath, other derivations and instance type overrides.

## Behavior

Selection is local to each message. Attribute names are resolved by
expanded name. A qualified value of 1, 01 or +001 selects the restriction.
Both branches validate the same integer attribute and any enumeration
on it. An absent attribute or 0 leaves the decimal sequence optional.
For the original cta0002 pair only the last message differs. With min
equal to 1 its empty sequence fails. With min equal to 0 it passes.

The [CTA controls](../cta-pair-review/README.md) include direct messages,
singleton references, references bounded at three and unbounded references.
All 48 numeric variants retaining the decimal restriction reach assessment,
including static selection and declarations with the alternative removed.
Of 576 newly assessed rows per session, 204 are valid and 372 invalid.
The other 1,944 observations retain their previous results.

## Qualification

The Release build completed without warnings or errors. All 2,451 internal
and 32,693 public tests passed. The isolated local package passed the same
32,693 consumer tests. Neither run skipped tests. No package was published.

The [verifier](verify.py) reproduced the [package receipt](package-replay.json)
and matched both test hosts and the Release assembly. Nine Core dependencies
match signed beta.12. Across 1,597 results only the two cta0002 instances
changed. All 4,874 earlier controls retained their outcomes.
The audit has 75 expected valid, 49 expected invalid and 72 unsupported results across 70 remaining groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.27.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ncta-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ncta-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ncta-feed" "-p:RestorePackagesPath=$PWD/obj/ncta-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/numeric-message-cta/verify.py $payload
```
