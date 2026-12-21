# Local attribute group redefinitions

20 December 2026. Pre-implementation scope based on the
[six-case review](../remaining-attribute-cases/README.md)
at ac1fd767ecacd44053733ecc63e655bcd923c5b1 and mixed candidate 65c623ca2980a20682154a3abbb5afccadb7fa7e.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.5, 3.6, 4.2.2 and 4.2.4 for attributes, includes and redefinition.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit additions to closed no-namespace catalogs. Support an identity
redefinition, a single local attribute after the self reference, or
an include or group redefine followed by a group extension referencing
the first library. Preserve existing source QName resolution and the
separate chameleon rules. Missing fixed attribute synthesis and general
recursive or arbitrary multi-document composition remain outside scope.

## Qualification

The identity form retains the original group in its source. For a
local extension the compiler binds the original uses at the self
reference, preserving their source namespace bindings. The added
optional attribute can omit its type or specify xs:int or xs:string.
Paired directives must resolve to distinct supplied libraries.
The first must directly supply the referenced group.

Only four results changed across the 1,597 frozen outcomes relative
to the [mixed package](../mixed-attribute-groups/package-replay.json).
Both sessions reject attgC006 because 38 differs from the fixed 37.
They accept attgC007, attgC036 and attgC038. Of 196 cases, 92 match
expected valid results, 61 match expected invalid results and 43
remain unsupported. Only attQ019 remains from the ten attribute cases.

The 1,476-observation replay checks 116 additional observations on
12 redefinition variants. Of these, 104 match the independent comparison
and 12 return Unsupported when the child omits a fixed value. The
verifier checks those exact probe names. The 42 grouped mixed controls
retain their verdicts. The 432 earlier group controls are unchanged.

Public tests exercise both sessions, independent type prefix resolution,
fixed value equality, implicit and explicit local strings, required
uses, missing libraries and repeated targets. An intermediate local
package (.43) failed the added explicit string test. The final .44
build and isolated consumer passed it.

Release built with zero warnings and errors. All 2,455 internal and
32,844 public tests passed. All 32,844 isolated package tests passed.
No tests were skipped. The restored archive matched its feed and
the source test hosts matched the assembly. All nine Core pins
matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.44.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/rgg-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/rgg-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/rgg-feed" "-p:RestorePackagesPath=$PWD/obj/rgg-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/local-group-redefinitions/verify.py $payload
```
