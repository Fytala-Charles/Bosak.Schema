# Boolean simple content with an implicit attribute

23 December 2026. Pre-implementation review against 19a3e712ff5618942da4c07b6d387e7f0398e387
and the [addB148 package](../addb148/package-replay.json) built at
f70fee851aad018fe9a7f96ac4d70b172fccc8f7.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/ElemDecl/valueConstraint/valueConstraint00402m/valueConstraint00402m5.xsd)
declares an implicit anyType root and a second global element E with
fixed true. Its named type extends xs:boolean with an optional attribute
of implicit anySimpleType. The original instance selects only root.
The [review](review.py) also selects E directly in 30 variants.
The [prior results](review.json) show 15 Boolean base refusals, five
implicit attribute refusals and eight complex value constraint refusals.
Only two unconstrained string controls compile.

## Specification adoption and limits

Use [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.3, 3.4 and 3.5 for attribute declarations and uses,
global element value constraints and simple-content extension.
Use [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.3.2 for Boolean values and lexical forms. Both revisions are
the 5 April 2012 Recommendations.

Limit the addition to named global complex types directly extending
xs:boolean with one optional unqualified implicit attribute. Support
unconstrained or fixed global elements. Compile fixed literals eagerly,
compare supplied values in Boolean value space and supply the original
fixed lexical form on empty content. Preserve schema-supplied provenance
and export. Defaults, nested owners, assertions, wildcards, explicit
attribute types and general complex value constraints stay outside this
addition. Keep existing eager compilation and scalar capacity checks.

## Qualification

The [verifier](verify.py) checks all 360 controls against the original
receipt and explicit Boolean expectations. Three Boolean variants with
an implicit attribute now compile. A malformed fixed literal is invalid
even if the instance would select the sibling. The default variant
remains unsupported. The other 25 variants retain all prior results.

A single named complex type may appear alongside global elements with
no child declarations. Both the single-root and anyType sibling paths
bind the fixed value on each declaration. Tests exercise distinct fixed
values on a shared type, typed Boolean reads, preservation of supplied
whitespace, omitted fixed text, implicit attribute values and XML export
in both sessions. Whitespace-only text is supplied and invalid.

The original validates in both sessions. The other 1,596 frozen results
match the addB148 package. The audit has 114 valid, 69 invalid and
13 unsupported results. Six assembly and seven compilation refusals
retain their original reasons. The Release build passed 2,494 internal
and 33,250 consumer tests. All 33,250 consumer tests passed against
the isolated package. Signed beta.12 remains the release baseline.

Use the original isolated alpha.77 DLL as $library to reproduce the
pre-change review with the signed beta.12 replay directory as $payload.

```powershell
python -B docs/schema-rc-readiness/boolean-simple-content/review.py $payload $library
```

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.78.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/bs78-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/bs78-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/bs78-feed" "-p:RestorePackagesPath=$PWD/obj/bs78-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/boolean-simple-content/verify.py $payload
```
