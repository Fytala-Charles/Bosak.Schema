# Anonymous title restrictions in ordered type alternatives

22 December 2026. Pre-implementation scope based on the
[inline title review](../inline-title-review/README.md)
at b9adfba67fb9d60c48beecaabe18ce1809e3a4a0 and main at 18ea331fd314994ff49659da52e31eb1537d7671.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.4, 3.4 and 3.12 for element assessment, complex type restriction and conditional type assignment.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Admit tested inline anonymous simple-content restrictions of the declared
mixed type with bare string or integer content. Retain the selector use,
anonymous identity, first matching branch, named union and declared default.
Keep the existing lexical grammar and capacity limits. Exclude general
inline complex types, floating tables and anonymous union targets.

## Qualification

Both sessions validate s3_12v02. All other 1,596 frozen results match
the single floating alternative package. The audit now has 106 valid,
67 invalid and 23 unsupported cases.

Each anonymous complex type is distinct and reused for repeated matches.
The identity test checks the declared base, selector use, element
declaration and governing type. The public comparison checks 1,590
observations, 70 typed values and XML export through both sessions for
14 admitted tables. The reversed union remains unsupported.

The [generator correction](../inline-title-review/README.md#generator-correction-on-22-december-2026)
restores the integer-first overlap. The replay verifies both selector
orders before assessment and separately exercises the original two-string
variant. The historical package reproduced its saved results unchanged.

Release passed 2,473 internal and 33,155 consumer tests. All 33,155
consumer tests passed with the isolated package. Nine dependency hashes
match signed beta.12. RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.68.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ia68-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ia68-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ia68-feed" "-p:RestorePackagesPath=$PWD/obj/ia68-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/inline-title-alternatives/verify.py $payload
```
