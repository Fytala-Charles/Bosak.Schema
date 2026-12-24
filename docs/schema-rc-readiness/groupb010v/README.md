# Inline extension by a required model group

23 December 2026. Before implementation we pinned [XSD 1.1 Structures,
5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
at SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.3, 3.4, 3.7, 3.8, 3.9 and 4.2 govern element identity,
complex type extension, model groups, sequences, occurrences and
inclusion. The [original review](../groupb010v-review/README.md)
pins W3C fixtures separately at `7bc3365c652a322f3d762021b3879eb92dae7e30`.

The intended scope is an anonymous extension on a global element in a
no-namespace schema. Its named base supplies one required local leaf
and a required model group adds one distinct local leaf. Limit both to
implicit anyType or xs:string terminals. Preserve the existing leaf
limits, group resolution, declaration identity and supplied catalog.
Broader extension, repetition and recursive content remain outside this
change. No new public API or retrieval behavior.

## Resolution and assessment

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
resolves the named complex base and expands the group reference with
the catalog's existing model group resolver. The derived type keeps
the base type identity. Its particles reuse the inherited declaration
and append the original group leaf compiled in its own namespace context.
The group may be local or supplied by an include.

The original doc contains one reference to the global elem. The same
global declaration governs direct and wrapped assessments. The input
must contain r1 followed by a. Missing, reversed, repeated or foreign
children fail. A nested element under an implicit terminal remains
unsupported. The same nested content under xs:string is invalid.

## Qualification

The [replay](verify.py) uses the previously measured flat sequences
as independent controls for 16 included and 16 local extension shapes.
Those 32 schemas now compile. Missing and renamed groups still return
Unsupported and now report the unresolved model group. Duplicate
groups and foreign include namespaces remain invalid. Named extensions
and anonymous direct sequence extensions retain their previous results.

Both sessions agree on 4,800 observations across 200 catalogs, 752
ordered values and 388 XML exports each. Internal tests check derivation,
global identity, direct and wrapped leaf identity, mixed leaf types and
the required singleton group boundary.

The original groupB010v instance validates and 1,596 other frozen
outcomes stay unchanged. Sample coverage reaches 187/196 (95.4%) with
116 valid and 71 invalid matches. Four cases stop during assembly and
five during compilation with unchanged reasons. Signed beta.12 remains
the release baseline. RC promotion stays on hold.

The Release build passed 2,502 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.82.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/gb82-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/gb82-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/gb82-feed" "-p:RestorePackagesPath=$PWD/obj/gb82-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/groupb010v/verify.py $payload
```
