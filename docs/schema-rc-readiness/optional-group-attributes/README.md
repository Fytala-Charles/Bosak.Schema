# Optional attributes in named groups

17 December 2026. Production source adoption for the 0.57 development
line, recorded before implementation on Schema
439937583a9d6ef4506aee1682218177c763b0f4. Signed 0.56.0-beta.12 remains
the published baseline. RC and release approval remain separate.

## Immutable sources and limits

Use [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.2.2, 3.2.4.1, 3.5.4 and 3.6.2 for declaration mapping,
assessment, use constraints and group expansion. The Structures source
SHA-256 is 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a.
Use [XSD 1.1 Datatypes REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#anySimpleType)
section 3.2.1 and [XDM 3.1 REC 2017-03-21](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/)
section 3.3.1.2 for the canonical xs:anySimpleType and xs:untypedAtomic
projection. The test corpus revision in the [audit freeze](../audit-97/FREEZE.json)
is distinct from these specification revisions.

Admit omitted types only where a nonempty named group consists entirely
of optional, unqualified, directly named local attribute declarations
without type, children, default, fixed or inheritable attributes. Reuse
the existing group resolver, including references through other groups.
Keep the prior [grouped choice profile](../GROUPED-IMPLICIT-ATTRIBUTE-ADOPTION.md)
and existing handling of constraints, capacities and conflicting uses.
No new admission for mixed-content inheritance, standalone local omissions,
global omissions, explicit anySimpleType or required or qualified members.

## Compatibility decision

A group is compiled even if unused. Owners may now proceed beyond schema
compilation, including empty and namespaced owners and owners referencing
multiple groups. Callers branching on Unsupported may consequently assess
an instance or encounter a later refusal. A mixed extension can now report
DeclarationShape instead of ValueType while remaining Unsupported.
Preserve the [direct omission refusal](../../../tests/Bosak.Schema.Tests/OmittedAttributeTypeDiagnosticTests.cs).
Keep this behavior change separate from mixed inheritance and document
it for consumers before publication.

## Qualification and reproduction

Before the compiler edit, all eight internal controls and the two public
read tests failed on the pinned base. The eight public refusal controls
passed. After the edit all 18 passed, as did the nine existing omitted
type tests. The public tests include a group supplied through an include,
empty and absent values, whitespace, an unknown attribute, exclusions and
the direct omission boundary. Internal tests cover shared and conflicting
uses, namespace, chain, count and text limits, cancellation and ownership.

The complete Release run passed 34,832 tests (2,445 internal and 32,387
public) with zero failures or skips. The isolated package run passed the
same 32,387 public cases (32,381 distinct display names with matching multiplicities). These are
overlapping checks. The release controls passed 36 Python and 22 Node
tests. The workload tool built and its six measurement checks passed.

The [local package replay](package-replay.json) verifies the restored
archive, exact DLL bytes in the source build and both consumer builds,
and all nine Core libraries against the signed beta.12 receipt. Of 1,597
rows across 13 frozen inputs, only ctB111 and ctE007 changed. Both
sessions returned Valid as expected. The 196-instance sample now has
67 matches, 129 unsupported and zero mismatches. The original signed
baseline remains 65 matches and 131 unsupported. These are sample counts.

The local prerelease version below is a build override for verification.
There is no tag or publication. Use a fresh checkout with cached test
and Core dependencies. Set $payload to the signed beta.12 replay directory
containing Compare.dll, its dependencies and the original input files.

```powershell
$v = "0.57.0-alpha.1.local"
dotnet test Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/group-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/group-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/group-feed" "-p:RestorePackagesPath=$PWD/obj/group-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages"
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/optional-group-attributes/verify.py $payload
```

The [verifier](verify.py) checks artifact identity within the current
build and compares the consumer outputs to the retained receipt. Rebuilt
archive and DLL hashes may differ from the original local build.
