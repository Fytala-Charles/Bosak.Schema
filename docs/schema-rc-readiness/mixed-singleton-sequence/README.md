# Repeated singleton sequences in mixed content

22 December 2026. Pre-implementation scope based on the
[remaining 29 review](../remaining-29-review/README.md)
at 04790f443131bbb0ba2b2c2b2036fcc6b0a5c14b and main at ed74a40db9f370ec4ef2bbc9dc591c3ec1f283a3.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4.4, 3.8.4 and 3.9 for declarations, mixed content, sequence particles and occurrence validation.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit support to an anonymous mixed root with a qualified local string child in a
zero-or-more sequence and one optional unqualified decimal attribute.
Preserve mixed text and expanded names. The local assessment budget limits
instances to 15 children. This does not implement general group repetition.

## Qualification

The required child contributes exactly one element per sequence occurrence.
The compiler applies the group bounds to that child and preserves existing
mixed text handling. Nested repetitions and multiple members remain outside
this extension.

PopenContent/s3_4_1v11 now validates. The other 1,596 frozen results match
the mixed all package. Both public sessions reproduce the 407 previous
controls and match the equivalent child-level bounds on 37 instances.
The audit now has 103 valid, 65 invalid and 28 unsupported cases.

Release passed 2,467 internal and 33,114 consumer tests. All 33,114 consumer
tests also passed with the isolated package. Nine dependency hashes match
signed beta.12. This local build leaves RC promotion on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.63.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ms63-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ms63-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ms63-feed" "-p:RestorePackagesPath=$PWD/obj/ms63-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/mixed-singleton-sequence/verify.py $payload
```
