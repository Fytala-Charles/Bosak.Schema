# Imported integer attributes

20 December 2026. Pre-implementation scope against a003ba8f1dd996c23b63c0b67fb5dfef8fd12fed
following the [xsd021 investigation](../xsd021-review/README.md).

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.10 and 4.2 for global attribute identity, wildcard
assessment and schema composition. Use [Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4.13 for integer. The separate W3C fixture revision is
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the new path to a closed catalog with one or two directly imported
attribute-only libraries, a single entry element with an attribute wildcard
and optional entry globals. Resolve built-in integer names in the original
source. Preserve the existing 16-declaration ceiling and bounded numeric
representation. Compare namespace names literally, including simple relative
tokens. Only schema locations resolve against catalog identifiers. Refuse
missing libraries on this path and unsupported declarations. Keep existing
strict, lax and skip assessment and projection limits. Repeated choice and
untyped child projection are separate work. Neither original xsd021 case
is expected to change.

## Results

The Release build completed with zero warnings and errors. All 2,451
internal tests and 32,724 public tests passed. The isolated local package
passed the same 32,724 public tests. Neither run skipped any tests. The
package assembly matched both source test hosts and the restored consumer.
The nine signed Core dependencies matched their pins. No package was published.

The [replay](verify.py) compares 13 frozen outputs with the string switch
checkpoint. All 1,597 results match byte for byte. The audit still has 76
expected valid results, 50 expected invalid results and 70 unsupported cases
across 69 groups. Signed beta.12 remains the release baseline.

The 72 newly compiled root controls cover three namespace mappings, three
nonempty import sets and eight wildcards. Each session now assesses 1,008
additional instances, with 372 valid and 636 invalid. The remaining 2,520
observations retain their earlier outcomes. A lax wildcard validates a
malformed value only when a matching declaration exists. Strict processing
requires the declaration. Skip preserves the input as untyped data. None of
these synthetic controls count toward upstream coverage.

The next isolated step is to preserve the owning child path and untyped
values when projecting skipped or undeclared lax attributes on a singleton
sequence child. Check source order, typed values, limits and both session
lifetimes before extending the model to repeated choice.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.29.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ia-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ia-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ia-feed" "-p:RestorePackagesPath=$PWD/obj/ia-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/imported-integer-attributes/verify.py $payload
```
