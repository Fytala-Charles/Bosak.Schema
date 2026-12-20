# Repeated strict element wildcards with closed imports

20 December 2026. Pre-implementation scope after [PR 240](https://github.com/Fytala-Charles/Bosak.Schema/pull/240)
merged at 88b1578c7ac5f1a973b56248477218ce1db85c76. The
[three-case review](../wildcard-attribute-group-review/README.md)
at ca0396021c520e63267e86cb5a9eb2bf85681699 supplies the controls.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.4, 3.4.4, 3.8.4, 3.9.4, 3.10 and 4.2 for element
declarations, sequence particles, wildcard assessment and imports.
The W3C test revision is 7bc3365c652a322f3d762021b3879eb92dae7e30.
This candidate builds on the [attribute group extension](../attribute-group-extension/README.md)
at d1d0063a56e5a0f031133247a7825c146cd8136e.

Admit a single positive namespace list containing ##local and one
absolute namespace in either order. The minimum is one and the maximum
is finite from one through ten. Restrict new imports to one or two
direct, explicitly supplied libraries with up to eight global elements
each, using implicit anyType or explicit xs:string. Preserve the existing
16 global declaration ceiling, depth and dynamic value budgets. Do not
fetch documents or normalize namespace names. No general composition,
open content or full wildcard coverage claim.

## Qualification

Both public sessions accept wildG010. Relative to d1d0063a this was the
only change in 1,597 frozen outcomes. The 196-case audit has 80 expected
valid, 56 expected invalid and 60 unsupported outcomes. The 309 historical
controls retained their results. Of 3,800 catalog observations, only the
eight list variants with 14 cases each changed. The verifier checks each
new result and reconstructs the prior output digest.

The first focused run exposed an unsupported result for duplicate imported
elements. Checking expanded names during import now reports an invalid
schema. The regression tests cover reversed imports, reversed namespace
lists, ten positions, export, excess children and missing documents.

The Release build had zero warnings and errors. All 2,453 internal and
32,773 public consumer tests passed. All 32,773 package consumer tests
passed separately with no skips. Both test hosts matched the assembly
from the isolated package. All nine Core dependencies matched their pins.
No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.33.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/wg-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/wg-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/wg-feed" "-p:RestorePackagesPath=$PWD/obj/wg-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/imported-repeated-wildcard/verify.py $payload
```
