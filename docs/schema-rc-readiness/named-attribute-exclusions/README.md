# Named strict attribute wildcard with supplied integer libraries

23 December 2026. Pre-implementation scope based on the
[attribute review](../imported-attribute-review/README.md)
at 5af784320b43c36cc7b5bdd8d926a83293e7c4d2 and main at 8fbed84ac5e4c3d88c2ed93aabcc215cafcf5a30.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.3, 3.4, 3.10 and 4.2 for global attributes, root
type binding, complex types, wildcard exclusions and imports.
W3C fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the addition to one named strict wildcard type referenced by
the root, one entry integer attribute and two supplied integer attribute
libraries. Resolve excluded QNames at the wildcard and use literal
namespace names. Admit bounded relative foreign tokens only in negative
lists backed by supplied declarations. Preserve the existing inline,
lax and skip rules and closed catalog lookup. No document fetching.

## Qualification

The original s3_10_6ii02 compiles and assesses invalid in both sessions.
The other 1,596 frozen results match the singleton package. The audit
now has 108 valid, 69 invalid and 19 unsupported cases. The remaining
11 assembly and eight compilation refusals retain their earlier reasons.

The [verifier](verify.py) checks 840 observations. Thirteen named
variants now compile and match the corresponding absolute inline
controls, including the independent namespace and QName exclusions.
A relative foreign token in a positive namespace list remains outside
this profile. The historical absolute variant of s3_10_6ii02 now also
assesses invalid. Its result is checked separately from the original.

Both sessions agree on 81 typed reads and preserve lexical forms on
export. Internal tests verify named type identity and the canonical
imported attribute among three declarations with the same local name.
The Release build passed 2,485 internal and 33,198 consumer tests.
The isolated package passed all 33,198 consumer tests. Signed beta.12
remains the release baseline and RC promotion stays on hold.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.73.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/na73-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/na73-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/na73-feed" "-p:RestorePackagesPath=$PWD/obj/na73-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/named-attribute-exclusions/verify.py $payload
```
