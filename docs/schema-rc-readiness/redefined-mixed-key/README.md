# Required string base and mixed child with a nested key

20 December 2026. Pre-implementation scope based on the
[idG019 diagnostic](../redefined-key-review/README.md) at
29127e75d97022623123216c216e9c2ea3e645fe and main at
6806eb26e89542fbe8c21e3ac3b84a88ffee2ee1.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.4, 3.8, 3.11 and 4.2 for complex type extension, sequence
order, identity constraints and redefinition. W3C test revision
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to a no-namespace named row with a required local
string followed by a required anonymous mixed child with one optional
string attribute and no element children. Support the flat sequence,
ordinary extension and one supplied redefinition. Preserve the private
original base. Bind a root key selecting the row and its child by local
name and one attribute field. Keep the 16-value budget (eight two-value
rows). No general redefinition, XPath or arbitrary mixed particle support.

## Qualification

Both sessions accept the unchanged idG019 instance. This is the only
change from 7dac9034 among 1,597 frozen outcomes. The audit has 85
expected valid, 58 expected invalid and 53 unsupported results. Eight
idG019 variants changed in the earlier 478-observation identity review.

Of 1,680 observations in the [redefinition review](../redefined-key-review/README.md),
168 changed across 12 newly compiled variants. The 162 new validity
verdicts agree with the saved independent XSD 1.0 comparison. Six
nine-row probes exceed the eight-row assessment capacity. A fifth
row under a declared maximum of four is invalid. The other 108
variants retained their previous results.

The internal test checks the private derivation base and inherited
declaration identity across rows. The public tests cover both sessions,
text and attribute preservation, document order, incomplete and duplicate
keys, malformed paths, unsupported bases and capacity boundaries.

The Release build reported no warnings or errors. All 2,454 internal
and 32,804 public tests passed. The isolated package passed all 32,804
consumer tests. No tests were skipped. The restored archive matched
the feed, both source test hosts matched its assembly, and all nine
Core dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.38.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/gm-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/gm-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/gm-feed" "-p:RestorePackagesPath=$PWD/obj/gm-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/redefined-mixed-key/verify.py $payload
```
