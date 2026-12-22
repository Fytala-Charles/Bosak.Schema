# Required lax wildcards in mixed address alternatives

22 December 2026. Pre-implementation scope based on the
[address review](../address-alternatives-review/README.md)
at 60745be9ff73f900e3e5a4f25b2e59431d3ae076 and main at 0e04f9cccc65867079d0b4be1ad4565ddd790507.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3, 3.4, 3.8, 3.9, 3.10 and 3.12 for mixed extensions,
ordered particles, wildcard attribution and type alternatives.
W3C fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the change to the existing named mixed lax profile. Honor the
wildcard minimum before giving the first eligible declared particle
priority. Retain the existing child capacity, selector grammar and
namespace constraints. No general wildcard or XPath support is added.

## Qualification

The original s3_12ii04 now compiles and assesses invalid in both sessions.
The other 1,596 frozen results match the mixed title package. The audit
has 107 valid, 68 invalid and 21 unsupported results. The Release build
passed 2,482 internal and 33,170 consumer tests. All 33,170 consumer
tests also passed against the isolated package.

The [verification script](verify.py) reuses the 670 review controls.
Four previously refused schema variants now compile. The optional,
strict and namespace-constrained controls retain their original results.
A second required wildcard can consume a province element. In the
can-extra-can control no subsequent province starts the suffix, so
five wildcard children exceed the four-child capacity.

CheckKnownLaxValues in NativeKnownLax.cs counts element states with
typed values. Each selected address contributes five here, including
the mixed address itself, a street and three declared leaves. Three
such addresses and one empty mixed fallback pass at 16. Adding a street
to that fallback returns Unsupported at 17. Four selected addresses
would need 20. Both boundary probes pass without raising the limit.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.71.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/aw71-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/aw71-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/aw71-feed" "-p:RestorePackagesPath=$PWD/obj/aw71-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/required-address-wildcards/verify.py $payload
```
