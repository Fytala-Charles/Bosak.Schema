# Nested qualified attribute references

20 December 2026. Pre-implementation scope based on the
[identity constraint review](../identity-constraint-review/README.md)
at bf68282337c6a83c681c4e833834ef6ae6f6abea and the row-key candidate
at 14c7b4011d7ab15b3be5b0cc6ce3394c6a5b118c.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.11.4 and 3.11.6 for key completeness, uniqueness, keyref
membership and selector and field paths. The W3C test revision is
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the new shape to a repeated named local row with one required
child followed by a repeated global key owner. Each attribute owner
has one optional qualified xs:string attribute. Resolve prefixed names
in the declaring XPath context and compare exact string values. Keep
the paired sequence limit of eight per particle. No new descendant
field search, general XPath, type overrides or schema composition.

## Qualification

Both sessions accept the unchanged idH030 instance. Relative to 14c7b401
this is the sole change in 1,597 frozen outcomes and the sole change in
478 identity observations. The audit has 83 expected valid, 58 expected
invalid and 55 unsupported results.

Nine new consumer tests exercise both direct and catalog loading. They
cover repeated references, optional and empty values, missing targets,
duplicate keys, exact text, namespace resolution, excluded paths and
the eight-instance limit on each side.

The Release build reported no warnings or errors. All 2,453 internal
and 32,798 public tests passed. The isolated package passed all 32,798
consumer tests. No tests were skipped. The restored archive matched
the feed, both source test hosts matched its assembly, and all nine
Core dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.36.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/hk-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/hk-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/hk-feed" "-p:RestorePackagesPath=$PWD/obj/hk-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/nested-qualified-keyref/verify.py $payload
```
