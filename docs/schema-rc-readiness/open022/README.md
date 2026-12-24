# Restricting a repeated sequence wildcard

24 December 2026. Scope recorded before implementation against
[the investigation](../open022-review/README.md) at 120316809b31b46815b8961de6bef175b7e4302e.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.4, 3.8, 3.9 and 3.10 govern complex type restriction, sequence
groups, occurrence ranges and wildcard matching. The [open022 fixture](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/saxonData/Open/open022.xsd)
is pinned separately at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to a no-target-namespace schema with one global element
and a named sequence of one finite lax wildcard occurring zero or more
times. An optional direct restriction has an empty sequence and may
close the content or retain a finite lax subset in interleave or suffix
mode. With no other particles, both modes recognize the same child
sequences. Keep the 16-child assessment limit and existing unsupported
results for nested or attributed undeclared children. General particle
restriction, other occurrence ranges and changes in processing strength
remain outside this step.

## Resolution and assessment

The [compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
recognizes the isolated particle and uses the existing interleave plan.
The base admits up to eight explicit namespace URIs. The derived type
retains the resolved base type and restriction flag. A finite lax
restriction that adds a namespace is invalid. The [focused tests](../../../tests/Bosak.Schema.Tests/OpenWildcardRestrictionTests.cs)
also exercise a proper subset, aliases and the 16/17 boundary.

## Qualification

The [replay](verify.py) uses the previously admitted open, suffix and
closed controls as independent expectations. Five more catalogs compile
successfully, including the base alone and both explicit and default
interleave mode. Two additional restrictions are invalid. The totals
are 13 valid, four invalid and 133 unsupported catalogs. Each session
checks 2,550 observations, 200 ordered child values and 77 XML exports.

Both sessions validate the original instance and preserve 42 then 97.
The other 1,596 frozen outcomes stay unchanged. Sample coverage reaches
190/196 (96.9%) with 118 valid and 72 invalid matches. Three cases stop
during assembly and three during compilation with unchanged reasons.
Signed beta.12 remains the release baseline. RC promotion stays on hold.

The Release build passed 2,511 internal tests and 33,256 consumer tests.
The isolated local package passed the same 33,256 consumer tests.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.85.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/op85-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/op85-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/op85-feed" "-p:RestorePackagesPath=$PWD/obj/op85-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/open022/verify.py $payload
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
$v = "0.57.0-alpha.85.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/op85-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/op85-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/op85-feed" "-p:RestorePackagesPath=$PWD/obj/op85-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/open022/verify.py $payload
```
