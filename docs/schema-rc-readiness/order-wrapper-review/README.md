# Purchase order wrapper review

25 December 2026. Diagnostic review of the [item-selection package](../item-selection/package-replay.json)
from 29b40971b272c30216a5b7b3f825827138ff4923 and the identical tree at
e0c2b76e4a0aa7a58170dacf21992884512c5c96. No engine behavior or
specification adoption changed.

## Composition boundaries

The original [purchase order](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/po.xsd)
still stops at the ORDER extension with its required id. The
[runner](replay.py) retains that original two-document catalog. It then
combines declarations into one document, removes the three assertions
and compares 120 layouts. Each includes email, tax, bill amount and
currency. The other dimensions are direct declaration or extension of
an empty base, required id or no id declaration, three buyer layouts,
both addresses or neither, and five item collection layouts.

| First result in the 120 layouts | Catalogs |
| --- | ---: |
| Extension with required id reaches the bare sequence check | 29 |
| Extension without id reaches the abstract product base check | 29 |
| Scalar-only extension reaches the sequence and attributes check | 2 |
| Direct ORDER with the original buyer choice reaches the single-root choice check | 20 |
| Direct ORDER reaches the inherited integer alternative check | 16 |
| Direct ORDER exceeds the nested capacity | 6 |
| Direct ORDER compiles | 18 |

The [choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
currently admits BUYER in isolation. After removing the buyer or using
the personal name sequence, nesting the two-alternative item collection
still fails at both maximum two and unbounded. Replacing it with a
two-item numeric base sequence permits assessment when the remaining
layout fits. Named and inline numeric item types give the same results.

## Capacity and values

Five additional controls isolate the [nested representation limit](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
without items. They vary the optional middle name and the number of
optional fields in each address. With four scalar order fields and
two required buyer fields, two five-field addresses allow 16 scalar
values. Adding the optional middle name raises the maximum to 17 and
stops compilation. The original three buyer and two six-field address
layouts require 19 before descriptions. The compiler counts potential
fields even when the supplied shipping address is empty.

The three smaller layouts accept both sparse and fully populated
instances. The 12 admitted layouts with items accept clean empty
numeric items and reject whitespace-only text inside those items.
The controls reject zero quantity, an extra item and missing required
id. An undeclared root id is unsupported. Without business assertions,
changed nonnegative tax and bill amounts and a partial shipping address
can validate. These controls do not establish inherited assertion support.

## Replay and next step

The [receipt](review.json) contains 126 catalogs and 1,567 observations
per session. Twenty-one catalogs compile. Of the observations, 1,339
stop before assessment, 78 validate, 141 are invalid and nine are
unsupported during assessment. The [reader](Reads.cs) compares 250
attributes, 582 scalar fields and 78 XML exports across both sessions.
The runner independently derives the expected paths and typed values.
The audit remains 190/196 with 118 valid matches, 72 invalid matches
and six unsupported cases.

Start with a nested BUYER choice under a direct ORDER containing only
the four scalar order fields alongside BUYER, with id absent or
required. Verify both buyer branches and the
paths of subsequent siblings. Qualify collection nesting and the larger
order budget separately before extension and assertion work.

Set `$payload` to the signed beta.12 replay directory and `$library`
to the qualified alpha.91.local Bosak.Schema.dll.

```powershell
python -B docs/schema-rc-readiness/order-wrapper-review/replay.py $payload $library
```
