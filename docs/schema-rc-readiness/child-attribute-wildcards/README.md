# Child attribute wildcards and repeated choice

20 December 2026. Pre-implementation scope against
4722ba1d9f3790ed59c2c25ca77300c34d694d34 following the
[direct import candidate](../imported-integer-attributes/README.md).

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.3.4, 3.4.4, 3.8.4, 3.9.4, 3.10 and 4.2
for attribute declarations, local element assessment, choice particles,
wildcards and imports. Retain [Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)
section 3.4.13 for integers. The separate W3C test revision is
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the new path to a single inline root with a singleton sequence
or a choice of two to eight distinct local empty elements. Each child
has one attribute wildcard. Keep the closed catalog and namespace rules
for imported integer declarations. Preserve the existing partial projection
for unvalidated attributes and their owners. Use the existing 16-child
and 64-attribute representation limits. Preserve declared occurrence bounds
including unbounded. Exceeding representation capacity is unsupported.
No general repeated complex content or full PSVI claim.

## Results

Both sessions reject xsd021.n00 because a declared integer under laxAny
has a malformed value. They accept xsd021.v00 with all 14 original children,
including malformed values under skip and declared foreign integers under
strict. The [verifier](verify.py) reconstructs the prior audit hash by
reversing exactly those two admissions. The other 12 frozen outputs retain
their hashes. The 196-case audit now contains 77 expected valid and 51
expected invalid results, with 68 unsupported cases in 68 groups.

Of the [3,528 diagnostic observations](../xsd021-review/README.md) per
session, 1,512 previously stopped at compilation and another 92 stopped
at assessment before this change. Those 1,604 now yield 638 valid and
966 invalid results. The controls include the original pair. Altered
schemas do not contribute additional upstream passes.

## Projection and limits

The child path is the original zero-based element position. Declared lax
and strict attributes retain their global declaration and typed value.
Skipped and unknown lax values have no governing declaration. They carry
anySimpleType and an untypedAtomic value. The child and root then project
as anyType with their string values, preserving whitespace. A later invalid
attribute still rejects the complete document. A child without unvalidated
attributes retains its empty type.

At most 16 children, 16 attributes per element and 64 attributes per
document are supported. The existing dynamic value and string limits
also apply. A declared maximum of 16 rejects a seventeenth child as invalid.
With an unbounded choice, a seventeenth child exceeds representation capacity.

## Historical contracts

The original JSON and case names are unchanged. LEA-019, LEA-023,
SEA-017 through SEA-019 and SEA-021 through SEA-023 formerly expected
Unsupported. Both public sessions now assert valid assessment and read
the original child attribute values. The native NestedUnknown and
NestedBoundary proofs check partial owners, absent declarations and
untypedAtomic values. Named and deeper owners remain outside this extension.
The [new public tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/ChildAttributeWildcardTests.cs)
also exercise lifetime, owner paths, mixed typed and untyped values,
namespace exclusions, ambiguous choices and resource limits.

## Qualification

The Release build completed with zero warnings and errors. All 2,451 internal
and 32,737 public tests passed. The isolated local package passed the same
32,737 public tests. Neither run skipped any tests. The package assembly
matched both source test hosts and the restored consumer. The nine signed
Core dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.30.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/cw-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/cw-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/cw-feed" "-p:RestorePackagesPath=$PWD/obj/cw-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/child-attribute-wildcards/verify.py $payload
```
