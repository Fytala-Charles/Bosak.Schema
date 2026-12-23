# Chameleon union and list projection

23 December 2026. Pre-implementation adoption against main
8cb1863d6ed61c72449a85f918a0664a016c2213 and the
[diagnostic review](../chameleon-union-review/README.md)
at 01d637b20645a19f5e4a40a9c29fa843dba39550.

Use [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.16 and 4.2 for simple type definitions and inclusion, and
[XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 2.4, 3.4 and 4.3 for variety, Name, int and constraining facets.
Both revisions are the 5 April 2012 Recommendations. The W3C test
revision is 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit new projection to supplied named simple types with Name restrictions,
named list items and union member references with optional inline
restrictions. Admit string, Name and int as direct compound built-ins.
Keep custom dependencies inside the projected library context. Preserve
original QName scope, member order, facet literals and source coordinates.
Keep existing capacity limits, eager compilation and form-context checks.
Inline list items, nested inline compounds, assertions and general schema
composition are outside this change.

## Qualification

The original stZ071 and stZ074 documents now validate in both sessions.
The other 1,595 frozen results match the chained import package. The
audit contains 112 valid, 69 invalid and 15 unsupported cases. The
seven remaining assembly and eight compilation refusals retain their
earlier reasons.

The [verifier](verify.py) compares each of 31 chameleon declarations
or graphs with its explicit-namespace control using matching defaults.
All 31 now compile, including 25 previously unsupported variants.
The 31 mismatched form controls retain their original refusal.
Across 1,116 probes the two sessions agree on assessments and on 448
typed reads with both XML exports. The replay batches valid probes by
schema under the existing host timeout. These are diagnostic results,
separate from the two original gains.

Regression tests check zero-based source ordinals, component identity,
shadowed prefixes, list order, integer fallback, lexical failures,
unresolved references, cycles and unused definitions. The Release
build passed 2,494 internal tests and 33,231 consumer tests. All 33,231
consumer tests passed again against the isolated package. Signed
beta.12 remains the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.76.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/cu76-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/cu76-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/cu76-feed" "-p:RestorePackagesPath=$PWD/obj/cu76-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/chameleon-unions/verify.py $payload
```
