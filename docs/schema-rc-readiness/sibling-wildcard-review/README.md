# Sibling exclusions in sequence and all particles after PR 231

19 December 2026. [PR 231](https://github.com/Fytala-Charles/Bosak.Schema/pull/231)
merged at 0963ba1207fdd484cca080a8dc74bb11875240a5. The merge tree
matches the [qualified branch](../lax-imported-choice/README.md).
The 196-case audit reproduced its recorded digest with 69 expected valid
results, 42 expected invalid results and 85 refusals across 77 groups.

**Start with Wild/wild071, then qualify Wild/wild072 separately.**
Of eight remaining groups with paired cases, these two share a string
head a, substitution member A, local string elements b and c, and a
skip wildcard excluding ##definedSibling. The two compositors impose
different matching rules. All four originals still stop at compilation.

## Original cases

The wild071 sequence requires a or A followed by b, c and at least one
wildcard child. The positive supplies A, b, c, d and e. The negative
repeats A after c. A remains excluded there even after the first child
has satisfied the head particle.

The wild072 all group makes each declared particle and the wildcard
optional. The positive supplies the same five children. The negative
supplies a twice. The second a cannot fall back to the wildcard.

## Diagnostic matrix

The [replay](replay.py) crosses both compositors with three declaration
forms and six wildcard forms. Each schema has two source-derived cases
and 14 controls. The original form keeps both instances and the schema
unchanged. Removing A changes its uses to a. Localizing the head also
replaces the reference with a local string declaration. In both variants
A becomes an unrelated name. The controls test order, occurrence,
substitution, repeated siblings, non-whitespace text and a foreign b.

| Wildcard form | Sequence compiled | All compiled |
| --- | ---: | ---: |
| Original unbounded sibling exclusion | 0/3 | 0/3 |
| Maximum two | 0/3 | 0/3 |
| Explicit list of excluded names | 0/3 | 0/3 |
| Only the unrelated namespace urn:other | 0/3 | 0/3 |
| Wildcard removed | 3/3 | 3/3 |
| Moved to interleaved open content | 3/3 | 0/3 |

Both sessions agreed on all 576 observations. Of these, 432 stopped
at compilation. The nine compiled schemas produced 32 valid and 112
invalid results. The closed sequences had 3 valid and 45 invalid
results, closed all groups 6 and 42, and interleaved sequences 23 and
25. The first refusal persisted even with no substitution and a
disjoint namespace.

## Implementation boundaries

The [sequence expander](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
accepts element and group members. The [all compiler](../../../src/Bosak.Schema/Assessment/NativeAll.cs)
requires element members. Local diagnostics on the original pair reached
these checks before the wildcard could match a name.

1. Pin specification sections for attribution, occurrences, wildcard
   matching and substitution before implementing either change. Preserve
   the [wild074 interleave evidence](../WILD074-SIBLING-ADOPTION.md).
2. For wild071, compile the three ordinary particles first. Review
   [CompileSkipInterleave](../../../src/Bosak.Schema/Assessment/NativeStrictSuffix.cs)
   for constructing the excluded set from expanded names and eligible
   substitution members. Apply the wildcard only after the required
   sequence and enforce its minimum. Interleave accepts an early d or
   no extra child, both invalid in the original sequence.
3. For wild072, track each declared particle independently of order.
   A and a occupy the same slot. Test both orders, duplicates, empty
   content, unrelated names and a qualified b. Preserve physical node
   order and the existing skipped-content limits.
4. Verify typed values, original XML, capacity refusals, both original
   pairs, all 576 observations and the complete audit. Keep explicit
   exclusions and wider wildcard grammars outside the initial change.

## Reproduction

Use the signed beta.12 replay directory and the qualified
0.57.0-alpha.22.local Bosak.Schema.dll. The verifier checks the
[input and harness pins](../BETA12-PUBLICATION.json), the
[DLL and audit hashes](../lax-imported-choice/package-replay.json)
and all results in both public sessions. It works in a temporary
directory. The four verifier tests can run without the payload.

```powershell
python -B docs/schema-rc-readiness/sibling-wildcard-review/test_review.py
python -B docs/schema-rc-readiness/sibling-wildcard-review/replay.py $payload $library
```

This investigation changes no engine behavior, frozen inputs or
specification adoption records. Signed beta.12 remains the release
baseline and RC promotion stays on hold.
