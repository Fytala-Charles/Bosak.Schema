# Versioning metadata on totalDigits

21 December 2026. Pre-implementation scope based on the
[six-case review](../current-date-child-assertion/README.md)
at bc36ee4412262eff6d47ebac1e677e3eae3dc0f7 and main at ebf2592e990b8b800e991a1aff1727477908c38d.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
section 4.2.2 (conditional inclusion).
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Extend the [existing metadata rule](../ASSERTION-METADATA-ADOPTION.md)
only to xs:totalDigits. Ignore unknown attributes in the versioning
namespace without the optional warning. Preserve all six case-sensitive
controls, current availability limits, digit checks and assertion
semantics. No new behavior on other elements or namespaces.

## Findings

VC/vc_005 uses lowercase maxversion on a three-digit facet and
lowercase minversion on an even-number assertion. Both constraints
remain active. The original 301 fits the digit limit and fails parity.
An even value of 1000 isolates the digit constraint.

The [replay](verify.py) compares both public sessions on 0, 300, 301,
1000 and 1001. It uses four variants of the original schema, changing
the assertion threshold to 2.0 to make the effect of casing observable.
Zero always fails the positiveInteger restriction.

| Digit metadata at 1.0 | Assertion metadata at 2.0 | Accepted values |
| --- | --- | --- |
| maxversion | minversion | 300 |
| maxVersion | minversion | 300, 1000 |
| maxversion | minVersion | 300, 301 |
| maxVersion | minVersion | 300, 301, 1000, 1001 |

The public tests exercise direct and catalog compilation, namespace
aliases, malformed version bounds and empty and nonempty availability
conditions. The [previous six-case review](../current-date-child-assertion/review.json)
retains its original evidence. Of 32 observations only the original
VC/vc_005 and its no-min variant move from assembly refusal to Invalid.

## Qualification

The audit now has 96 expected valid results, 63 expected invalid results
and 37 compile refusals. The verifier checks the new verdict and
reconstructs the [previous audit digest](../current-date-child-assertion/package-replay.json)
in memory. All other 1,596 outcomes across the 13 frozen runs match.
The historical control matrices also passed.

Release built with zero warnings and errors. All 2,462 internal and
32,947 public tests passed. The isolated package passed the same
32,947 public tests. No tests were skipped. The feed and restored
archive matched, all test hosts used the packaged assembly and all
nine Core hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.52.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/tdv-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/tdv-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/tdv-feed" "-p:RestorePackagesPath=$PWD/obj/tdv-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/totaldigits-version-metadata/verify.py $payload
```
