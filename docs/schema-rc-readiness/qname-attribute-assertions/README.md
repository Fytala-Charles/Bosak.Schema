# QName equality on repeated empty children

21 December 2026. Pre-implementation scope based on the
[QName review](../identity-attribute-assertions/README.md)
at 8c7f43c329a40b62215e25f9090eeaecd10360f4 and main at 0d4bcea54e50ad26a769118f4a1acd93fbd46771.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.4, 3.8, 3.9 and 3.13 for typed attributes, particles and assertions.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Use the existing built-in QName parser and expanded-name equality.
Limit adoption to one required unqualified QName attribute on a local
anonymous empty child in the sole sequence of a no-namespace root.
Admit a single @attribute eq prefix:QName('prefix:local') assertion
with ASCII names. Bind the constructor and literal in schema scope,
the attribute in instance scope. No general XPath extension. Qualify
finite maxima through 16 and unbounded repetition under the existing
16-owner assessment capacity. No change to public resource limits.

## Behavior and limits

The compiler resolves the QName constructor prefix and the literal
using the namespace bindings on the assertion. During assessment the
existing QName parser resolves the supplied attribute in each child
element scope. Equality checks both the namespace URI and local name.
The original attribute spelling and namespace declarations survive XML
export. Native tests verify shared declaration identity, type and distinct
owner paths for aliased values.

For finite maxima the particle count controls validity. The public tests
exercise an excess occurrence at 1 and 16. For unbounded repetition the
existing sequence budget admits 16 matching owners and refuses the 17th
as Unsupported. An undeclared instance prefix, a rebound namespace, a
wrong local name or a missing required value is Invalid. Unresolved
schema prefixes and other assertion expressions remain Unsupported.

## Qualification

The original Assert/assert024/assert024.v1.xml passes in both sessions.
The audit now has 95 expected valid results, 62 expected invalid results
and 39 compiler refusals. The [verifier](verify.py) checks the original
verdict and reconstructs the [previous audit digest](../identity-attribute-assertions/package-replay.json)
in memory. All other 1,596 outcomes across 13 frozen runs match.

Of the 32 QName controls, 16 asserted observations now receive verdicts.
The original input passes at maxima 1, 2, 16 and unbounded. The different
namespace, mixed local names and missing attribute controls fail at each
maximum. The 16 assertion-free controls are unchanged, including four
unbounded refusals. All 36 identity comparisons and earlier matrices pass.

Release built with zero warnings and errors. All 2,462 internal and
32,913 public tests passed. The isolated package passed the same
32,913 public tests. No tests were skipped. The feed and restored
archive matched, all test hosts used the packaged assembly and all
nine Core hashes matched. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.50.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/qn-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/qn-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/qn-feed" "-p:RestorePackagesPath=$PWD/obj/qn-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/qname-attribute-assertions/verify.py $payload
```
