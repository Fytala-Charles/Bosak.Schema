# ITEM attribute and description extensions

24 December 2026. Diagnostic review of the [buyer-choice package](../buyer-choice/package-replay.json)
from 3e7881b9a03935586f2ec9a9513d9039060cb4f5 and the identical tree at
6f9d5ab39e058cb9688df77f2dee7bed50faa623. No engine behavior or
specification adoption changed.

## What fails

The original [product schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/product.xsd)
declares optional quantity (positive integer) and price (nonnegative
decimal) on ITEM. SHORT_ITEM_DEFN extends it with an optional string id.
LONG_ITEM_DEFN adds one required string description. The parent chooses
the short type when id is present. The [full order](../assert019-review/README.md)
still stops at the separate ORDER extension check.

The [runner](replay.py) isolates one item as the root, removing repetition
and type alternatives. It tests six base layouts with five declarations
each. The layouts use no attributes, quantity alone, price alone, both
original attributes, quantity with unrestricted decimal price, and two
strings. Each layout runs the same 27 instances.

| Declaration | Compiled | First result |
| --- | ---: | --- |
| ITEM alone | 6/6 | All six base layouts compile. |
| Short extension | 0/6 | The compiler expects a sequence, attributes and optional assertions. |
| Long extension | 0/6 | The product extension path requires an abstract product base. |
| Direct attributes including id | 6/6 | The original short item validates with the original attribute types. |
| Direct description and attributes | 6/6 | The original long item validates with the original attribute types. |

Both extension refusals persist even with an empty base. In the
[nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
the existing attribute group extension expects a single optional string
on the base. The string sequence extension expects an existing sequence.
Neither covers these two ITEM shapes. Direct declarations test the
content and values independently. They provide no evidence for derived
type identity or inherited declaration ownership.

## Values and assessment

With both original attributes, all three direct layouts reject zero
and fractional quantities, negative prices and malformed decimal text.
Changing PRICE to xs:decimal admits the negative price. The short item
preserves string id 105, integer quantity 2 and decimal price 20. The
long item preserves quantity 1, decimal 88.1 and the book description.
The additional probes preserve whitespace around the id and description,
an empty description string and the original XML spelling of +02 and 088.10.

The [receipt](review.json) covers the unchanged order plus 30 isolated
catalogs. Of 811 observations per session, 325 stop before assessment,
84 are valid, 362 invalid and 40 unsupported during assessment. The
[reader](Reads.cs) compares 78 root attributes by name, 31 descriptions
and 84 XML exports per session. The audit stays at 190/196 with 118 valid
matches, 72 invalid matches and six unsupported cases.

## Next implementation boundary

Start with the two original optional ITEM attributes and one additional
optional string attribute. Require resolved base identity and preserve
the inherited declarations. Compare all 27 assessments with the direct
short control. Check duplicate attribute names, missing bases and cycles.
Then qualify a single required description against the long control.
Keep repeated items and alternative selection separate.

## Replay

Set `$payload` to the signed beta.12 replay directory and `$library` to
the qualified alpha.86.local Bosak.Schema.dll. The runner verifies the
input, binaries and original audit output before comparing controls.

```powershell
python -B docs/schema-rc-readiness/item-extensions-review/replay.py $payload $library
```
