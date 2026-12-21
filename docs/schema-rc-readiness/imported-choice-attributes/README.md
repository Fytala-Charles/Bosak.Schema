# Imported attributes on a single choice branch

21 December 2026. Pre-implementation scope based on the
[six-case review](../remaining-attribute-cases/README.md)
at ac1fd767ecacd44053733ecc63e655bcd923c5b1 and group candidate f245a34ced9bf81bd9aa0cf5575423eda378f184.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4 through 3.6, 3.8, 3.9 and 4.2.5 for attribute uses, choice and import.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the new route to one closed import of global attributes and one
required local choice child using a local attribute group. Bind local
and foreign uses by expanded name. Preserve canonical anySimpleType on
omitted types. No network resolution, wildcard expansion, general import
graph support or changes to absent fixed values.

## Qualification

Both sessions accept attQ019. It is the only change among 1,597 frozen
outcomes relative to the [group redefinition package](../local-group-redefinitions/package-replay.json).
All ten attribute cases now match. The audit has 93 expected valid
results, 61 expected invalid results and 42 unsupported cases.
The 1,476-observation replay checks 33 new assessments for omitted,
string and integer foreign declarations. The earlier 630 controls
include 28 newly assessed named and inline choice observations. All
new verdicts agree with the independent comparisons.

One required local choice branch uses a local group with both local
declarations and foreign references. Its library contains global
attributes only. The catalog supplies both documents. A native test
verifies the imported declaration identity and canonical anySimpleType.
Consumer tests check lexical export, qualified names, independent
required uses, integer validation, closed loading and excluded types.

## Omitted fixed integers

The [48-schema matrix](fixed_controls.py) varies root versus nested
owner, named versus anonymous type, direct versus grouped uses,
one to three attributes and fixed versus unconstrained xs:int.
Each schema sees six instances. Both sessions agree on all 288
observations. The [readback probe](FixedProbe.cs) checks typed values
and export for every valid assessment. It confirms the supplied 37
appears at the correct owner in both exports and in both typed reads.

| Fixed owner | Supplied on omission | Unsupported on omission |
| --- | ---: | ---: |
| Anonymous root | 3 direct | 3 grouped |
| Named root | 0 | 6 |
| Anonymous nested child | 0 | 6 |
| Named nested child | 2 with three uses | 4 with one or two uses |

All 24 plain controls accept omission without adding a value. Both 37
and +037 pass throughout. The 24 fixed schemas reject 38. Malformed
integers and unknown attributes fail throughout.

The root path requires AllowsLocalFixedAttributeApplication. On the
ordinary nested path, AdmitsFixedIntegerGroup recognizes a named empty
type with three optional unqualified local uses, one fixed int and two
strings. Both direct and grouped forms satisfy it. The anonymous children
in attgC006 and attgC007 fall outside that condition. The next step is
to qualify omission for optional local fixed integers on those owners,
including declaration identity, schema-specified flags, typed reads
and augmented export. This change leaves synthesis behavior unchanged.

Release built with zero warnings and errors. All 2,456 internal and
32,852 public tests passed. All 32,852 isolated package tests passed.
No tests were skipped. The restored archive matched its feed and
the source test hosts matched the assembly. All nine Core pins
matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.45.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/qa-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/qa-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/qa-feed" "-p:RestorePackagesPath=$PWD/obj/qa-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/imported-choice-attributes/verify.py $payload
```
