# Singleton model group redefinition

26 December 2026. Scope recorded before implementation against the
[attribute group restriction package](../group-restriction/README.md)
at 6c755449c4ed96a8405d49c1f13bdc5a15796786.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.3, 3.7 through 3.9 and 4.2.4 cover declarations, model groups,
particles and redefinition. The [entry](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/modelGroups/mgO034.xsd)
and [dependency](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/modelGroups/mgO034B.xsd)
are independently pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to a no-namespace all group redefined as a choice.
Both must consist of one required local element of the same name with
implicit anyType and default occurrence. Only after checking both
declarations, use a singleton sequence in the private assembled copy.
Keep the existing terminal limits for attributes and nested elements.
General compositor changes and self-referencing groups remain excluded.

## Qualification

Both sessions compiled the original two documents and accepted
`MS-ModelGroups2006-07-15/mgO034/mgO034.v`. All eight additional
controls matched in both sessions. An empty or text-only e1 is valid.
Missing, repeated, renamed and foreign-namespace children are invalid.
Attributes and nested elements on this implicit terminal return
Unsupported. The unit tests also verify the implicit anyType identity,
a renamed replacement and refusals for optional, multi-member,
typed and non-all variants.

Release passed 2,543 internal tests and 33,256 public consumer tests.
The isolated package passed the same 33,256 consumer tests. The
[replay](verify.py) reproduces the previous audit hash by restoring
only the mgO034 row in memory before checking prior gains. The other
1,596 frozen outcomes are unchanged.

## Two remaining audit cases

The candidate covers 194/196 (98.98%) with 121 valid and 73 invalid
results. These counts describe the audit sample only.

| Case | Expected | First remaining issue |
| --- | --- | --- |
| `suntest/xsd003a` | Valid | Recursive complex type through a repeating group |
| `MS-SimpleType2006-07-15/stE071` | Invalid | Fixed value on a union containing IDREFS |

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.101.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/mg101-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/mg101-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/mg101-feed" "-p:RestorePackagesPath=$PWD/obj/mg101-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/singleton-group-redefine/verify.py $payload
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
$v = "0.57.0-alpha.101.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/mg101-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/mg101-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/mg101-feed" "-p:RestorePackagesPath=$PWD/obj/mg101-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/singleton-group-redefine/verify.py $payload
```
