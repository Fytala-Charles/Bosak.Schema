# Attribute group redefinition after PR 228

19 December 2026. [PR 228](https://github.com/Fytala-Charles/Bosak.Schema/pull/228)
merged at 0430207c86cdadabc34cb301ff594a5752dbc548. The merged tree
matches the [qualified nested choice revision](../nested-typed-choice/README.md).
The 196-case audit reproduced its recorded output byte for byte. It has
64 expected valid results, 37 expected invalid results and 95 refusals
across 83 groups. No production code or frozen input changed.

## Finding

Start with **attgD035 and attgD036**. Both use a single self-reference
to redefine car, a group from a dependency without a target namespace.
The named child type uses the group under a one-branch choice. Its optional
local integer attribute att has a fixed value of 37. The positive instance
supplies att="37". The negative instance supplies x:att="36", which has
a different expanded name. Both original schemas still fail to compile.

The other three groups with the same earlier diagnostic have different
requirements. attgC006 includes untyped attributes and complex extension,
attgC007 adds an untyped attribute directly, and schT10 replaces the
group without a self-reference. The following comparison covers the D pair.

## Evidence

The [replay](replay.py) tests six ways of supplying the group, with and
without the fixed value, using a choice or a sequence. Each variant runs
the original instance and eight controls for each schema. Both sessions
agreed on all 432 observations. All 216 choice observations stopped at
compilation. The table covers the 216 sequence observations.

| Group source | With fixed value | Without fixed value |
|---|---|---|
| Original self-reference | Unsupported | Unsupported |
| Self-reference plus a second group reference | Unsupported | Unsupported |
| Include unchanged dependency | Unsupported | Compiled |
| Include with matching target namespace only | Unsupported | Unsupported |
| Include with matching namespace and qualified element form default | Compiled | Compiled |
| Group declared locally | Compiled | Compiled |

Across both compositors 342 observations stopped at compilation. Of the
90 that compiled, 47 assessed valid, 33 invalid and 10 unsupported.
Only synthetic variants reached assessment. They do not count as gains
in the frozen audit.

In the two sequence variants that compiled with the fixed value, both
37 and +037 passed. An unqualified 36 and malformed integer failed.
Omitting att or supplying only x:att returned Unsupported. Supplying
both att and x:att returned Invalid. The [nested evaluator](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
processes absent declared attributes before checking additional ones.
The current fixed-value path can therefore stop before detecting x:att.

## Recommended sequence

1. Record specification adoption and qualify omitted fixed integer values
   on the local sequence control. Verify supplied values, original owner
   and declaration identity, schema-specified readback and extra attributes.
   A qualified lookalike must not satisfy the unqualified use.
2. Qualify the same attribute group under a single complex choice branch.
   The [choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
   currently admits other attribute counts and types for that route.
3. Review [namespace projection](../../../src/Bosak.Schema/Assessment/NativeChameleonProjection.cs)
   and [redefinition](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
   separately. The projection limits direct attribute settings and the
   current redefinition requires an added group reference. Preserve source
   coordinates, fixed constraints, existing reference checks and cycle
   detection. Recheck the two originals only after all layers are covered.

## Reproduction

Use the signed beta.12 replay folder and the Bosak.Schema.dll from
0.57.0-alpha.18.local qualified for PR 228. The verifier checks the
[recorded DLL hash](../nested-typed-choice/package-replay.json) and
[harness and input hashes](../BETA12-PUBLICATION.json) before launch.
It uses temporary copies. Five verifier tests and two full replays passed.

```powershell
python -B docs/schema-rc-readiness/attribute-group-redefine-review/test_attribute_review.py
python -B docs/schema-rc-readiness/attribute-group-redefine-review/replay.py $payload $library
```
