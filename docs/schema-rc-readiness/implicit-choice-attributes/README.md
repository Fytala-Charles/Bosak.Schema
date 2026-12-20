# Implicit attribute types on a complex choice

20 December 2026. Pre-implementation scope based on the
[single complex choice review](../single-complex-choice/README.md)
at ed69419e8f4127c54e61c2be8f0191ecdcf7d520.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4 through 3.6, 3.8 and 3.9 for absent local attribute
types, attribute uses, group definitions and the single required choice.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Use the existing canonical anySimpleType and untypedAtomic projection.
Admit unconstrained local attributes on the single complex child and
direct groups used by this choice. Preserve required uses and expanded
names. No general implicit attribute fallback, new fixed/default value
handling, explicit anySimpleType support or occurrence expansion.

## Qualification

The compiler identifies the single required complex choice before it
compiles attribute groups. It marks eligible local uses on the child and
in directly referenced groups of unconstrained attributes. The existing
attribute compiler supplies one canonical anySimpleType component.
A native test checks separate parent and child declarations, shared
type identity and untypedAtomic values. Public tests check independent
required uses, whitespace, empty values, qualified names, XML export
and refusal outside this profile.

Only three of 1,597 frozen outcomes changed from the
[previous package](../single-complex-choice/package-replay.json).
Both sessions accept attF003 and attMb008. Both reject attJ008 because
the child lacks its required bar attribute. Of 196 cases, 88 match
expected valid results, 60 match expected invalid results and 48 remain
unsupported.

In the 630 attribute controls, six more variants reach assessment,
adding 50 matching verdicts. The 18 prior missing fixed-value refusals
remain unchanged. Across the 99 type variants, 24 schemas using only
omissions or explicit strings yield 208 matching assessments. The other
75 include explicit anySimpleType and remain unsupported across 665
observations. The [offline comparison](../single-complex-choice/compare_types.py)
reproduced all 873 reference outcomes. These diagnostics do not imply
general support for explicit anySimpleType.

Release built with zero warnings and errors. All 2,455 internal and
32,827 public tests passed. All 32,827 isolated package tests passed.
No tests were skipped. The restored archive matched the feed, both
source test hosts matched the packaged assembly and all nine Core
dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.41.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ic-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ic-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ic-feed" "-p:RestorePackagesPath=$PWD/obj/ic-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/implicit-choice-attributes/verify.py $payload
```
