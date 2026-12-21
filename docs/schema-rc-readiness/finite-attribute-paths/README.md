# Finite attribute path assertions

21 December 2026. Pre-implementation scope based on the
[recursive subtree review](../recursive-subtree-review/README.md)
at a6023606c05cc8dff38a3d75dad95bc7f08ecd40 and main at 4e12a6076435bd7c17282ad1ff31b919ac5ed1e6.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.13.1 and 3.13.4.1 for the parentless assertion context and dynamic errors.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Adopt [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
sections 3.2 and 3.5.1 and [Functions and Operators, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/#func-count)
for count. Bind only the local unqualified optional string attribute
of a finite empty child under an anonymous root sequence. Recognize
count(.//@name) eq 0 or 1 and the corresponding absolute paths.
An initial // raises XPDY0050 in this context, so either comparison
fails at assessment. Do not extend existing element paths, introduce
recursive binding, or change historical expectations.

## Qualification

The [verifier](verify.py) reproduces the six recursive refusals and
three assertion-free controls from the [review](../recursive-subtree-review/review.json).
The finite path comparisons now compile. A present attribute counts
once even with an empty value. Both absolute comparisons fail.
The two extra zero-threshold schemas bring the total to 21 observations.
The public tests also cover child names, repeated labels and the maximum
of four children. Both sessions reject five when four are declared.

All 1,597 frozen outcomes across 13 runs match the ordered suffix package.
The audit holds at 162 matches and 34 unsupported. Release built with
zero warnings and errors. All 2,463 internal and 33,018 public tests
passed, with 33,018 public passes again on the isolated package.
No tests were skipped. The feed, restored archive, test host library
and nine Core dependencies matched their expected identities.
No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.56.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/fpath-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/fpath-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/fpath-feed" "-p:RestorePackagesPath=$PWD/obj/fpath-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/finite-attribute-paths/verify.py $payload
```
