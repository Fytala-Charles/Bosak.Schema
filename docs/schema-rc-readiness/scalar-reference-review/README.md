# Scalar keys and references after PR 232

19 December 2026

[PR 232](https://github.com/Fytala-Charles/Bosak.Schema/pull/232) merged at
`f1fe4b5ce6d3071927a4d95403e2ef3682e2eedd`. Its tree matches the
[qualified sibling wildcard candidate](../sibling-wildcards/README.md).
The frozen 196 cases give 71 expected valid and 44 expected invalid results
and 81 compilation refusals across 75 groups. This investigation changes
neither the engine nor the frozen inputs.

## Results in both sessions

Each session produced the same 554 observations across 44 schema variants.
Compilation stopped 506 assessments. The other 48 matched expectations
with 27 valid and 21 invalid results. The three original cases remain unsupported.

| Family | Variants | Observations | Compiled variants |
| --- | ---: | ---: | --- |
| Local decimal choice | 15 | 180 | Singleton without constraints |
| Global union key control | 1 | 10 | All |
| String sequence | 28 | 364 | Both forms bounded at four without constraints |

### suntest/identitytestsuitetest001

The qualified local decimal elements in namespace `foo` form an unbounded
choice. The key and reference select `.//tn:key` and `.//tn:ref` with
self fields. The negative case repeats the same key as `+0` and `-0`.
The positive case refers to key `5` as `5.0`.

For each maximum of one, two and unbounded, the replay removes both
constraints, keeps only the key or keeps both. It tests direct and
descendant selectors wherever constraints remain. Even without constraints,
the repeated local choice fails compilation.

The separate global control puts decimal keys and string values under one
union key without a keyref. It rejects duplicate signed zeros, equal decimal
values with different scales and exponent notation. It distinguishes string
whitespace, string scale and different atomic types. This tests equality
only. [NativeChoice.cs](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
already uses exact decimal equality in `AssessScalarChoiceUnionKey`.

### MS-IdentityConstraint2006-07-15/idL052

The unqualified sequence requires repeated global `uid` references followed
by repeated local `kid` keys. Both are strings with self fields. References
`1, 11, b, a` precede keys `1, 11, 111, a`. Only `b` lacks a match.

The replay varies both maxima together between four and unbounded, switches
`uid` between global and local declarations and varies constraints and
selectors as above. It also removes the keyref ID `foo123` independently.
Neither direct paths nor removing the ID restores support.
[NativeSchemaIncludes.cs](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
allows a self field on the string key but reads a name step for its reference.
[NativeNestedSchema.cs](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
expects a string table for that pair.

## Recommended sequence

Record the immutable specification revision, sections and deviations before
implementation. Start with the local decimal choice within the existing
16-value budget. Test repetition alone, key uniqueness and then references.
Collect references and check them after all keys are known. Cover forward
and repeated references, missing keys, malformed values, capacity limits,
original instances and typed readback in both sessions. Then address the
string sequence separately with ordinal comparison, preserving whitespace
and distinguishing `01` from `1`.

## Reproduction

Set `$payload` to the extracted [signed replay](../BETA12-PUBLICATION.json)
directory and `$library` to the qualified 0.57.0-alpha.23.local Bosak.Schema.dll
matching the [candidate receipt](../sibling-wildcards/package-replay.json).
Run from the repository root.

```powershell
python -B docs/schema-rc-readiness/scalar-reference-review/test_review.py
python -B docs/schema-rc-readiness/scalar-reference-review/replay.py $payload $library
```

The replay checks input and binary hashes, reproduces the frozen output
digest and checks compilation and assessment for every generated case in
both sessions. It uses a temporary directory for binaries and results.
