# Repeated scalar choices with substitutions

21 December 2026. Pre-implementation scope based on the
[42-case review](../remaining-42-review/README.md)
at b7e7e2257d0c20bbcf4a6b18d15558068e82c410 and main at ba1dce894c5f1c4c1efce2f155583740ac61001e.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4, 3.8 and 3.9 for substitution groups, local validity, choice and particle attribution.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Admit a required choice repeated up to a finite maximum of 2 through 1000.
Limit the extension to two singleton scalar branches, a qualified global
reference with substitutions and an unqualified local declaration, using
built-in Boolean or int types. Resolve each occurrence by expanded name.
No new nullable, unbounded, complex, wildcard or mixed alternatives.
Retain existing instance resource limits independently of schema validity.

## Behavior and limits

The compiler keeps two declarations and one outer bound. Each child
matches a head, a substitution member or the local declaration by expanded
name. The matching declaration supplies the scalar type. Binding a named
complex type preserves the terminal choice maximum. The branch order
does not determine which declaration wins.

The public tests cover both sessions, consecutive and alternating
members, missing or excessive children, unknown names, invalid lexical
forms, the configured numeric budget and preservation of XML spelling.
The internal tests check declaration identity and the logical 1,000
versus 1,001 boundary. The reader limits the complete input to 256
descendant nodes. Both large XML controls therefore return Unsupported.
A separate public maximum-two control accepts two children across
branches and rejects three.

## Qualification

The original MS-Element2006-07-15/elemZ020/elemZ020.v now passes in both
sessions. The 196-case audit has 94 expected valid results, 61 expected
invalid results and 41 compile refusals. The [verifier](verify.py)
checks the new verdict and reconstructs the earlier audit hash in
memory. All other 1,596 outcomes across the 13 frozen runs match the
[previous package](../named-grouped-fixed-integers/package-replay.json).

Of the [62 diagnostic observations](../remaining-42-review/review.json),
24 previously refused cases now produce 11 valid and 13 invalid results.
Each of the three maxima (2, 4 and 10) admits a single member, head
or local integer. Only 4 and 10 admit the original four children.
The other 38 observations and the earlier regression matrices are
unchanged.

Release built with zero warnings and errors. All 2,460 internal and
32,883 public tests passed. The isolated package passed the same
32,883 public tests. No tests were skipped. The feed and restored
archive matched, all test hosts used the packaged assembly and all
nine Core hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.48.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/rs-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/rs-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/rs-feed" "-p:RestorePackagesPath=$PWD/obj/rs-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/repeated-scalar-choice/verify.py $payload
```
