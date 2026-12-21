# Omitted fixed integers on nested anonymous owners

21 December 2026. Pre-implementation scope based on the
[omission study](../imported-choice-attributes/README.md)
at 5f10dd386877b3637f21d54a2e11e44ec92079d6 and main at 497983c549b2b85ea72950e1cc059b957ae6b3d1.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4, 3.5 and 3.6 for attribute value constraints, local validity, schema contributions and group uses.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit synthesis to nested anonymous empty owners with one to three
optional unqualified local uses. One has a fixed xs:int and the rest
are unconstrained int, string or implicit anySimpleType uses. No new
support for roots, named types, global references, nil, wildcard uses,
assertions, defaults or multiple constrained attributes. Preserve
supplied lexical forms, declaration identity and the original input.

## Qualification

The nested assessment path checks the owner and its local uses before
invoking the existing fixed-value reader. The supplied attribute keeps
its declaration, type, schema lexical form and owner position. A native
test distinguishes supplied and explicit occurrences of the same
declaration. Consumer tests verify both exports, typed reads, repeated
owners, wrong values, missing required attributes and refusal outside
the one-constraint and three-use limits.

All 1,597 frozen outcomes are identical to the
[imported choice package](../imported-choice-attributes/package-replay.json).
The audit remains at 93 expected valid results, 61 expected invalid
results and 42 unsupported. The changes concern omission probes added
during investigation. The original attgC006 and attgC007 instances
already supply the constrained attribute.

| Diagnostic matrix | Newly valid | Newly invalid |
| --- | ---: | ---: |
| 630 attribute observations | 20 | 10 |
| 1,476 remaining-case observations | 17 | 10 |
| 288 synthetic observations | 6 | 0 |

Both sessions agree on all observations. The two catalog matrices
overlap. Their 57 changed observations match the independent verdicts
and include 20 invalid instances with unexpected attributes. The
[readback probe](FixedProbe.cs) checks both XML exports and typed
readback on all 37 newly valid catalog observations.

The [synthetic controls](fixed_controls.py) use the original 48
schemas and six instances each. The six anonymous nested fixed
omissions now pass with both direct and grouped declarations.
Eleven of 24 fixed omissions receive values. The remaining 13 consist
of three anonymous grouped roots, six named roots and four nested
named types with fewer than three uses. All 24 unconstrained omission
cases still preserve absence.

Release built with zero warnings and errors. All 2,457 internal and
32,860 public tests passed. All 32,860 isolated package tests passed.
No tests were skipped. The restored archive matched its feed and
the source test hosts matched the assembly. All nine Core pins
matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.46.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/nf-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/nf-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/nf-feed" "-p:RestorePackagesPath=$PWD/obj/nf-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/nested-fixed-integers/verify.py $payload
```
