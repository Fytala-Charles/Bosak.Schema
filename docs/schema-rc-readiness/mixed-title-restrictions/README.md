# Mixed title restrictions and schema IDs

22 December 2026. Pre-implementation scope based on the
[mixed title review](../mixed-title-review/README.md)
at 9280715650acd7b6349472ff0d385a94f08ad798 and main at c52fe7a2fd401e13c53c10c78ecc6b300cac0321.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4, 3.12 and 4.2 for element declarations, mixed restrictions, conditional types and schema documents including ID constraints.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit support to a single local unqualified title particle with two
tested anonymous mixed restrictions and one inline mixed default over
one named base. Preserve the declared anyType when the type is omitted,
first match, attribute identity and lexical content. Validate schema IDs
in this profile with the document ID checks. No general complex content
or arbitrary test grammar is added.

## Qualification

The original s3_12v03 validates in both sessions. All other 1,596
frozen outcomes match the inline title package. The audit now has 107
valid, 67 invalid and 22 unsupported cases.

Four mixed tables with an inline default now compile. Each matches
the string control on 105 instances. The replay verifies all 3,150
observations, seven malformed or duplicate IDs and 30 typed reads
with both exports. Internal checks distinguish the three anonymous
types, their shared base and the attribute declarations. They also
cover first-match order and collisions with annotation IDs.

The initial local build omitted registration of the default type.
Three public regressions reproduced the missing component when the
selector was absent or unmatched. The provider now registers the
container type for local alternatives. The corrected Release build
passed 2,482 internal and 33,158 consumer tests. All 33,158 consumer
tests also passed with the fresh isolated package. Nine dependency
hashes match signed beta.12. RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.70.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/mx70-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/mx70-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/mx70-feed" "-p:RestorePackagesPath=$PWD/obj/mx70-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/mixed-title-restrictions/verify.py $payload
```
