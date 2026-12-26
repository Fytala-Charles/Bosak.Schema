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

## Resolution and assessment

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
checks missing heads and cycles before recognizing this shape.
One global owner contains an anonymous complex type and one sequence
referencing the head. All other globals are the head and its one or
two members. The head can omit its type or declare xs:anyType.
Members must omit their types. The two affiliations can form a chain
or name the same head. A substitution block on the head prevents
member matches. A block on an intermediate member, explicit member
types and references to the intermediate member remain outside this
extension.

[Reference compilation](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
checks that each member shares the head's type. During assessment the
engine uses each matched global declaration and its own assessment plan.
An initial implementation created temporary declarations that the
public provider could not look up. The corrected path keeps the
registered declarations, with a public-session regression test for
ordered values from successive members.

An explicit maximum of 16 makes a seventeenth child invalid. With
maxOccurs="unbounded" the same input is unsupported by the processing
limit. Nested element content under the tested leaves remains unsupported.

## Qualification

The [replay](verify.py) checks 88 catalogs. Thirty-three previously
unsupported variants now compile. The string controls supply expected
occurrence and value results. Separate checks retain the anyType
limits for nested children. Both sessions agree on 2,288 observations,
1,586 ordered child values and 606 XML exports each.

Both sessions validate the original Member2 through Member1 and Head.
The other 1,596 frozen outcomes stay unchanged. Sample coverage reaches
189/196 (96.4%) with 117 valid and 72 invalid matches. Three cases stop
during assembly and four during compilation with unchanged reasons.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

The Release build passed 2,509 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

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
