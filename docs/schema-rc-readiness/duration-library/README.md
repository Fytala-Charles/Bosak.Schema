# Duration in a built-in attribute library

26 December 2026. Scope recorded before implementation against the
[order amounts package](../order-amounts/README.md) at 59679ea69403cd3fc116fc130b3930d9fb5b1eea.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2, 3.3, 3.4, 3.10, 3.16 and 3.17 cover global declarations,
wildcard validation, type derivation, schema defaults and schema documents.
[XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
sections 3.3.6 and 3.4 govern duration and derived built-in types.
The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/datatypes/datatypes.xsd)
is independently pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to a standalone no-namespace schema with one implicit
anyType root, one anonymous empty owner with strict anyAttribute and
up to 64 global built-in attribute declarations. Validate declaration
IDs before removing metadata. No named type can be derived from a
type defined here, so finalDefault restriction has no effect on the
accepted documents. Other defaults and composition remain excluded.
Recognize ENTITY and ENTITIES declarations but refuse instance values
requiring DTD entity information. Keep existing duration validation.

## Qualification

The original 44-attribute schema compiles in both sessions. Both reject
`P1Y2M3DT` because T must be followed by a time component. A reduced
catalog already rejected this lexical form before the change. The
first refusals were the schema default, the 16-declaration ceiling,
component IDs, the implicit attribute type and the two entity types.
The general declaration limit remains 16 outside this library shape.

Both sessions matched six lexical controls with and without the
schema default. Tests cover 64 declarations, refusal at 65, metadata
uniqueness, the implicit anySimpleType and entity value refusals.
Release passed 2,539 internal tests and 33,256 public consumer tests.
The isolated package passed the same 33,256 consumer tests.

The [replay](verify.py) checks the original verdict and reproduces
the previous audit hash by restoring just the duration row in memory.
The preceding order verifier accepts an optional comparison step and
retains its default behavior. The other 1,596 frozen results are unchanged.

## Four remaining audit cases

The candidate covers 192/196 (97.96%) with 119 valid and 73 invalid
results. These counts describe the audit sample only.

| Case | Expected | First remaining issue |
| --- | --- | --- |
| `suntest/xsd003a` | Valid | Recursive complex type through a repeating group |
| `MS-ModelGroups2006-07-15/mgO034` | Valid | Redefinition of an all group as a choice |
| `MS-Schema2006-07-15/schT10` | Valid | Attribute group restriction without self-reference |
| `MS-SimpleType2006-07-15/stE071` | Invalid | Fixed value on a union containing IDREFS |

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.99.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/dl99-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/dl99-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/dl99-feed" "-p:RestorePackagesPath=$PWD/obj/dl99-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/duration-library/verify.py $payload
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
$v = "0.57.0-alpha.99.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/dl99-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/dl99-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/dl99-feed" "-p:RestorePackagesPath=$PWD/obj/dl99-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/duration-library/verify.py $payload
```
