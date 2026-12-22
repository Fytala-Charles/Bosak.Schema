# Inline title alternatives in s3_12v02

22 December 2026. This review uses the [single floating alternative package](../single-floating-alternative/README.md)
at 4d5c25b732cef21da3a1c92932b69f2b6df4dd09 and its identical tree at
917944abb9a35b747ddbee87da01c6e1a047a271. No engine behavior changed.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/S3_12/s3_12v02.xsd)
has two inline complex types restricting the declared title type to
string or integer content. A named third branch uses an integer-first
union with string. The last entry selects the declared mixed type.
The valid original instance remains unassessed in both sessions.

## Evidence

The [replay](replay.py) checks all 196 audit results against the package
receipt and compares 14 tables with 106 instances each. The first nine
vary text and number independently between inline, named and omitted.
Four more use overlapping tests in both orders, with inline or named
types. The last reverses the union members in the named control.

| Tables | Count | Valid per table | Invalid per table | Unassessed per table |
| --- | ---: | ---: | ---: | ---: |
| At least one inline branch | 7 | 0 | 0 | 106 |
| Named integer selected for number | 3 | 58 | 48 | 0 |
| Number uses string or fallback | 3 | 80 | 26 | 0 |
| Reversed union | 1 | 0 | 0 | 106 |

The [report](review.json) records 414 valid, 222 invalid and 848
unassessed controls. The original instance passes all six admitted
variants. The integer branch rejects 22 additional instances covering
five counts of malformed numbers, all 15 placements among text titles,
an empty number and a decimal. Both overlap orders confirm first-match
selection. The reversed union has a separate member-order refusal.

The [typed diagnostic](Reads.cs) compares five paths per admitted table
through the scalar and node sessions. In the fully named table, 007
returns string 007 for text and default, integer 7 for number and mixed.
Mixed abc returns string abc. XML export preserves the original 007
spellings. Equal string values alone cannot establish anonymous type
identity or distinguish the text branch from fallback.

## Implementation boundary

The [table check](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3279)
requires empty alternatives. The following loop resolves a named target.
The [restriction compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3207)
already handles the named forms of these two restrictions.

Record specification evidence before implementation. Reuse the restriction
checks for inline simple content while retaining anonymous type identity
and the original declared base. Preserve first-match order, the named
union, default handling and the five-title limit. Compare each inline
variant with its named counterpart and check type identity independently.
Keep the historical report unchanged.

## Reproduction

Use the signed beta.12 payload and the qualified local DLL from the linked
package. The runner verifies the binary and audit hashes and compares
the regenerated results with the saved report.

```powershell
python -B docs/schema-rc-readiness/inline-title-review/replay.py $payload $library
```

## Generator correction on 22 December 2026

The original inline integer-first variant at 921754d6 contained two
string restrictions. Sequential substitutions replaced the inserted
integer block a second time. Replacing from the end of the source now
preserves the intended order. Only that variant changed. The original
package rejected both versions before selection, so the corrected replay
still matches the unchanged saved report. The named overlap probes were
unaffected. The [implementation replay](../inline-title-alternatives/README.md)
checks both orders and retains the original duplicate-string case.
