# Conditional inclusion of local attributes

21 December 2026. Pre-implementation scope based on the
[remaining 33 review](../remaining-33-review/README.md)
at 5ac17b964318e9ce1a491ebd6e3c9f022d241a42 and main at 7367d81fe5b377c36f2ea7f02fc3b4c129fa0eba.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 4.2.2, 3.2 and 3.4 for conditional inclusion, attribute uses and empty content.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Comparison point [QFE1700f3](../nillable-anytype-reference/README.md)
at 2799c9f014cc3a82ea33bc59fd068bccf157afab.
For local attribute declarations in an inline root complex type, resolve
nonempty vc:typeUnavailable lists as QNames in the schema context. Exclude
the declaration when every item is supported and automatically known.
Admit xs:integer, xs:decimal, xs:boolean and xs:string as known and
non-XSD names as unavailable. Leave other XSD names outside the profile.
Limit the list to 256 characters and 16 names. Keep other availability
controls and owner shapes unchanged. Support the remaining single
optional implicit attribute on an anonymous root with an empty sequence,
including the equivalent prefiltered schema. Preserve the existing
two-attribute restriction on numeric assertions.

## Qualification

The catalog schema places vc:list-of-QNames and xs:integer in the same
typeUnavailable list. The first is outside the XML Schema namespace.
Under section 4.2.2, exclusion requires every listed type to be known
and supported. The attribute therefore remains required and the
original instance with x equal to 204 passes. The implementation checks
every name even after encountering an unavailable one.

The [verifier](verify.py) compares eight list forms with six instances
each. Removing the required attribute leaves an optional implicit use.
The six corresponding remove-x observations from the
[earlier review](../remaining-33-review/review.json) now reach assessment.
The empty instance and y alone pass. The four instances supplying x or an unknown attribute fail. The other 150 review controls and 17 unbounded reference checks
retain their outcomes. Direct and closed-catalog tests cover namespace
aliases, prefix rebinding, XML whitespace, excluded declarations and
both list limits. Other availability predicates remain outside this
extension.

Only VC/vc013 changes in the 1,597 frozen outcomes across 13 runs.
Reinstating its prior refusal in memory reproduces the
[previous audit digest](../nillable-anytype-reference/package-replay.json).
The audit now has 100 expected valid results, 65 expected invalid
results and 31 unsupported cases.

Release built with zero warnings and errors. All 2,464 internal
and 33,067 public tests passed. The isolated package passed all
33,067 public tests. No tests were skipped. The feed and restored
archive matched, all three test hosts used the packaged assembly
and the nine Core dependency hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.60.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/vc60-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/vc60-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/vc60-feed" "-p:RestorePackagesPath=$PWD/obj/vc60-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/local-type-unavailable/verify.py $payload
```
