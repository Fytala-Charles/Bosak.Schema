# Review of the remaining 33 audit cases

21 December 2026. Diagnostic only. No engine behavior, catalog verdict,
adoption pin or release status changes here.

[PR 264](https://github.com/Fytala-Charles/Bosak.Schema/pull/264) merged at
ab834c23d28e456a758cdb60df8ce50dfcbb6bad.
[Draft PR 265](https://github.com/Fytala-Charles/Bosak.Schema/pull/265)
at dc05d884a7c998030116dddfa5e40280b2a80d33 carries the finite path changes.
[Draft PR 266](https://github.com/Fytala-Charles/Bosak.Schema/pull/266)
at 22b62c75c7628d38edc48f8a44ace2201a7b98c6 builds on that branch.
Its tree matches the [qualified recursive candidate](../recursive-attribute-paths/README.md)
at 62f02e0be89394635703caadcba74f5a5875e393.

## Inventory

The [replay](replay.py) checks the original input, host dependencies,
candidate assembly and complete audit output against their recorded
hashes. The [report](review.json) lists each remaining original with
its category, expected verdict, first refusal and phase, followed by
20 separately identified diagnostic schemas. Both sessions agree on
all 196 originals. The 99 valid and 64 invalid assessments match their
expectations. Each of the remaining 33 cases belongs to a distinct schema
group and stops before instance assessment.

| First refusal | Expected valid | Expected invalid | Total |
| --- | ---: | ---: | ---: |
| Assembly | 9 | 5 | 14 |
| Compilation | 14 | 5 | 19 |
| Total | 23 | 10 | 33 |

The original category labels group seven alternatives, six includes,
five imports, four sequences, three redefines, two extensions and one
each for openContent, unique, anyAttribute, any, union and all.
A category is not necessarily the first blocker. For example, four
import cases stop at relative namespace identifiers.

## Priority and controls

The 156 diagnostic instances produced 43 valid and 57 invalid results.
Five reached an assessment limit and 51 had no assessment because the
schema was unsupported. Diagnostic edits never replace the originals.

### 1. QFE1700f3

The original requires at least one reference to a nillable global uid
with implicit anyType. The instance supplies uid and then an undeclared
gid with xsi:nil. The expected verdict is invalid. The nine variants
cross declared maxima and type choices with 11 inputs each.

| Declared maximum | Implicit anyType | Explicit string |
| --- | --- | --- |
| 1, 2, 16 | Compiles | Compiles |
| 17 | Refused at compilation | Compiles |
| Unbounded | Original refused at compilation | Compiles |

Maximum 16 accepts 16 empty uid elements and rejects 17. With a
string declaration and maximum 17 or unbounded, the seventeenth
element instead exceeds assessment capacity. A nilled uid is accepted
while nil with text is invalid. Nested content yields Unsupported for
the bounded implicit type and Invalid for string. Substituting string
therefore changes observable behavior.

Prioritize the [reference occurrence check](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
for this sole nillable global reference. Retain the global declaration,
nil handling, existing nested-content boundary and 16-item assessment
budget. Verify both public sessions and node metadata before admission.
Require the original wrong-name rejection independently of the size
limit. Recheck all 1,597 frozen outcomes after implementation.

### 2. vc013

Removing the typeUnavailable condition while retaining x makes the
original instance valid. The six cases with implicit attributes agree
with their explicitly typed string counterparts. Missing x, y alone
and an unknown attribute fail. Removing x or removing the empty
sequence exposes an implicit-type refusal. Review mixed known and
unknown type availability and the excluded-attribute path together
before changing version processing.

### 3. ctA049 and all003

For ctA049 only the plain string variant without foreign metadata
compiles. It admits the original, absent and empty attribute values
and rejects an unknown attribute and child content. The explicit
anySimpleType variants remain unsupported. Treat metadata processing
and implicit global attribute typing as separate concerns.

For all003 removing mixed content exposes repeated all-member limits.
Reducing all maxima to one still leaves mixed content unsupported.
Keep this case behind the more isolated reference change.

## Reproduction

Use the [recursive package qualification](../recursive-attribute-paths/README.md#reproduction)
at the original candidate revision. Set `$payload` to the signed
beta.12 replay directory and `$library` to the recorded local candidate
Bosak.Schema.dll. From the Schema repository run

```powershell
python -B docs/schema-rc-readiness/remaining-33-review/replay.py $payload $library
```

The default run compares the regenerated report with the saved one.
