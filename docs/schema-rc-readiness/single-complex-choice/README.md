# Single required complex choice

20 December 2026. Pre-implementation scope based on the
[attribute review](../attribute-cases-review/README.md) at
3feb580c475331f9f6badfcb30abf7f21c1ced08 and main at
5d71b1f6cf34b691cd15aedb1fb8e7b6f07522ec.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2 through 3.6, 3.8 and 3.9 for attribute declarations and uses,
group references, local elements, complex types and choice particles.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit admission to one anonymous global owner with one required local
choice branch of named or anonymous attribute-only complex type.
Require a direct attribute declaration or reference alongside any groups. Preserve
expanded names, attribute group binding, choice occurrence and the
existing document budget. Keep omitted attribute types diagnostic only.
Exclude optional and repeated branches, mixed content and wildcards.

## Qualification

The compiler keeps a choice with one complex child. The existing choice
evaluator checks the selected name and occurrence, then assesses the
child container. Budgeting counts both parent and child attribute uses.
Both sessions reject attMa001 because unprefixed instance attributes
do not select global attributes in the target namespace. Qualifying
the integer attributes passes. Public tests also check child type
placement, independent use of the same attribute on both levels, typed
reads, lexical export, missing and repeated children and invalid values.

Only attMa001 changed across 1,597 frozen outcomes relative to the
[local key package](../local-key-scopes/package-replay.json).
The audit now has 86 expected valid results, 59 expected invalid
results and 51 unsupported cases. Of 630 attribute controls, 64
observations on eight newly compiling schemas match the independent
comparison. These are the named and inline attMa001 variants and the
explicit string versions of attF003, attJ008 and attMb008. All other
attribute controls retain their previous results. The 432 historical
group controls are unchanged. Three explicit string variants in the
309 earlier controls now yield their expected results.

## Omitted attribute types

The [verifier](verify.py) varies each omitted declaration independently
between omission, xs:string and xs:anySimpleType in declaration order.
The two declarations in each of attF003 and attMb008 give nine variants
each. The four in attJ008 give 81. Of 873 observations across 99 schemas,
25 compile and reach assessment on the three all-string variants.
The other 848 stop at compilation. Both public sessions agree.

The [offline comparison](compare_types.py) reproduces the original
instance verdicts across all 873 observations with lxml. Run
`python -B docs/schema-rc-readiness/single-complex-choice/compare_types.py $payload`
with the same inputs as below. These probes cannot establish type
identity. A future change should preserve the canonical anySimpleType
component and qualify the required group uses in attJ008 separately.
The original three cases remain unsupported.

Release built with zero warnings and errors. All 2,454 internal and
32,819 public tests passed. All 32,819 isolated package tests passed.
No tests were skipped. The restored archive matched the feed, both
source test hosts matched the packaged assembly and all nine Core
dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.40.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/scc-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/scc-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/scc-feed" "-p:RestorePackagesPath=$PWD/obj/scc-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/single-complex-choice/verify.py $payload
```
