# Remaining 25 audit cases

22 December 2026. The review uses the [chapter inheritance package](../chapter-inheritance/README.md)
at 5b9ee9acc7ece1ae128f88be92c92a79a3db5193 and the identical tree at
fc5bd0d49d868bfacfe2e7b6d42c105c5fe64961. No engine behavior changed.

The [replay](replay.py) checks the package DLL, signed beta.12 dependencies,
audit inputs and outputs, and agreement between the two public sessions.
The [report](review.json) records the first refusal for each original
followed by fourteen diagnostic schemas. All 25 remaining records match
the [previous review](../remaining-29-review/README.md) after removing
s3_4_1v11, particlesIc006, s3_12ii05 and cta0012.

| Stage | Expected valid | Expected invalid | Total |
| --- | ---: | ---: | ---: |
| Assembly | 8 | 5 | 13 |
| Compilation | 9 | 3 | 12 |
| Total unassessed | 17 | 8 | 25 |

The original audit remains at 105 valid and 66 invalid verdicts.
Of 616 additional controls, 169 validate, 161 are invalid and 286
stop before assessment. The controls compare two candidate changes.

## First priority is s3_12ii01

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/S3_12/s3_12ii01.xsd)
has one tested float restriction on a named simple-content base. The
[floating selector](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L1302)
accepts this shape. The [table size check](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3278)
requires at least two entries when alternatives are present.

| Float table | Valid | Invalid | Unassessed |
| --- | ---: | ---: | ---: |
| Original single test | 0 | 0 | 94 |
| Same test twice | 50 | 44 | 0 |
| Extra selector after original | 45 | 49 | 0 |
| Extra selector before original | 45 | 49 | 0 |

All three admitted variants reject the original malformed float and
all 15 placements of a malformed value in sequences of one to five
elements. The duplicate preserves the fallback for an unmatched selector.
Adding a distinct selector makes five more malformed values invalid.
Exact case, surrounding spaces, absent selectors, special float values,
mixed selections, foreign names and occurrence limits are covered.

Record specification evidence before extending only the floating table
to one tested entry. Compare the original with the duplicate on all 94
instances. Verify typed reads, exported XML and unchanged exclusions for
other table families. The duplicate is a diagnostic control only.

## Defer wildcard s3_10_1v02

The [wildcard compiler](../../../src/Bosak.Schema/Assessment/NativeStrictSuffix.cs#L663)
first rejects the named owner in all four named variants. With an inline
owner both variants retaining notQName fail the attribute check. Removing
notQName exposes the occurrence limit. An optional singleton still fails
on the namespace tokens.

After those simplifications, substituting absolute namespace URIs admits
the schema. With global integer declarations, 14 controls validate and
10 fail. Removing those declarations changes one result. A single b
element containing x passes when lax assessment has no declaration.
These variants also allow an empty sequence and reject a second child.
They cannot establish support for the original exclusions or repetition.

## Reproduction

Use the signed beta.12 payload and the qualified local DLL from the linked
package. The default run compares all 39 traces and control outcomes
against the saved report.

```powershell
python -B docs/schema-rc-readiness/remaining-25-review/replay.py $payload $library
```
