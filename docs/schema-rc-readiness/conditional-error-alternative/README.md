# Conditional xs:error in mixed type alternatives

22 December 2026. Pre-implementation scope based on the
[conditional error review](../error-alternative-review/README.md)
at a60b06914b0c7914df04046ab9327aacff2dd5b9 and main at 5906a64fcb21d118872e9a06d72c02aa995eafb8.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.4, 3.12 and 3.16 for element assessment, ordered type alternatives and built-in types.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Within the bounded local mixed table, admit a tested xs:error target.
Use the first matching lexical test on each occurrence. A selected error
makes the instance invalid. If no test matches, retain the declared type
when the table has no explicit default. Keep the existing table limits,
selector grammar and instance override exclusions. No general XPath
tests, untested error defaults or other table families are added.

## Qualification

The first matching branch determines the type of each occurrence. A
matched error branch has no assessable type plan and fails validation
before the declared fallback can apply. Temporal branches retain a
required plan. The provider registers only branches with a type plan.

Both sessions compile the original s3_12ii05 schema and return Invalid
for its instance. The other 1,596 frozen results match the bounded
restriction package. Audit totals are 104 valid, 66 invalid and 26
unsupported.

The replay checks 732 controls across twelve tables, including both
orders of overlapping tests, all 15 placements of a number among up to
five titles, exact selector spelling, empty content and unmatched values.
Nine tables compile. The untested error default, named tests without
a default or error branch, and single text test remain Unsupported.

Release passed 2,467 internal and 33,133 consumer tests. All 33,133
consumer tests passed with the isolated package. Nine dependency hashes
match signed beta.12. RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.65.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ce65-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ce65-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ce65-feed" "-p:RestorePackagesPath=$PWD/obj/ce65-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/conditional-error-alternative/verify.py $payload
```
