# Repeated ITEM occurrences and type selection

25 December 2026. Diagnostic review of the [description package](../item-description/package-replay.json)
from aca05a35dcaf072db88e5c720c401fb1d254deb6 and the identical tree at
86469b253a4004deca3d36e7f0956f3fe8ef5600. No specification adoption or
engine behavior changed.

The [product schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/product.xsd)
declares an unbounded item particle with an @id test selecting the short
type and a default long type. The original items contain a description
followed by an item with id 105. The complete order still stops at the
[ORDER extension](../assert019-review/README.md).

## Independent controls

The [runner](replay.py) isolates the items element. It varies named and
inline owners, maxima of one, two, 16 and unbounded, and eight particle
layouts. Each of the 64 catalogs receives the same 28 instances. The
original order is checked separately.

| Particle layout | Result across both owners |
| --- | --- |
| ITEM alone or either equivalent direct layout | All 18 finite catalogs compile. All six unbounded catalogs stop at the extended occurrence check. |
| Short or long extension without alternatives | All 16 fail even with a finite maximum. The short form reaches a sequence requirement and the long form expects an abstract product base. |
| Both alternatives, @id only or default only | All 24 stop during compilation. The named owner reaches inherited integer or scalar alternative checks. The inline owner reaches the short or long extension refusal first. |

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
admits the two extensions as isolated roots. A wrapper adds a type or
changes the root declaration, taking the schema outside that admission.
The direct variants demonstrate that repeated children with attributes
and descriptions already work with finite maxima. They do not establish
derived type identity, selection by id or unbounded support.

## Assessment and replay

The [receipt](review.json) records 1,793 observations per session. Of
these, 1,289 stop before assessment, 420 are invalid and 84 valid. For
the admitted shapes, a maximum of two rejects three children and a
maximum of 16 rejects 17. Distinct second items exercise attribute paths,
decimal normalization and description order. The [reader](Reads.cs)
compares both public sessions on 546 attributes, 66 descriptions and
84 XML exports. The runner independently checks expected values and
occurrences from the input. One combined reader run exceeded 120 seconds.
Each catalog now runs separately with the same timeout.

The frozen audit remains at 190/196 with 118 valid matches, 72 invalid
matches and six unsupported cases. Use the signed beta.12 replay directory
for `$payload` and the qualified alpha.88.local assembly for `$library`.

```powershell
python -B docs/schema-rc-readiness/repeated-items-review/replay.py $payload $library
```

## Next boundary

First admit the numeric base and one fixed derived type under a finite
items wrapper. Compare each assessment, typed path and export with its
direct counterpart. Then qualify the unbounded particle with an explicit
processing limit. Keep per-item selection separate and test empty id,
missing id, mixed order and conflicting description content.
