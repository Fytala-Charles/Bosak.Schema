# Imported string field in a local unique constraint

20 December 2026. Pre-implementation scope based on the
[closed catalog review](../imported-unique-review/README.md)
at 3f37a2b44f0230bad10ecc1ebee49e2753eb1695.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.11.4, 3.11.6 and 4.2 for declarations, unique
constraints, XPath fields and imports. The test revision is
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to two supplied documents. The no-namespace entry
has one repeated local table reference and one required reference to a
foreign string element per owner. The library supplies just that global
xs:string element. Resolve the prefixed field and reference in their
own contexts. Compare namespace names literally, including bounded
relative tokens. No document fetching, general relative namespace
admission, arbitrary foreign types or new XPath syntax. Preserve the
16-owner table ceiling.

## Qualification

Both sessions accept the unchanged idF029 instance. Relative to d8928366
this is the sole change in 1,597 frozen outcomes and in 478 identity
observations. The audit has 84 expected valid, 58 expected invalid and
54 unsupported results.

Of 352 observations in the [import review](../imported-unique-review/README.md),
22 changed across the original relative import and the absolute namespace
control. Both reject duplicate strings, missing or repeated children and
foreign names outside the declared namespace. Both preserve significant
spaces and return Unsupported at 17 owners. The other 30 variants retain
their earlier outcomes.

The Release build reported no warnings or errors. All 2,453 internal
and 32,801 public tests passed. The isolated package passed all 32,801
consumer tests. No tests were skipped. The restored archive matched
the feed, both source test hosts matched its assembly, and all nine
Core dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.37.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/fu-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/fu-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/fu-feed" "-p:RestorePackagesPath=$PWD/obj/fu-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/imported-string-unique/verify.py $payload
```
