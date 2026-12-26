# Fixed values on anonymous unions containing IDREFS

26 December 2026. Scope recorded before implementation against the
[singleton group package](../singleton-group-redefine/README.md)
at 9d6a908a9c0c7150f9790e3bad2569c025db2143.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.16 and 3.17 cover element value constraints and
validation-root identity checks. [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 2.4, 3.4 and 4 cover union and list membership, IDREFS and
facets. The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/simpleType/stE071.xsd)
is independently pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to supplied content on a standalone global element
with an anonymous fixed union containing one built-in IDREFS member
and built-in non-identity atomic alternatives. Preserve declaration
order, typed list comparison and document identity checks. No change
to defaults, omitted content, named types or attribute constraints.

## Qualification

Both sessions compiled the original schema and rejected
`MS-SimpleType2006-07-15/stE071/stE071.i`. The supplied list
`a b c` differs from the fixed list `a b`. A normalized match
still requires ID bindings. Unit tests distinguish these diagnostics
and check ordering, invalid literals and unsupported identity alternatives.
Eight [package controls](verify.py) cover these lists, omitted content,
equivalent and different numeric and calendar values, and a string
member preceding IDREFS.

Release passed 2,546 internal tests and 33,256 public consumer tests.
The isolated package passed the same 33,256 consumer tests. Restoring
only the stE071 row in memory reproduces the previous audit hash.
The other 1,596 frozen outcomes are unchanged.

## Remaining audit case

The candidate covers 195/196 (99.49%) with 121 valid and 74 invalid
results. Only `suntest/xsd003a` remains unsupported. Its valid instance
uses a recursive complex type through a repeating group. These counts
apply to the audit sample only. Signed beta.12 remains the release
baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.102.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/iu102-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/iu102-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/iu102-feed" "-p:RestorePackagesPath=$PWD/obj/iu102-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/fixed-idrefs-union/verify.py $payload
```
