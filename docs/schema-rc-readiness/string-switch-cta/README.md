# String alternatives and prohibited attributes

20 December 2026. Pre-implementation adoption against
234d265bf143765fdbcce331409fdd464d67c823 following the
[CTA review](../cta-pair-review/README.md).

Adopt the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2.2.2, 3.3.4.1, 3.4.2, 3.4.6, 3.5, 3.8.4,
3.12.2 and 3.12.4 for attribute uses, restriction, sequence and
type selection. Use [Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.3.1 for strings and [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
sections 3.2.1.1 and 3.5.2 for unqualified attribute tests and comparison.
The separate fixture revision is 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to two optional qualified string children and two optional
unqualified string attributes. Each direct restriction requires one of
the children and redeclares both attributes or prohibits the second.
Accept two ordered single-quoted string comparisons on the first attribute
with the declared type as fallback. A relative XPath default may equal
the target in this closed model. Exclude general tests, imports, repeated
wrappers, arbitrary namespace settings and instance type overrides.

## Behavior

For cta0044 a switch of t requires child t and permits attribute r.
A switch of f requires child f and prohibits r, including an empty
attribute. A missing or unmatched switch uses the base type with both
children optional in declaration order. Attribute tests use ordinal
comparison and preserve whitespace. The first matching alternative wins.
A singleton reference and direct assessment use the same branch rules.

The [CTA controls](../cta-pair-review/README.md) include direct and
wrapped forms, relative and absolute targets, static and dynamic
selection and variants allowing r on both branches. All 64 variants
retaining both restrictions now compile. Of the 768 newly assessed
instances per session, 350 are valid and 418 invalid. The other
1,752 observations retain their numeric checkpoint outcomes.

## Qualification

The Release build completed without warnings or errors. All 2,451 internal
and 32,713 public tests passed. The isolated local package passed the same
32,713 consumer tests. Neither run skipped tests. No package was published.

The [verifier](verify.py) reproduced the [package receipt](package-replay.json)
and matched both test hosts and the Release assembly. Nine Core dependencies
match signed beta.12. Across 1,597 results only the two cta0044 instances since the numeric checkpoint
changed. All 4,874 earlier controls retained their outcomes.
The audit has 76 expected valid, 50 expected invalid and 70 unsupported results across 69 remaining groups.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.28.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/scta-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/scta-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/scta-feed" "-p:RestorePackagesPath=$PWD/obj/scta-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/string-switch-cta/verify.py $payload
```
