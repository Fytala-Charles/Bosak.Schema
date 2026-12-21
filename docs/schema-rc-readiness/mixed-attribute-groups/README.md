# Mixed text and attribute groups

20 December 2026. Pre-implementation scope based on the
[six-case review](../remaining-attribute-cases/README.md)
at ac1fd767ecacd44053733ecc63e655bcd923c5b1 and main at 011769ff74b60c36975762e5b935777fd457fc52.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4 through 3.6, 3.8 and 3.9 for mixed content and attribute uses.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit this addition to a no-namespace anonymous global owner with
an attribute-group reference and no child particles. Preserve text and comments,
reject element children, and enforce group references and existing
facets. No new wildcards, defaults, type overrides or named mixed types.

## Qualification

Both sessions accept attgD005. Only this case changed across 1,597
frozen outcomes. The audit has 89 expected valid results, 60 expected
invalid results and 47 unsupported. In the 1,476-observation matrix,
the two anonymous grouped mixed variants now reach assessment. All 42
new verdicts match the independent comparison. Every other outcome
is unchanged. EO-057 retains the direct-only exclusion.

The mixed container has zero child particles. Tests check that text,
comments, processing instructions and lexical forms survive export,
that required uses and integer restrictions apply and that any child
element fails. Named mixed content and explicit empty sequences retain
their previous behavior.

Release built with zero warnings and errors. All 2,455 internal and
32,836 public tests passed. All 32,836 isolated package tests passed.
No tests were skipped. The restored archive matched its feed and the
source test hosts matched the package assembly. All nine Core pins
matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.42.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/mg-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/mg-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/mg-feed" "-p:RestorePackagesPath=$PWD/obj/mg-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/mixed-attribute-groups/verify.py $payload
```
