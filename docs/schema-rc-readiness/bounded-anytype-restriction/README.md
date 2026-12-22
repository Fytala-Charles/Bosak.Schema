# Bounded restrictions of two implicit anyType members

22 December 2026. Pre-implementation scope based on the
[particlesIc006 review](../particles-ic006/README.md)
at 02af3f7c02f9e7548028d0ad1d5097239a491e8d and main at f89fa80bed9287bd7860a39faf8bbcf087691850.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4.6, 3.8 and 3.9 for local names, restriction, sequence order and occurrence ranges.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Admit two distinct ordered local elements of implicit anyType, both
qualified in the target namespace or both in a no-namespace schema.
Each minimum stays one. Base maxima are limited to one through five.
Check each derived range against the corresponding base range.
Mixed forms, optional members and general particle restriction are outside
this extension. Preserve existing include and instance assessment limits.

## Qualification

The compiler compares the expanded names and occurrence ranges in
sequence order. Repetition of the first member no longer stops the
comparison of the second. With base maxima five and one, derived maxima
two and two now produce Invalid in both namespace modes.

Both public sessions validate the original particlesIc006 instance.
The remaining 1,596 frozen results match the mixed sequence package.
The audit now has 104 valid, 65 invalid and 27 unsupported cases.

The replay checks 3,024 observations from the original investigation.
Of 56 schemas, 34 compile and 22 widen a member range and are rejected
as Invalid. For every admitted schema the replay independently computes
the permitted count pairs and checks text, namespace and order controls.

The Release build passed 2,467 internal and 33,126 consumer tests.
The isolated package passed all 33,126 consumer tests and its nine
dependency hashes match signed beta.12. RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.64.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ba64-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ba64-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ba64-feed" "-p:RestorePackagesPath=$PWD/obj/ba64-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/bounded-anytype-restriction/verify.py $payload
```
