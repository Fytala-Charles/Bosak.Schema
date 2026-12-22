# Single floating-point type alternatives

22 December 2026. Pre-implementation scope based on the
[remaining 25 review](../remaining-25-review/README.md)
at 0afb32cae3081666d45366ce01956b236b4ac1f9 and main at 30766f42e939f9f403451582d4376bbc37078d3d.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.4, 3.4 and 3.12 for element assessment, complex types and conditional type assignment.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Admit one tested named float or double restriction in the existing
floating table profile. Preserve lexical selector equality, the declared
fallback, occurrence limits and the exclusions for other table families.
No change to numeric parsing or general XPath selection.

## Qualification

Both sessions compile s3_12ii01 and reject its malformed float. The
other 1,596 frozen results match the chapter inheritance package.
The audit now has 105 valid, 67 invalid and 24 unsupported cases.

The single tested alternative matches the duplicate-test control on
all 94 instances (50 valid and 44 invalid), including 15 placements
of a malformed selected value. The other 522 review observations are
unchanged. Consumer tests verify float and double reads, fallback text,
XML export and refusal of unsupported selectors and derivations.

Release passed 2,467 internal and 33,155 consumer tests. All 33,155
consumer tests passed with the isolated package. Nine dependency hashes
match signed beta.12. RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.67.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/sf67-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/sf67-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/sf67-feed" "-p:RestorePackagesPath=$PWD/obj/sf67-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/single-floating-alternative/verify.py $payload
```
