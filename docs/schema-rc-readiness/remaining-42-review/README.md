# Remaining 42 compiler refusals

21 December 2026. [PR 253](https://github.com/Fytala-Charles/Bosak.Schema/pull/253)
merged at e4a6e089ba1784fda12dd25dfa0dd03fc89bb0aa. This review uses the
[PR 254](https://github.com/Fytala-Charles/Bosak.Schema/pull/254) candidate
30cb5f833717e113ce6bb25b8eaa839bcd734c13 and its
[package receipt](../named-grouped-fixed-integers/package-replay.json).
The [audit](../audit-97/PROTOCOL.md) pins W3C xsdtests at
7bc3365c652a322f3d762021b3879eb92dae7e30. No semantic change or new
specification adoption is made here.

## Recommendation

Start with **elemZ020**, a required repeated choice over scalar elements.
The original instance alternates a qualified substitution member of a
Boolean head and an unqualified local integer. Both have local name foo.
The original outer choice allows 1 through 1,000 occurrences.

The maximum-one control accepts the head, the substitution member and the
local integer separately. It rejects a numeric 123 on the Boolean member,
true on the integer, an unknown name, empty content and the original
four-child sequence. Both public sessions refuse to compile at maxima
2, 4, 10 and the original 1,000. These probes isolate the first barrier
in [NativeChoice.cs](../../../src/Bosak.Schema/Assessment/NativeChoice.cs).
They do not establish that the existing repeated-choice evaluator can
resolve every substitution or preserve declaration identity.

Before implementation, record the specification revision and sections for
choice particles and substitution. Check the occurrence bound against the
session resource limits. Count children across the whole choice, resolve
each expanded name independently and preserve document order, type and
declaration in both sessions. Test zero, one, alternating and consecutive
members, 1,000 and 1,001 children with sufficient budgets, plus a separate
budget-exhaustion control. Keep the existing singleton and grouped choice
controls. Do not expand a particle into 1,000 declarations.

## Original inventory

The candidate reproduced the pinned 196-case output digest across 178
groups. Both sessions returned 93 expected valid and 61 expected invalid
results. All 42 refusals occurred before assessment, one per group.

| First refusal | Expected valid | Expected invalid | Total |
| --- | ---: | ---: | ---: |
| Catalog assembly | 10 | 6 | 16 |
| Later compilation | 19 | 7 | 26 |
| Total | 29 | 13 | 42 |

| Audit labels | Cases |
| --- | ---: |
| assert and assertion | 8 |
| alternative | 7 |
| include | 6 |
| import | 5 |
| sequence | 4 |
| redefine | 3 |
| extension | 2 |
| all, any, anyAttribute, choice, openContent, union and unique | 1 each |

The [inventory](review.json) records each case, expected verdict, category,
first scalar profile exception and phase. The [existing tracer](../remaining-68-review/Trace.cs)
classifies assembly by the stack frame. These observations are specific
to this assembly. The independent public runner checks both sessions.

## Other candidates

The [replay](replay.py) adds 62 observations across 12 modified schemas.
These results are separate from the audit.

* The four imports with an absolute-namespace diagnostic still fail when
  namespace tokens are replaced by URNs. Three reach a foreign-component
  restriction. targetns00101m2 retains the namespace diagnostic. Investigate
  the exact rejected value before considering any namespace policy change.
* Removing the QName assertion from assert024 exposes an unbounded
  occurrence restriction. Also lowering the maximum to two admits both
  equivalent prefix spellings, different local names and different
  namespaces. Missing and undeclared names fail. The assertion must still
  distinguish QName values on each occurrence.
* Removing both assertions from s3_3_4ii24 already rejects the original
  instance. The supplied ID abc leaves the default IDREF zxc unresolved.
  Both defaults together, a matching explicit pair and a supplied ID zxc
  pass. An invalid ID fails. Substituting strings makes four omitted-value
  controls unsupported. A future assertion implementation needs independent
  positive and negative controls to separate assertion and identity checks.

## Reproduction

Use the signed beta.12 replay directory for $payload and the exact
0.57.0-alpha.47.local packaged Bosak.Schema.dll for $library.
Run from the Schema repository root with Python and the .NET 10 SDK.

```powershell
python -B docs/schema-rc-readiness/remaining-42-review/test_review.py
python -B docs/schema-rc-readiness/remaining-42-review/replay.py $payload $library
```

The runner verifies the input, binaries and audit output by SHA-256 before
comparing the regenerated report with the saved inventory. Signed beta.12
remains the release baseline. RC promotion stays on hold.
