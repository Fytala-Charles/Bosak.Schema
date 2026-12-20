# Required strict singleton element wildcards

20 December 2026. Pre-implementation scope after [PR 239](https://github.com/Fytala-Charles/Bosak.Schema/pull/239)
merged at 8198559c04fe24211134ac94bda0553ae548238e. The [68-case review](../remaining-68-review/README.md)
at 3b4fb08a89a29a3b4d2b5862908252859c2ce964 supplies the controls.

Adopt [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.4, 3.4.4, 3.8.4, 3.9.4 and 3.10 for declaration lookup,
element-only content, particle matching, namespace constraints and strict
assessment. The separate W3C xsdtests fixture revision is
7bc3365c652a322f3d762021b3879eb92dae7e30.

Limit the new path to one inline global owner with one required xs:any in
a sequence, explicit or default strict processing, and optional bare global
peers of admitted scalar type or anyType. Admit ##any, ##local,
##targetNamespace and one absolute URI. Use the existing four-level
dynamic tree limit, including recursive owner matches. Retain the existing
attribute, value and instance type limits. Exclude namespace lists, negative
constraints, new import forms, repeated wildcards and general complex peers.
No general conformance or PSVI claim.

## Assessment

Namespace matching precedes global lookup. A wildcard child can only use
the declaration with its actual expanded name. A matching owner name
reuses the same plan under the depth limit. A child declared with implicit
anyType keeps its global declaration and untypedAtomic value. The
[internal proofs](../../../tests/Bosak.Schema.Tests/StrictSingletonWildcardProofTests.cs)
check declaration identity, disposal and absence of published facts on
lookup failure. The [public tests](../../../tests/Bosak.Schema.PublicConsumer.Tests/StrictSingletonWildcardTests.cs)
cover both sessions, integer reads, original XML, wrong names, cardinality,
recursive depth and exclusions.

| Original | Expected and observed | Decisive condition |
| --- | --- | --- |
| wildG021 | Valid | The child matches the declared bar in the target namespace. |
| wildG008 | Invalid | The target namespace is absent and the child is qualified. |
| wildG036 | Invalid | A local-only wildcard excludes the qualified child. |
| wildH008 | Invalid | The namespace matches but no global declaration exists. |
| addB037 | Invalid | Text cannot fulfill a required element particle. |

The [verifier](verify.py) reconstructs the prior audit hash by reverting
only these five rows in memory. All 12 other output hashes match the
[previous receipt](../child-attribute-wildcards/package-replay.json).
The 1,597-case comparison changes only the five rows above. Of the 196
audit cases, 78 expected valid and 55 expected invalid results now match,
with 63 unsupported cases across 63 groups.

Of 309 diagnostic observations per session, 90 newly reach assessment.
Eight are valid and 82 invalid. The other 219 outcomes are unchanged.
These controls include the five originals and do not provide additional
upstream coverage. The wildG010 case still requires two imports including
a no-namespace library and a repeated wildcard. Treat it separately.

## Qualification

The Release build completed with zero warnings and errors. All 2,453 internal
and 32,760 public tests passed. The isolated local package passed the same
32,760 public tests. Neither run skipped any tests. The package assembly
matched both source test hosts and the restored consumer. The nine signed
Core dependencies matched their pins. No package was published.

## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.31.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/sw-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/sw-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/sw-feed" "-p:RestorePackagesPath=$PWD/obj/sw-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/strict-singleton-wildcard/verify.py $payload
```
