# Strict ascending order on repeated integer children

21 December 2026. Pre-implementation scope based on the
[six-case review](../current-date-child-assertion/README.md)
at bc36ee4412262eff6d47ebac1e677e3eae3dc0f7 and main at 28835e2401cf4b37fe5d3b1a9c36954a6c0a3003.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.4, 3.8, 3.9, 3.13 and 3.15 for complex type validity, particles, assertions and annotations.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Baseline [version metadata](../totaldigits-version-metadata/README.md)
at 0f92a76f1d906903df1269618c28d1a86fe60e5d. Extend the existing
annotation wrapper checks to assertion facets. Admit the single quantified
comparison in assert_026 on a named root type with one required repeated
local integer particle. Require matching variable references and child
names. Evaluate adjacent typed integers with strict less-than after
individual facet checks. Retain the 16-value assessment budget and
existing integer limits. No general quantified XPath extension.

## Behavior and limits

The compiler recognizes the following expression form after collapsing
XML whitespace. The variable and child name can differ. The two uses
of the variable must refer to the quantified variable and both child
names must select the declared local particle.

```xml
<xs:assert test="every $v in y[position() lt last()] satisfies ($v lt $v/following-sibling::y[1])"/>
```

The schema has one global element and one named complex type containing
a single sequence. Each child supplies one typed integer. The evaluator
checks adjacent values in document order without sorting or converting
to floating point. A singleton has no adjacent pair and passes the
order check. The required particle rejects an empty sequence. Numeric
duplicates such as 2 and 02 fail. The original positiveInteger and
even-value checks still run independently.

The existing annotation reader checks wrapper order, multiplicity,
identifiers and payloads on xs:assertion. The public tests check malformed
wrappers, mismatched variables, sibling names, namespace mismatches,
typed readback and original XML spelling. A 17th matching child exceeds
the unbounded assessment budget. Exceeding a smaller declared maximum
is a validity failure.

## Qualification

The original Assert/assert_026/assert_026_2 passes in both sessions.
The audit now has 97 expected valid results, 63 expected invalid results
and 36 compile refusals. The [verifier](verify.py) reconstructs the
[previous audit digest](../totaldigits-version-metadata/package-replay.json)
in memory after checking the new result. All other 1,596 outcomes across
the 13 frozen runs match.

The 44 controls cover 11 sequences with and without annotations and with
a maximum of five or unbounded. Both sessions agree throughout. Three
[earlier observations](../current-date-child-assertion/review.json) now
pass for assert_026, covering the original, annotation-free and bounded
variants. The other historical controls retain their expected results.

Release built with zero warnings and errors. All 2,462 internal and
32,968 public tests passed. The isolated package passed the same
32,968 public tests. No tests were skipped. The feed and restored
archive matched, all test hosts used the packaged assembly and all
nine Core hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.53.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ascseq-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ascseq-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ascseq-feed" "-p:RestorePackagesPath=$PWD/obj/ascseq-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/ascending-integer-assertion/verify.py $payload
```
