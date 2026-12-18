# Namespaced integer content with an optional local attribute

18 December 2026. Recorded before implementation on Schema
22d5ebcde295b8d904a6d6890490fada61b0449e following the
[post-213 audit](../after-213/README.md). Target 0.57 development.
Signed beta.12 remains the release baseline. Keep RC promotion on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.2.2, 3.2.4, 3.3.2, 3.3.4, 3.4.2, 3.4.4 and 3.5.4 for
namespace mapping, attribute uses, extension and assessment. Use
[XSD 1.1 Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#int)
sections 3.4.13 and 3.4.17 for integer and signed 32-bit values.
The [earlier adoption](../FOLLOWUP77-ADOPTION.md) records the source
hashes. The [frozen fixtures](../audit-97/FREEZE.json) have separate provenance.

Extend the existing native int path only for a named type and a single
global element in the same nonempty target namespace. Require a direct
xs:int extension with one explicitly typed optional local xs:int
attribute in no namespace. Preserve the existing namespace policy.
Exclude inline restrictions, qualified attributes, references, defaults,
repeated owners and additional declarations from the new admission.
Preserve existing behavior for schemas without a target namespace.

## Implementation

[NativeDecimalSchema](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs)
checks the expanded name of the type selected by the global element.
The existing local attribute compiler resolves the type and form of the
attribute independently. The element value and the attribute retain
their own signed 32-bit bounds. No new namespace resolution is performed.

The [tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/NamespacedIntContentTests.cs)
exercise direct and catalog creation for both native sessions, alternate
prefixes, relative and absolute namespace names, incorrect namespaces,
attribute absence, typed reads, detached export, cancellation, invalid
lexical forms, overflow and exclusions.

## Local qualification

All 2,445 internal and 32,404 public tests passed without skips. The
same 32,404 public tests passed against the restored 0.57.0-alpha.4.local
package. The [verifier](verify.py) checked the archive against the isolated
cache, compared the library with both source test hosts and the package
test host, and verified nine Core dependency hashes. A second run reproduced
the [receipt](package-replay.json).

Only the Positive and Negative instances of derivationmethod00102m2 changed
across 1,597 observations. Reversing those two changes recovered the PR 213
audit hash. All 12 other run hashes matched unchanged. The source and package
audit outputs were identical. Both sessions returned 48 expected valid and
26 expected invalid verdicts. The other 122 instances in 109 groups
remain unsupported. The local package was not published.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.4.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/int-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/int-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/int-feed" "-p:RestorePackagesPath=$PWD/obj/int-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/namespaced-int-content/verify.py $payload
```
