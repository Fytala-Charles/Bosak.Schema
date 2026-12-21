# Assertions on defaulted ID and IDREF attributes

21 December 2026. Pre-implementation scope based on the
[42-case review](../remaining-42-review/README.md)
at b7e7e2257d0c20bbcf4a6b18d15558068e82c410 and main at 9250c406f6a6e576d2eb5b2749b4bc13ec59f514.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.2, 3.3.4, 3.4, 3.13 and 3.17 for attribute defaults, local validity, assertions and document identity.
W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

Baseline [repeated scalar choices](../repeated-scalar-choice/README.md)
at a99b5eae2fb3742f0af67a912b910b656ae1367c. Limit the extension to
a single named empty root type with optional local unqualified ID
and IDREF attributes, both defaulted. Admit one equality per attribute
using //@name and a single-quoted ASCII name literal. Compare normalized
values including defaults. The empty owner has no descendant elements,
so each path selects only the corresponding root attribute. Preserve the
independent IDREF resolution check. No general XPath, QName assertion,
nil, mixed content or unbounded occurrence extension.

## Findings

The original ID_IDREF/s3_3_4ii24 supplies ID abc and defaults the
reference to zxc. Its assertions succeed, then document identity rejects
the unresolved reference. The assertion-free control already rejected
this instance. That verdict alone cannot prove assertion evaluation.

The [replay](verify.py) combines four pairs of assertion literals with
nine input combinations. Each attribute can be omitted or supplied as
abc or zxc. Of 36 observations, five pass and 31 fail. A matching pair
with one incorrect assertion isolates each equality. Public tests also
check normalized comparison, lexical export, unsupported expressions
and owner boundaries. The native test checks the defaulted reference
and unchanged original XML in reverse declaration order.

## QName follow-up

The same replay varies the Rule maximum in Assert/assert024 over 1,
2, 16 and unbounded, with and without the QName assertion. Four inputs
per variant exercise the original instance, a different namespace,
mixed local names and a missing attribute. Both sessions refuse all
four asserted schemas and the assertion-free unbounded schema. The three
bounded schemas without assertions accept the different namespace.
The two allowing more than one child also accept mixed names.

Next qualify QName equality on bounded children, resolving the assertion
literal in schema scope and the attribute in each instance scope. Test
prefix aliases, rebinding and an incorrect later occurrence. Qualify
unbounded repetition separately under the existing input limits.
The original assert024 remains unsupported.

## Qualification

The audit now has 94 expected valid results, 62 expected invalid
results and 40 compile refusals. The verifier checks the new verdict
and reconstructs the [previous audit digest](../repeated-scalar-choice/package-replay.json)
in memory. The other 1,596 outcomes across 13 frozen runs match.
The earlier diagnostic matrices also passed.

Release built with zero warnings and errors. All 2,461 internal and
32,896 public tests passed. The isolated package passed the same
32,896 public tests. No tests were skipped. The verifier pins the
local archive version, compares feed and restored bytes, checks all
test host assemblies and verifies nine Core dependency hashes.
No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.49.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ia-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ia-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ia-feed" "-p:RestorePackagesPath=$PWD/obj/ia-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/identity-attribute-assertions/verify.py $payload
```
