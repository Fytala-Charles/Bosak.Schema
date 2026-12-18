# Optional sequence with one required local element

18 December 2026. Recorded before implementation on Schema
a0886ab418ab1085ad1b7c1ff68a0fd2713434ff, following the
[post-212 review](../after-212/README.md). Target 0.57 development.
Signed beta.12 remains the published baseline. Keep RC promotion on hold.

## Adoption and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.8.4.1-3 and 3.9.4.2-3 on model group and particle acceptance,
3.3.2 on the local declaration and 3.9.2 on occurrence mapping.
The frozen [test corpus](../audit-97/FREEZE.json) has separate provenance.

Admit only a no-namespace schema with one global element using one named
complex type. Its only member must be a sequence with explicit minimum
zero and omitted maximum. Require a single directly named local element
with default type and default occurrence bounds. The sequence accepts
zero or one such element. Preserve existing anyType terminal limits,
type projection, ownership, cancellation and occurrence budgets.

Exclude references, sibling particles, explicit child bounds, explicit
types, nested groups, mixed content, application attributes and defaults
from this new path. Keep existing specialized admissions intact.

## Implementation

[NativeNestedSchema](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
recognizes the shape in the compiled schema. It passes bounds of zero
and one to the existing singleton particle path. The local element
keeps its name and type. The compiler does not edit the source or apply
the minimum independently to multiple members. The shape check applies
after catalog assembly. It places no new limit on the number of source
documents. The existing bounded integer occurrence parser still applies.

The [tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/OptionalSingletonSequenceTests.cs)
cover both native sessions, direct and catalog creation, cancellation,
empty and typed reads, wrong names and namespaces, duplicate children,
and refusals for extra members, nested groups, references, mixed content
and explicit child bounds or types.

## Local qualification

All 2,445 internal and 32,397 public tests passed. The same 32,397 public
tests passed against the restored 0.57.0-alpha.3.local package. The
[verifier](verify.py) checked the archive against the isolated cache, the
DLL against all test hosts and the nine Core dependency hashes against
the signed baseline. A second run reproduced the [receipt](package-replay.json).

Only mgG007 (valid) and mgG008 (invalid) changed across 1,597 observations
in 13 runs relative to PR 212. Reversing those two changes recovered
the prior audit hash. The other 12 run hashes matched unchanged. Both
sessions returned 47 expected valid and 25 expected invalid verdicts
across the 196 original instances, leaving 124 refusals in 110 groups.
No release was published.

## Reproduction

Use a fresh checkout with the pinned SDK and cached dependencies. Set
`$payload` to the retained signed beta.12 replay directory containing
Compare.dll and its frozen input files. The local version override is
for qualification only.

```powershell
$v = "0.57.0-alpha.3.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/seq-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/seq-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/seq-feed" "-p:RestorePackagesPath=$PWD/obj/seq-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/optional-singleton-sequence/verify.py $payload
```
