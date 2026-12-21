# String containment and inherited attribute presence

21 December 2026. Pre-implementation scope based on the
[six-case review](../current-date-child-assertion/README.md)
at bc36ee4412262eff6d47ebac1e677e3eae3dc0f7 and main at 96c0d37e98f970302c2847369f5fd439906e63d5.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4 and 3.13 for attribute uses, simple-content restriction and assertions.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Baseline [ascending integer assertions](../ascending-integer-assertion/README.md)
at 788f69f2bfa25418c5fa99e422af962f0a4d99d1. Limit the extension to
an inline restriction on the sole root in a no-namespace schema.
The named base extends xs:string with one optional local unqualified
xs:int attribute. Require contains($value, literal) on the restricted
string and a direct presence assertion on the inherited attribute.
Use ordinal matching and existing text budgets. No general XPath,
attribute redeclaration, new defaults or complex restriction chains.

## Findings

In Assert/assert_016 the base extends xs:string with an optional
xs:int attribute. The derived type keeps that declaration. Its
attribute assertion tests presence independently of the integer value.
Its assertion facet checks literal containment on the restricted atomic
string. The input text retains whitespace and the exported attribute
retains its spelling. Tests check the original declaration, derived
atomic type, escaped quotes, mixed case and text split by a comment.

The [six-case controls](../current-date-child-assertion/review.json)
include variants with one or both assertions removed. Those variants
retain their original refusals. Only the complete pair on this root
shape enters the new path.

## Qualification

The original Assert/assert_016/assert_016_2 passes in both sessions.
The audit now has 98 expected valid results, 63 expected invalid results
and 35 compile refusals. The [verifier](verify.py) reconstructs the
[previous audit digest](../ascending-integer-assertion/package-replay.json)
in memory after checking the new result. All other 1,596 outcomes across
the 13 frozen runs match.

The 72 controls combine three literals, four text inputs and six
attribute variants including absence, zero, both xs:int endpoints,
overflow and malformed input. Nine pass and 63 fail as expected.
Both sessions also reproduced the earlier control matrices.

Release built with zero warnings and errors. All 2,463 internal and
32,987 public tests passed. The isolated package passed the same
32,987 public tests. No tests were skipped. The feed and restored
archive matched, all test hosts used the packaged assembly and all
nine Core hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.54.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/scas-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/scas-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/scas-feed" "-p:RestorePackagesPath=$PWD/obj/scas-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/simple-content-assertions/verify.py $payload
```
