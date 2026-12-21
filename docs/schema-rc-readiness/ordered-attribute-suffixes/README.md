# Child count and ordered attribute suffixes

21 December 2026. Pre-implementation scope based on the
[six-case review](../current-date-child-assertion/README.md)
at bc36ee4412262eff6d47ebac1e677e3eae3dc0f7 and main at 801de93c36dfe1494a052fbdff2208ab97e851b2.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4, 3.8, 3.9 and 3.13 for attribute uses, simple content, repeated particles and assertions.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Baseline [simple-content assertions](../simple-content-assertions/README.md) at 94f841e211286d34b32a176fbaf453cda8e96785.
Limit adoption to a namespace-free sequence with a required nonnegative
count and a repeated integer extension with one required string attribute.
Recognize the paired count and adjacent numeric suffix expressions only.
Retain existing occurrence budgets and facet validation. General XPath,
arbitrary extension attributes and namespace changes remain outside scope.

## Findings

The integer extension previously rejected its required attribute before
the root assertions could bind. The compiler now checks both expressions
against the declared child, count, label and variable names. It retains
the existing simple type facets on child text and labels. Assessment
compares the typed count with the number of items and reads each label
in document order. XPath number() uses double precision, so consecutive
integers above the exact precision limit can compare equal. A singleton
satisfies the ordering assertion. The unbounded form retains the
16-item assessment limit.

## Qualification

Both public sessions accept Assert/assert_015/assert_015_2 and the
variants with annotations removed or a smaller bound. The assertion-free
variant remains unsupported. The audit has 99 expected valid results,
63 expected invalid results and 34 compile refusals. The [verifier](verify.py)
reconstructs the [prior digest](../simple-content-assertions/package-replay.json)
in memory. All other 1,596 results across 13 frozen runs match.

The 90 controls combine five count forms, six label pairs and three
integer values. Two pass and 88 fail as expected. The earlier control
matrices also pass. Release built with zero warnings and errors.
All 2,463 internal and 33,002 public tests passed, with 33,002 public
passes again against the isolated package. No tests were skipped.
The restored archive, test host assemblies and nine Core hashes matched.
No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.55.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ordsuf-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ordsuf-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ordsuf-feed" "-p:RestorePackagesPath=$PWD/obj/ordsuf-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/ordered-attribute-suffixes/verify.py $payload
```
