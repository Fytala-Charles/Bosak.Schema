# Singleton lax wildcard and typed choice groups

19 December 2026. Pre-implementation adoption against
0c88ea05e69033352bff1b659306b6606b9ec4a8 following the
[group and wildcard investigation](../group-import-lax-review/README.md).

Use the 5 April 2012 [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
(SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a)
sections 3.3.2 and 3.3.4, 3.4.4, 3.7.2, 3.8.4 and 3.8.6,
3.9.4 and 3.9.6, 3.10.2 through 3.10.4 and 4.2 for element
declarations, content, group references, choice and wildcard assessment,
occurrences and schema imports. Preserve the existing scalar semantics.

Bound the new lax path to a sole anonymous global owner with one
required wildcard in a sequence, explicit ##any or omitted namespace,
and existing dynamic traversal limits. Preserve declaration lookup.
Limit new flat typed choice groups to two required built-in scalar
alternatives and a singleton group reference in a named or anonymous
owner. A closed two-document import can supply the group with an
optional named owner and global element. Require unqualified local
elements in both documents for imports. Exclude general composition,
repetition, derivation and recursive groups. Keep historical evidence
and frozen fixtures unchanged.

## Scope correction before requalification

The first test run exposed the existing KL-069 exclusion for a root
wildcard in a schema with no target namespace. Preserve that contract
and restrict the new anonymous root path to schemas with a target
namespace, as in the original fixture. The specification pin above
is unchanged. Discard the initial local build from qualification.

## Behavior

For pscontents00301m2, the anonymous root accepts exactly one child.
Undeclared children receive the existing lax assessment, including
attribute and descendant handling. A matching root name triggers its
declaration again, even below an undeclared element. The existing
four-level input budget includes the root. The negative original has
a mismatched closing tag. Separate well-formed probes check cardinality.

For targetns00101m2, the library and entry have identically named
types and elements in different namespaces. Both global roots accept
the same unqualified children and share the compiled alternatives.
The group must supply exactly two required local elements typed as
xs:int, xs:date, xs:boolean or xs:string. Both local element forms
are supported in a standalone schema. Imported groups require
unqualified local elements and matching block defaults. The library
may contain just the group or also a named owner and global element.
The entry owner can be anonymous or named.

The catalog checks library references before projection. A simple
relative import namespace can have up to 256 characters, starting
with an ASCII letter and continuing with ASCII letters, digits,
hyphens, underscores or periods. It must match the group reference
and dependency namespace. The document URI still resolves through
the closed catalog. The namespace string is never used for retrieval.

## Qualification

The corrected Release build had no warnings or errors. All 2,451
internal tests and 32,597 public consumer tests passed. The isolated
0.57.0-alpha.22.local package passed all 32,597 consumer tests.
Neither run skipped tests. No package was published.

The [verifier](verify.py) reproduced the [local package receipt](package-replay.json)
and matched the restored package assembly to both test hosts and the
source build. Nine Core dependencies match signed beta.12. The source
and package audits have identical hashes. Two runs found only four
changes across 1,597 results since PR 230. The frozen audit now has
69 expected valid results, 42 expected invalid results and 85 refusals
across 77 groups.

The 372 focused observations cover 22 newly assessed wildcard cases
and 80 newly assessed choice cases. The remaining 270 preserve the
investigation results, including the unsupported attribute on the
existing skip path. The earlier 1,358 controls cover model groups,
choice repetition and nesting, attribute groups, wildcard namespaces
and duration references.

## Reproduction

Use a fresh checkout with cached dependencies and the pinned SDK.
Set `$payload` to the signed beta.12 replay directory containing Compare.dll
and the frozen inputs. The version override is for local qualification.

```powershell
$v = "0.57.0-alpha.22.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/lc2-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/lc2-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/lc2-feed" "-p:RestorePackagesPath=$PWD/obj/lc2-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/lax-imported-choice/verify.py $payload
```
