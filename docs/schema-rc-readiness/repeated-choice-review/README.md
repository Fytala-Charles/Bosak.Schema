# Repeated choices after PR 226

19 December 2026. [PR 226](https://github.com/Fytala-Charles/Bosak.Schema/pull/226)
merged at 06e299f85c943e5e1632dc81d7019820c95057cf. The merged tree
matches the [qualified named all group revision](../named-all-group/README.md).
The 196-case audit reproduced its recorded output byte for byte. It has
61 expected valid results, 36 expected invalid results and 99 refusals
across 86 groups. This investigation changes no engine behavior.

## Finding

Both original schemas declare two qualified local alternatives, a and b,
with implicit types. The reference in particlesEc016 permits one or two
children. Its instance supplies a. The reference in particlesEc033 permits
two to four children. Its instance supplies a, b, a. Both schemas still
stop at compilation in both sessions.

Moving maxOccurs to each member changes the accepted instances.
In the particlesEc033 branch control a single a passes and a, b, a fails.
A future implementation must check the count for the whole reference
and select a declaration independently for each child.

## Evidence

The [replay](replay.py) extends the [model group comparison](../model-group-review/README.md).
Each of five variants has 19 observations for particlesEc016 and 67 for
particlesEc033. Each includes the supplied instance, every sequence of
a and b from empty through one beyond the maximum, and three namespace
and name controls. Those controls use an unknown name, an unqualified
name and another prefix for the original namespace.

| Variant | Unsupported | Valid | Invalid |
|---|---:|---:|---:|
| Original named reference | 86 | 0 | 0 |
| Inline choice retaining reference bounds | 86 | 0 | 0 |
| Named reference with bounds removed | 86 | 0 | 0 |
| Inline choice with bounds removed | 0 | 6 | 80 |
| Inline choice with only the maximum on each member | 0 | 15 | 71 |

The two sessions agreed on all 430 observations. Unsupported rows stopped
at compilation. The counts include synthetic controls, which do not
contribute to the frozen audit. The original bounds allow six distinct
a/b sequences for particlesEc016 and 28 for particlesEc033. These are
test expectations for future support.

## Implementation boundary

1. The [group resolver](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
   resolves definitions eagerly. Its sequence expansion requires exactly
   one use. Bind the original choice to its reference and retain the
   reference bounds separately from the member bounds.
2. The [choice compiler and evaluator](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
   restrict outer repetition. The ordinary evaluator selects one branch
   from the first child. The repeated record path expects child containers.
   A bounded terminal path should match each expanded name separately
   and preserve the existing restrictions on attributes and descendants.
3. The [nested budget](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
   currently uses the largest branch maximum for ordinary choices.
   Account for the reference maximum when reserving terminal states.

Before implementation, record immutable specification adoption separately.
Start with one required named reference, two distinct qualified local
implicit terminals and positive finite bounds. Test the original cases,
alternation, repeated names, both bounds and failures immediately outside
them. Verify declaration reuse, document order and text readback.
Keep nested choices, complex record repetition, nullable members, cycles,
ambiguous names, wildcards and existing sequence and all groups separate.

## Reproduction

Use the signed beta.12 replay folder and the Bosak.Schema.dll from
0.57.0-alpha.16.local qualified for PR 226. The verifier checks the
[recorded DLL hash](../named-all-group/package-replay.json) and
[harness and input hashes](../BETA12-PUBLICATION.json) before launch.
It uses temporary copies. Six verifier tests and two full replays passed.

```powershell
python -B docs/schema-rc-readiness/repeated-choice-review/test_choice_review.py
python -B docs/schema-rc-readiness/repeated-choice-review/replay.py $payload $library
```
