# Remaining unsupported cases after PR 214

18 December 2026 | [Merged source](https://github.com/Fytala-Charles/Bosak.Schema/commit/29782922b35b289264f9425464f478357519f1b0) | [122 original refusals](cases.csv) | [26 diagnostic results](copies.csv)

**Investigate mgJ023 first.** A named type has one choice with one
required local element. The choice occurs once or twice. Moving the
maximum onto the child in a diagnostic copy preserves both the choice
and the instance. Both sessions returned Valid. The original still
returns Unsupported.

## Reconciliation

The merged source matched the [qualified integer package output](../namespaced-int-content/package-replay.json)
byte for byte. Of 196 original instances, 48 received the expected valid
verdict and 26 the expected invalid verdict. The remaining 122 across
109 groups stopped before assessment, 50 in assembly and 72 in compilation.
The catalog expects 74 valid and 48 invalid results among those refusals.

Only the Positive and Negative instances of derivationmethod00102m2
left the [previous inventory](../after-213/README.md). Every remaining
case ID, expectation, stage, code and diagnostic message matched. The
table retains the earlier first-refusal families and trace details.

| First refusal | Instances |
| --- | ---: |
| Particles and occurrences | 30 |
| Identity paths | 19 |
| Catalog composition | 14 |
| Namespace URI policy | 11 |
| Attribute type resolution | 8 |
| Wildcards | 8 |
| Derivation and facets | 7 |
| Declaration structure | 7 |
| Mixed content and alternatives | 7 |
| Assertions and version conditions | 5 |
| Schema attributes | 4 |
| Recursive types | 1 |
| Identity value constraints | 1 |

## Diagnostic comparison

The [verifier](replay.py) changes schema copies for five original
instances and adds 21 authored controls. Expected values for the authored
controls apply to the modified schemas. No copy contributes to the audit.

| Candidate | Change and observed behavior | Review decision |
| --- | --- | --- |
| mgJ023 | Move maxOccurs 2 to e1. Counts 1 and 2 passed, 0 and 3 failed. Wrong local names and namespaces failed. Two text values passed. | First choice. The existing member check enforces the complete count range in this shape. |
| s3_4_6ii01 | Change a one-member all group to a sequence. Only count 2 passed among 0 through 3. The original instance has one child. | Review separately. The [all compiler](../../../src/Bosak.Schema/Assessment/NativeAll.cs#L70-L72) restricts the member minimum even though assessment counts occurrences. |
| mgN002 | Flatten default-bound nested sequences. All six children in order passed. Missing, swapped and duplicate children failed. | Defer pending review of nested declaration identity and capacity. |
| wildG008 and wildG021 | Replace the target-namespace wildcard with a reference to bar. Both originals matched their labels. In both copies a matching bar passed and a nested foo containing bar failed. | Defer. A reference to bar cannot dispatch to other eligible globals, including the owner itself. |

## Guardrails for mgJ023

The [choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs#L217-L246)
already supports a maximum on a direct alternative. The [assessor](../../../src/Bosak.Schema/Assessment/NativeChoice.cs#L340-L350)
selects the branch from the first child and checks subsequent expanded
names against it. With two alternatives in a modified schema, two e2
children passed but e1 followed by e2 failed. Repeating the outer choice
could select different branches, so moving its bound across multiple
alternatives would change the accepted language.

The [existing contract](../../choice-anytype-terminals/GUIDE.md) excludes
outer repetition. A future experiment needs a separate adoption record
against [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.8.4 and 3.9.4. Limit it to a no-namespace named root type,
one direct choice with explicit bounds 1 and 2 and one required local
element with implicit type and occurrence bounds. Preserve the existing
anyType text limits. Keep references, nested groups, nullable or repeated
members, multiple alternatives and other outer bounds outside the change.

The verifier also checks [CAT-065](../../../tests/TestData/ChoiceAnyTypeTerminals/cases.json)
and [PT-016](../../../tests/TestData/Particles/case-plan.json) from the
merged revision. Both still return Unsupported at outer choice compilation.
Preserve those results. Test both direct and catalog creation, typed reads
in physical order, export, cancellation and repeated elements with distinct
text. Replay the 196 originals and all 13 consumer runs. Only mgJ023 is
a proposed gain. Signed beta.12 remains the baseline and RC promotion stays on hold.

## Reproduction

Use the pinned SDK with the merged commit available. From the repository
root, set `$request` to the [frozen input](../audit-97/REPLAY.md) and run
the following command.

```powershell
python -B docs/schema-rc-readiness/after-214/replay.py $request
```

The verifier exports the merged source and fixtures into a temporary
directory, checks the frozen request and output digests, verifies the
two exclusions and compares both tables. Use `--write` only to regenerate
the tables.
