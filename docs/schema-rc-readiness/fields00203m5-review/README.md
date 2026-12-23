# Local self-field uniqueness in fields00203m5

23 December 2026. Diagnostic review of the [Boolean simple-content
package](../boolean-simple-content/package-replay.json) built at
556ade50eb2f6ff39508469538b7809b1f807b18 and the identical tree at
f8fcb7fdeea38858f454a37cc0be92bd343cdef1. No engine behavior changes.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/IdConstrDefs/fields/fields00203m/fields00203m5.xsd)
declares a qualified root and an unqualified local number element of
type xs:anySimpleType in a sequence with unbounded maximum. The unique
constraint selects ./number and reads each selected element with field
dot. The original instance contains two numbers with explicit xs:string
and identical text 3.0. The expected instance verdict is invalid.
Assembly stops before any duplicate comparison. The case stays unsupported.

## Four independent checks

| Control | Observed behavior |
| --- | --- |
| Keep the original root and local children | Both ./number and number hit the prefixed path requirement. |
| Remove the constraint and declare string | The repeated sequence still fails compilation. Moving maxOccurs to its sole child permits compilation. |
| Repeat the child with no constraint | The local anySimpleType declaration is unsupported. A string declaration accepts the original duplicate pair. |
| Declare a standalone global anySimpleType | Plain text validates. Explicit string, decimal and unknown type requests are unsupported. A global string accepts explicit string and rejects the other two. |

The [catalog assembly code](../../../src/Bosak.Schema/Assessment/NativeSchemaIncludes.cs)
checks selector and field paths before compilation. The existing
[typed self-field route](../../../src/Bosak.Schema/Assessment/NativeRootStringIdentity.cs)
uses a repeated global anyType reference, descendant selector and
Boolean or decimal values. The [instance-type resolver](../../../src/Bosak.Schema/Assessment/NativeInstanceType.cs)
also limits overrides on anySimpleType. The standalone controls isolate
that last restriction without invoking the particle or identity code.

## Evidence

The [runner](replay.py) compares three namespace arrangements, three
occurrence placements, three declared types and three selector choices.
Each of the 81 schemas has 24 probes. The fixture probe always uses
the original XML, including when a namespace variant changes the expected
shape. Other probes adjust element names for the variant. The eight
standalone observations are reported separately in the [receipt](review.json).

| Repeated-child matrix | Count |
| --- | ---: |
| Assembly refusals | 45 |
| Compilation refusals | 22 |
| Compiled schemas | 14 |
| Valid assessments | 76 |
| Invalid assessments | 260 |
| Unassessed inputs | 1,608 |

Both sessions agree on all 1,952 observations. For the 76 valid matrix
inputs, [typed reads](Reads.cs) compare 153 ordered child values and
both XML exports. Without a constraint, strings preserve surrounding
spaces and distinguish 3.0 from 3.00. With a qualified integer child
and a bare prefixed selector, 3 and +03 violate uniqueness while 3 and
4 validate. The unconstrained integer control returns two integer threes.
That comparison isolates a working value-space check.

## Next implementation boundary

Record immutable specification adoption before any semantic change.
Start with a repeated single local particle, an unqualified direct-child
selector and a self field. Preserve the declared anySimpleType and the
selected string type separately. Compare the selected string values
without numeric conversion or whitespace collapse. Require distinct
values to pass and adjacent and nonadjacent duplicates to fail. Test
wrong namespaces, missing type requests, unsupported selected types,
occurrence bounds and document limits independently. Keep the existing
integer and global anyType paths covered. Do not count the original as
resolved until compilation succeeds and the duplicate comparison runs.

## Reproduction

Set $payload to the signed beta.12 replay directory and $library to the
isolated alpha.78 Bosak.Schema.dll. The runner verifies the input,
assembly, dependency and audit output hashes before checking all 196
original cases and comparing the probes with the saved receipt.

```powershell
python -B docs/schema-rc-readiness/fields00203m5-review/replay.py $payload $library
```
