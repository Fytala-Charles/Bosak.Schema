# Six remaining attribute cases

20 December 2026. All six original schemas remain unsupported at
compilation in both sessions. This diagnostic review preserves the
[implicit attribute baseline](../implicit-choice-attributes/package-replay.json)
at fda83c8631b93eff652077557e0d5a7edd4d7b3e and the original catalogs
at W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.
PR 249 merged at 3b6ffbaa5a4240116c306f7e72e96b479a94a928.
The rebuilt package uses the combined source at
97a4e450c8f5724b49492f1720cc4495e9d24fa2 (the merge of main into this review branch).

## Results

The [native replay](review.json) covers 102 schemas and 1,476
observations. The first variant of each case uses the exact original
schema documents and instance. The other variants and probes are
diagnostics. The [offline XSD 1.0 comparison](comparison.json) agrees
with all six original W3C expectations and every definitive native
verdict. It does not establish XSD 1.1 conformance.

| Original | Variants | Compiled | Observations | What the controls isolate |
| --- | ---: | ---: | ---: | --- |
| attgD005 | 40 | 24 | 840 | Mixed content without a nonempty particle |
| attgC006 | 10 | 6 | 100 | Same-namespace self-only redefine |
| attgC007 | 8 | 4 | 80 | Redefinition that adds a local attribute |
| attgC036 | 6 | 4 | 54 | Include followed by redefine |
| attgC038 | 8 | 4 | 72 | Two redefines and a reference to the first group |
| attQ019 | 30 | 3 | 330 | Imported global attributes in a choice child |
| Total | 102 | 45 | 1,476 | 242 valid, 452 invalid, 15 unsupported at assessment and 767 blocked by compilation |

## Mixed content first

The mixed owner in attgD005 has attribute uses and no element
particle. The compiler rejects all 16 mixed variants with an absent
or empty sequence. This persists after flattening groups, naming the
type or replacing the restricted positive integer with int. The plain
element-only controls compile but reject the original text.

Adding an optional marker element admits the original. With the original
groups and restriction, bar accepts 1 and 99 and rejects 0, 100 and
malformed text. The independent validator distinguishes the optional
marker from the original in probes 13 and 14, which contain the marker
alone or surrounded by text. The absent and empty sequences agree on
all probes.

The next implementation should preserve mixed text and comments,
reject every child element, and assess the original attribute groups
and facets. Start with the anonymous root. Keep the existing override
path for mixed types with no attribute uses separate. Record the
specification scope before implementation.

## Catalog assembly

- **attgC006** still refuses the identity redefine after pruning unrelated
  declarations and removing the fixed constraint. The current self-only
  route requires a chameleon source. The include and local projections
  compile and reject the original 38 when the fixed value is 37.
- **attgC007** rejects the added local foo use before binding the base.
  Removing foo exposes the self-only guard. Moving foo into the source
  and using an include, or projecting the group locally, admits 37.
  Across C006 and C007, five compiling fixed variants each refuse the
  three probes that omit attFix. Treat absent fixed values separately.
- **attgC036 and attgC038** hit the single-directive guard. Moving the
  first effective group into the entry lets the remaining redefine bind.
  Alternatively, two includes with both group references on the owner
  admit the original. The full projections match the original offline
  verdicts for all nine probes including the original. Reducing the
  first dependency alone does not remove the directive limit.
- **attQ019** still refuses imported globals after flattening attribute
  uses or adding explicit foreign types. A sequence with an imported
  group and explicit types on both sides admits the original with
  string or integer foreign uses. A strict integer wildcard in a
  sequence compiles but rejects the original local attributes. The
  typed group choice still cannot resolve its group-only child as a
  scalar. Preserve both namespaces and the choice in future work.

## Full qualification

Release built without warnings or errors. All 2,455 internal and 32,827
public tests passed. The isolated package passed all 32,827 consumer
tests. No tests were skipped. The restored archive matched its feed,
the assembly matched both source hosts and the nine Core dependencies
matched their pins. The rebuilt assembly hash differs from the original.
All 1,597 frozen outcomes, 1,476 diagnostic observations and 102 traces
agree across builds. The audit remains at 148 matches and 48 unsupported.
This review makes no engine or release changes.


## Reproduction

Set `$payload` to the signed beta.12 replay directory. The version override
is local to qualification. The [package receipt](package-replay.json)
records the archive, assembly, dependency and frozen output hashes.

```powershell
$v = "0.57.0-alpha.41.local"
dotnet build Bosak.Schema.slnx -c Release -p:MinVerVersionOverride=$v -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test Bosak.Schema.slnx -c Release --no-build -p:MinVerVersionOverride=$v
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet pack src/Bosak.Schema -c Release --no-build -p:MinVerVersionOverride=$v -o obj/ra-feed
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet test tests/Bosak.Schema.PublicConsumer.Tests -c Release --artifacts-path "$PWD/obj/ra-consumer" -p:SchemaConsumerPackageVersion=$v "-p:RestoreSources=$PWD/obj/ra-feed" "-p:RestorePackagesPath=$PWD/obj/ra-cache" "-p:RestoreFallbackFolders=$HOME/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/remaining-attribute-cases/verify.py $payload
```

The verifier compares the rebuilt package with the committed native
receipt. To regenerate the original comparison in memory, set
`$library` to the exact DLL from the prior implicit attribute receipt.
The offline comparison needs lxml. The three projection tests are
independent of the external payload.

```powershell
python -B docs/schema-rc-readiness/remaining-attribute-cases/test_projections.py
python -B docs/schema-rc-readiness/remaining-attribute-cases/qualify.py $payload $library
python -B docs/schema-rc-readiness/remaining-attribute-cases/crosscheck.py $payload
```
