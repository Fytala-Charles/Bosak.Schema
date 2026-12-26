# Repeating root references through a model group

26 December 2026. Recorded before implementation against the
[fixed union candidate](../fixed-idrefs-union/README.md)
at 16c798cd70169a489dc59d385f96f1775605fe57.

## Specification and limits

[XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`),
sections 3.2 through 3.9 and 4.2.4 cover attribute and element declarations,
complex types, groups, particles and redefinition. The original
[entry](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/combined/xsd003a/xsd003a.xsd)
and [module](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/combined/xsd003a/xsd003.xsdmod)
are pinned separately at 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the new shape to a qualified root whose named complex type
uses a sequence group containing just a zero-to-unbounded reference
to that root and an attribute group referencing one optional global
attribute of a named, facet-free string restriction. Enforce three
levels and 16 elements including the root. Beyond either bound return
Unsupported. Retain the singleton enumeration and chameleon rules.

## Qualification

Both scalar and node sessions compiled the two original documents
and accepted `suntest/xsd003a/xsd003a.v00` with its qualified
attribute and four child elements. The existing recursive traversal
uses the global declaration again for each child. The element budget
is shared across siblings and descendants.

The eleven [package controls](verify.py) include an empty root, 15
siblings, nested values, attributes on all 16 elements, three capacity
refusals and four invalid documents. The unit tests independently
exercise a renamed graph and preserve the singleton enumeration rules.

Release passed 2,549 internal tests and 33,256 public consumer tests.
The isolated package passed the same 33,256 consumer tests. Restoring
only the xsd003a row in memory reproduces the previous audit hash.
The other 1,596 frozen outcomes are unchanged.

## Audit result

All 196 original instances have the expected result in both sessions.
There are 122 valid, 74 invalid and zero unsupported results. This
completes this sample only. The profile remains bounded and the audit
does not establish general XSD conformance. Signed beta.12 remains
the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.103.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/rg103-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/rg103-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/rg103-feed" "-p:RestorePackagesPath=$PWD/obj/rg103-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/recursive-root-group/verify.py $payload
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
$v = "0.57.0-alpha.103.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/rg103-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/rg103-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/rg103-feed" "-p:RestorePackagesPath=$PWD/obj/rg103-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/recursive-root-group/verify.py $payload
```
