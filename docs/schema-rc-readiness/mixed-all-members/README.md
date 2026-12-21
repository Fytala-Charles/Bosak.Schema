# Mixed content with unordered optional members

21 December 2026. Pre-implementation scope based on the
[remaining 33 review](../remaining-33-review/README.md)
at 5ac17b964318e9ce1a491ebd6e3c9f022d241a42 and main at 5ac057379abb1d6663ca0c6c8a15143bf2d07bd3.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4.4, 3.8.4, 3.8.6.2 and 3.9 for implicit types, mixed content, all groups and occurrence validation.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Comparison point [global attribute references](../implicit-global-attribute/README.md)
at 5d5078b72d9e6ec5f33bef5577b3d454111b5dac.
Restrict adoption to a single anonymous mixed root in a no-namespace
schema with one required all group of optional local implicit anyType
members. Use distinct names, maxima one to 16 or unbounded, and the
existing mixed sequence budget of 15 child values plus one root value.
Preserve document order and aggregate text. No nested content, member
attributes, references, wildcards, explicit types or group repetition.

## Qualification

The original All/all003 group requires one group occurrence but permits
zero occurrences of every member. Both sessions now accept the original
empty document element. The mixed singleton variant also compiles. Its
empty and text cases pass and its repeated and unknown members fail.
Removing mixed content still leaves the repeated group unsupported.

The [verifier](verify.py) interleaves four member names and text in
192 combinations against the original schema. The per-name maximum
is checked before reserving each child value. A prohibited sixteenth
member is invalid, while a permitted sixteenth member exhausts the
budget. Later violations cannot be assessed. The compiler reserves the
shared budget directly to avoid summing an unbounded maximum with
other member limits. Public tests check root and child values, XML
export, document order and separate declaration and capacity limits.

Only All/all003 changes among 1,597 frozen outcomes across 13 runs.
Restoring the prior refusal in memory reproduces the
[previous audit digest](../implicit-global-attribute/package-replay.json).
The audit has 102 expected valid results, 65 expected invalid results
and 29 unsupported cases.

Release built with zero warnings and errors. All 2,467 internal
and 33,097 public tests passed. The isolated package passed all
33,097 public tests. No tests were skipped. The feed and restored
archive matched, all three test hosts used the packaged assembly
and the nine Core dependency hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.62.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ma62-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ma62-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ma62-feed" "-p:RestorePackagesPath=$PWD/obj/ma62-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/mixed-all-members/verify.py $payload
```
