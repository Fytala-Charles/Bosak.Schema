# Repeated nillable global references

21 December 2026. Pre-implementation scope based on the
[remaining 33 review](../remaining-33-review/README.md)
at 5ac17b964318e9ce1a491ebd6e3c9f022d241a42 and main at 4f61fcf1646e0fce352e95c85ee84b12213a5fd8.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 2.7.2, 3.3, 3.8 and 3.9 for xsi:nil, element declarations, sequences and particle validation.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit this change to a sole required unbounded reference in an anonymous
root sequence in a no-namespace schema. The other global element must
be nillable with implicit anyType. Preserve declaration identity, nil and
text handling and the existing 16-item assessment limit. Leave finite
maxima above 16, substitutions, nested anyType content and other
reference profiles unchanged. Use the original QFE1700f3 input and
separate diagnostic variants.

## Qualification

The original QFE1700f3 schema compiles in both sessions. The instance
supplies uid and then an undeclared gid with xsi:nil. The second name
fails the sequence check. A nilled uid is valid, while a nilled uid with
text is invalid. The internal fixture verifies that text and nilled
nodes resolve to the same global declaration. The public tests check
per-occurrence nil state, string values, empty typed items and XML export.

The first package accepted a finite maximum of 2147483647 because its
parsed value also represents unbounded. A regression test reproduced the
error. The final compiler checks the original occurrence token as well.
The finite values 17 and 2147483647 stay outside the profile.

The [verifier](verify.py) reproduces the 156 earlier controls and adds
17 observations against the original unbounded schema. Sixteen entries
fit the budget. A seventeenth returns Unsupported, while the finite
maximum-16 control rejects a seventeenth entry as Invalid.

Only QFE1700f3 changes among 1,597 frozen outcomes across 13 runs.
Reinstating its previous refusal in memory reproduces the
[prior audit digest](../recursive-attribute-paths/package-replay.json).
The audit has 99 expected valid results, 65 expected invalid results
and 32 unsupported cases.

The corrected Release build had zero warnings and errors. All 2,464
internal and 33,050 public tests passed. The isolated package passed
all 33,050 public tests. No tests were skipped. The archive, restored
copy, test host assemblies and nine Core dependencies matched their
expected identities. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.59.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/qfe59-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/qfe59-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/qfe59-feed" "-p:RestorePackagesPath=$PWD/obj/qfe59-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/nillable-anytype-reference/verify.py $payload
```
