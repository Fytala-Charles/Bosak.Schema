# Attribute group restriction without self-reference

26 December 2026. Scope recorded before implementation against the
[duration library package](../duration-library/README.md) at 1bbb272bb753704f15c3fd92f2cc6faf0deae4aa.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2, 3.5, 3.6, 3.8 through 3.10 and 4.2.4 govern attribute
uses, groups, strict wildcard assessment and redefinition.
The [entry](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/schema/schT10_a.xsd)
and [dependency](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/schema/schT10_b.xsd)
are independently pinned at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the restriction to a same-namespace group with two optional
implicit attributes and a third optional typed attribute. Retain the
first, require a fixed value on the second and omit the third. Keep
the attributes unqualified. Support a strict choice across two named
empty owners sharing these uses and one named integer declaration.
Recursive wildcard use and general group restriction remain excluded.

## Qualification

Both sessions compiled the original two documents and accepted
`MS-Schema2006-07-15/schT10/schT10.v`. The two consuming types share
the replacement declarations. Both require att2 with the fixed value
bar and reject the omitted att11. The integer sibling retains its
two-digit constraint.

All 18 additional controls matched in both sessions. They include
both consumers, missing, changed and qualified attributes, unknown
children, an empty choice and the integer boundary. Sixteen entries
pass. Seventeen entries or a recursive wildcard return Unsupported.
The focused tests also check shared declaration identity, a new name
outside the original group and a required original attribute.

Release passed 2,541 internal tests and 33,256 public consumer tests.
The isolated package passed the same 33,256 consumer tests. The
[replay](verify.py) reproduces the previous audit hash by restoring
only the schT10 row in memory before checking prior gains. The other
1,596 frozen outcomes are unchanged.

## Three remaining audit cases

The candidate covers 193/196 (98.47%) with 120 valid and 73 invalid
results. These counts describe the audit sample only.

| Case | Expected | First remaining issue |
| --- | --- | --- |
| `suntest/xsd003a` | Valid | Recursive complex type through a repeating group |
| `MS-ModelGroups2006-07-15/mgO034` | Valid | Redefinition of a singleton all group as a choice |
| `MS-SimpleType2006-07-15/stE071` | Invalid | Fixed value on a union containing IDREFS |

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.100.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/gr100-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/gr100-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/gr100-feed" "-p:RestorePackagesPath=$PWD/obj/gr100-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/group-restriction/verify.py $payload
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
$v = "0.57.0-alpha.100.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/gr100-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/gr100-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/gr100-feed" "-p:RestorePackagesPath=$PWD/obj/gr100-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/group-restriction/verify.py $payload
```
