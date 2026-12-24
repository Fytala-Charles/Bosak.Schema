# Included model group and inline extension in groupB010v

23 December 2026. Diagnostic review of the [named wildcard package](../named-sequence-wildcard/package-replay.json)
built at e48bdbdb88c04ac1d7c39ce7cd8bb63425894141 and the identical
tree at 7e67fb94800dcfbb5140f57697343f24cee918f2.

The [entry schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/group/groupB010.xsd)
declares a named base with one required child r1. The global elem
extends that base inline by referencing model group a from the
[supplied include](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/msData/group/groupB010.imp).
The global doc references elem. The original instance supplies r1 and
then a under elem. The upstream expectation is valid. Both sessions
assemble the catalog and stop during compilation at the element-only
sequence check in [NativeNestedSchema](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs).

## What the controls isolate

| Schema shape | Compiled | Result |
| --- | ---: | --- |
| Inline extension with included group, local group or direct sequence | 0/48 | Removing doc, changing both leaves to strings or dropping unused declarations does not clear the refusal. |
| Named extension using the included or local group | 0/32 | Moving the extension into a named type alone does not help. |
| Named extension using a direct sequence | 8/32 | Only two explicit string leaves work. Either implicit leaf reaches the abstract product base check. |
| Flat sequence with included group, local group or direct leaves | 64/64 | Both direct and wrapped assessments work when the corresponding global exists. Retaining an unused base also works. |
| Base alone | 16/16 | Only r1 is required. Supplying the pair fails. |
| Missing, renamed, duplicate or foreign group library | 0/8 | Four unsupported and four invalid catalogs. |

In the original extension, a missing or renamed group is masked by
the sequence refusal. In the flattened controls both reach unresolved
group handling. Duplicate groups are invalid during compilation and
a mismatched target namespace is invalid during assembly in both shapes.

The flat pair controls preserve order and whitespace. They reject
reversal, missing children, repeats, a foreign a and substitution of
the unused foo. A nested child under a is unsupported for the implicit
leaf and invalid for the explicitly typed string. The attG and foo
declarations do not change these results.

## Next implementation boundary

Start with the anonymous extension of a named single-leaf base by
one required group reference. Resolve the supplied group and keep
the base type, the original global elem and its doc reference intact.
Test both direct and wrapped paths and distinguish missing and duplicate
groups. The flattened forms provide comparison cases only. They do
not establish derived type identity. No engine behavior or specification
adoption changes in this review.

## Replay

The [runner](replay.py) checks the pinned input, package assembly,
dependencies and original audit output. The [receipt](review.json)
records 200 distinct catalogs and 4,800 observations per session.
Of these catalogs 88 compile, 108 are unsupported and four are invalid.
The [typed reader](Reads.cs) compares 528 ordered values and 276 XML
exports per session. The original sample stays at 186/196 with 115
valid matches, 71 invalid matches and 10 unsupported cases.

Use the signed beta.12 replay directory for `$payload` and the qualified
alpha.81.local Bosak.Schema.dll for `$library`.

```powershell
python -B docs/schema-rc-readiness/groupb010v-review/replay.py $payload $library
```
