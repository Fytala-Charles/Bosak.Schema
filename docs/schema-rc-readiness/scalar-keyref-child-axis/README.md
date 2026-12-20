# Explicit child axis for a scalar key reference

20 December 2026. Pre-implementation scope based on the
[identity constraint review](../identity-constraint-review/README.md)
at bf68282337c6a83c681c4e833834ef6ae6f6abea.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.11.4 and 3.11.6 for identity constraints and field XPath.
The W3C test revision is 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to one explicit child:: step with a prefixed name
on the reference field of the existing scalar self-key table. Retain
the original namespace binding, 256-character path limit, shape checks,
string equality and field cardinality. No new selector, multi-step path,
unqualified axis name or general XPath support.

## Qualification

Both public sessions accept the unchanged idL054 instance. Relative to
25591514999b4e1989567979dc31bc0bddfcc790 this is the only change among
1,597 frozen outcomes. The audit has 81 expected valid, 56 expected
invalid and 59 unsupported cases. Of 478 identity observations, only
the original idL054 and the version capped at four change to valid.
All seven other identity originals remain unsupported.

The Release build had zero warnings and errors. All 2,453 internal and
32,781 public consumer tests passed. The isolated package passed all
32,781 consumer tests with no skips. Eight new tests cover matching
values, whitespace differences, duplicate keys, multiple selected rows,
incorrect namespace or name, extra steps and a missing prefix through
both session types and both loading paths. The package assembly matched
both source test hosts and the nine Core dependencies matched their pins.
No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.34.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ax-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ax-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ax-feed" "-p:RestorePackagesPath=$PWD/obj/ax-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/scalar-keyref-child-axis/verify.py $payload
```
