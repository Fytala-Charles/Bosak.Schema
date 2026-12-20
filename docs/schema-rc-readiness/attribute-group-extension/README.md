# Attribute groups on empty extensions

20 December 2026. Pre-implementation scope after [PR 240](https://github.com/Fytala-Charles/Bosak.Schema/pull/240)
merged at 88b1578c7ac5f1a973b56248477218ce1db85c76. The
[three-case review](../wildcard-attribute-group-review/README.md)
at ca0396021c520e63267e86cb5a9eb2bf85681699 supplies the controls.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4, 3.5, 3.6 and 4.2 for attribute declarations and uses,
group expansion, complex extension and inclusion. Retain the
[Datatypes Recommendation, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.4.13 and 3.4.17 for integer and int. The fixture revision is
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit new support to no-namespace definitions. Allow implicit anySimpleType
among optional unqualified attributes with direct int uses. Extend a
named empty string-attribute base by a single group. Preserve local fixed
int values including omission, canonical uses and the 16-use ceiling.
Admit a separate extension of a short sequence of required string children
by one distinct required string child. No general extension support.

## Results

The two original catalogs now compile in both public sessions. The
attgC025 instance supplies 38 instead of 37 and is invalid. The attgC026
instance supplies 37 and is valid. The local model attribute retains its
implicit type even when a global model declaration exists. The extended
empty type inherits currency and keeps the original group uses. An absent
fixed int is read and exported using its schema value. The separate
Address1 extension is compiled and checked even though doc does not use it.

The [tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/GroupExtensionTests.cs)
also exercise inherited-name collisions, int overflow, fixed-value lexical
equivalence, untyped whitespace, missing children and incorrect order.

The [replay](verify.py) reconstructs the previous 196-case audit digest
by reversing only those two admissions. All other frozen output hashes
match. There are now 79 expected valid outcomes, 56 expected invalid
outcomes and 61 unsupported cases. Two of the earlier 309 controls with
explicit string declarations now match their original instance verdicts.
The other 307 retain their previous outcomes.

In the 3,800-observation review, 66 additional schemas compile in both
sessions. Their 1,188 assessments give 514 valid, 562 invalid and 112
unsupported results. The latter concern reduced forms outside the new
extension path. Altered schemas do not add to the frozen audit count.

## Qualification

The Release build completed with zero warnings and errors. All 2,453
internal and 32,769 public tests passed. The isolated package passed the
same 32,769 consumer tests. No tests were skipped. Both source test hosts
and the isolated consumer matched the packaged assembly. Nine signed Core
dependencies matched their pins. No release was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.32.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ag-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ag-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ag-feed" "-p:RestorePackagesPath=$PWD/obj/ag-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/attribute-group-extension/verify.py $payload
```
