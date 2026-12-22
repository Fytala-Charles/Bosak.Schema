# Review of the remaining 29 audit cases

21 December 2026. This review identifies the next implementation
candidate. It changes no engine behavior, catalog expectations or
release decisions.

[PR 270](https://github.com/Fytala-Charles/Bosak.Schema/pull/270) merged
at 906cb04156858e8f1c76a26f24c7d4a4d4a3bd3d.
[Draft PR 271](https://github.com/Fytala-Charles/Bosak.Schema/pull/271)
at f7f7d9d26c992af66ef4a750483d8973d6ece75f contains the same tree as
the [qualified mixed all candidate](../mixed-all-members/README.md)
at d0dff5df57c2b0ad3673bc0f185f7c0a05d546b5.

## Inventory

The [replay](replay.py) checks the pinned input, candidate library,
other host binaries and complete audit output. Each public session
returns 102 expected valid and 65 expected invalid assessments.
Each remaining case belongs to a different schema group. The first
29 entries in the [report](review.json) match the corresponding
[earlier traces](../remaining-33-review/review.json) exactly. The four
resolved cases are QFE1700f3, vc013, ctA049 and all003.

| First refusal | Expected valid | Expected invalid | Total |
| --- | ---: | ---: | ---: |
| Assembly | 8 | 5 | 13 |
| Compilation | 12 | 4 | 16 |
| Total | 20 | 9 | 29 |

The original category labels cover seven alternatives, six includes,
five imports, three redefines, two sequences and one each for openContent,
unique, anyAttribute, any, extension and union. These labels describe
the source groups. The trace records the first observed blocker.

## Diagnostic results

The 17 edited schemas and 407 instances are separate from the audit.
Both public sessions agree. A compile refusal leaves no instance result.
The labels below describe the edits, without implying that an edited
schema keeps all original semantics.

| Source | Schemas | Valid | Invalid | Assessment unsupported | No assessment |
| --- | ---: | ---: | ---: | ---: | ---: |
| s3_4_1v11 | 5 | 27 | 29 | 2 | 63 |
| particlesIc006 | 5 | 1 | 37 | 0 | 152 |
| s3_12ii05 | 3 | 8 | 8 | 0 | 32 |
| cta0012 | 4 | 0 | 0 | 0 | 48 |
| Total | 17 | 36 | 74 | 2 | 295 |

### First priority is s3_4_1v11

The original mixed root has an optional decimal attribute and a
zero-to-unbounded sequence containing one required qualified string
element. The original stops at compilation. Removing the sequence
bounds admits exactly one child. Keeping the minimum of zero with
either the default maximum or four still fails. Removing only the
attribute exposes a bounded-integer occurrence check.

Moving both bounds onto the child gives 37 assessments. The original
instance, empty child, interleaved text and all counts from zero to
15 with a decimal attribute pass. An invalid decimal, a different
local name and unqualified or foreign children fail. The sixteenth
child exceeds capacity both with a valid decimal and without the
attribute. No original verdict was replaced by a probe result.

For the next implementation, review the singleton sequence handling in
[NativeNestedSchema](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs).
Limit the first change to the original mixed root shape and preserve
the child declaration while applying the sequence bounds. Verify
aggregate text, child order, decimal typing, namespace identity and
the existing shared value limit through both public sessions. Compare
the unmodified schema against all 37 controls, then replay all 1,597
frozen outcomes. Record the specification revision before implementation.

### Other candidates

* **particlesIc006** requires two independent extensions. The unqualified
  base still fails when the derived maxima are reduced to one. Qualifying
  the base and derived members enables singleton restrictions. Only
  one e1 followed by one e2 passes in that variant. Derived maxima two
  and five still fail the singleton restriction check.
* **s3_12ii05** requires preserving the selected xs:error branch. Replacing
  it with the declared fallback admits one or five titles regardless
  of the selector, including number. Appending a fallback while keeping
  the error branch exposes the named-target restriction. Removing that
  branch without adding a fallback also fails to compile.
* **cta0012** still fails after removing the declaration or use
  inheritance flag, removing both, or substituting a local declaration.
  Isolate the language type and alternative structure before changing
  inheritance behavior.

## Reproduction

Use the [mixed all qualification](../mixed-all-members/README.md#reproduction)
at the original candidate revision. Set `$payload` to the signed beta.12
replay directory and `$library` to the qualified local Bosak.Schema.dll.
Run from the Schema repository.

```powershell
python -B docs/schema-rc-readiness/remaining-29-review/replay.py $payload $library
```

The default run verifies the regenerated report against the saved one.
