# Recursive attribute path assertions

21 December 2026. Pre-implementation scope based on the
[recursive subtree review](../recursive-subtree-review/README.md)
at a6023606c05cc8dff38a3d75dad95bc7f08ecd40 and finite paths at d8faa85956f166688b8c3df37738e30e5a2a9a9d.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4, 3.8, 3.9 and 3.13.4.1 for local attributes, type references, occurrence and assertion scope.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Retain the [finite path XPath and function pins](../finite-attribute-paths/README.md)
and assertion semantics. Extend only the existing optional named cycle
to two distinct target types, each declaring one optional string
attribute and one optional return particle. The second may assert a
count on the first attribute within its own subtree. Preserve the
16-element total budget, explicit occurrence limits and session limits.
No general recursive type resolution, wildcard attributes or new axes.

## Qualification

The original d4_3_15ii32 schema compiles in both sessions. Its absolute
attribute path fails at assessment. Replacing it with the relative path
or removing the assertion admits the original instance. Setting all
four particle maxima to one gives the same three results. The historical
maximum-five diagnostic remains outside the named cycle profile.

The [verifier](verify.py) reproduces 21 path observations and the
earlier control matrices. The public tests include separate sibling
owners, an enclosing key, repeated labels, malformed sequence order,
and deep and wide trees at and beyond the shared 16-element limit.
The compiler binds the two target types before connecting their return
particles to the root. The general recursion guard remains in place.

Only d4_3_15ii32 changes among 1,597 frozen outcomes. Restoring its
prior refusal in memory reproduces the [finite audit digest](../finite-attribute-paths/package-replay.json).
The audit now has 99 expected valid results, 64 expected invalid results
and 33 unsupported cases.

Release built with zero warnings and errors. All 2,463 internal tests
and 33,037 public tests passed. All 33,037 public tests passed again
against the isolated package. No tests were skipped. The feed and
restored archive matched, the three hosts used the packaged assembly
and all nine Core dependencies matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.57.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/rpath-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/rpath-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/rpath-feed" "-p:RestorePackagesPath=$PWD/obj/rpath-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/recursive-attribute-paths/verify.py $payload
```
