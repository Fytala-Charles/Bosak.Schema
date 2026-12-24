# Purchase order assertion review

24 December 2026. Diagnostic review of the [wildcard package](../open022/package-replay.json)
from 20f5b972f0826ce46d5e2c9029d4badbecb2ecbd and the identical tree at
060766b4463e2b277abb5502379da406495d74a7. No engine or specification
adoption changes.

The original [order schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/po.xsd)
includes [product.xsd](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/mixed/assertions/po_sample/product.xsd).
Both sessions stop during compilation of Assert/assert_019. The upstream
expectation for assert_019_2 is valid.

## Extension and assertions

ORDER extends PO_BUSINESS_RULES with eight children and a required id.
The [extension compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
requires a bare sequence on the path reached here. Removing id reaches
a requirement for an abstract product base. Both results hold for all
eight subsets of the three inherited assertions. In a one-child version
without the include, keeping id reaches a different sequence and
attribute check. Removing id still reaches the abstract base check.

The direct currency controls drop inheritance. Both attribute layouts
compile without assertions. Masks use bit 1 for the address test, 2 for
tax and 4 for the bill. The address expression exceeds the 512-character
limit. Currency-only arithmetic controls report a decimal lexical refusal.
The following controls restore the referenced paths to separate these
diagnostics from the expression grammar.

| Isolated shape | Without assertions | With assertions |
| --- | --- | --- |
| Two ADDRESS children | Original, empty and partial addresses validate | The 524-character test exceeds capacity. Compacting whitespace to 380 characters reaches unsupported structural grammar. |
| Two priced items and decimal totals | Original and both incorrect totals validate | Tax, bill and both together reach unsupported structural grammar. |

The amounts controls use bit 1 for tax and 2 for the bill. The fixture
sums 88.10 and 20 without weighting by quantity. Tax is 10.81 and the
bill is 118.91. Both empty addresses are permitted by the final true()
branch. A populated address must have street1, city and country.
Any future implementation should test these differences explicitly.

## Independent type checks

- BUYER chooses between a sequence and Establishment. The choice
  requires direct scalar alternatives today. The sequence alone accepts
  Jimmy then Nice and rejects the incomplete name and company.
- ADDRESS accepts a three-character city and rejects a two-character
  city. EMAIL rejects a malformed address and PRICE rejects a negative value.
- A single ITEM accepts positive quantity and price, rejects zero quantity
  and negative price, and rejects both extended shapes. SHORT_ITEM_DEFN
  adds an id attribute. LONG_ITEM_DEFN adds a description. Both extensions
  fail separately. A repeated plain ITEM reaches an occurrence restriction.
  Restoring the alternatives reaches the inherited integer alternative check.

Start with a bounded choice between one scalar sequence and one scalar
element. Test the optional middle name, missing last name, both branches
together, ordering and public reads. Keep repeated alternatives, extension
and inherited assertion semantics separately qualified. The original case
stays unsupported until the complete schema and instance work together.

## Replay

The [runner](replay.py) verifies the signed beta.12 audit input and
dependencies, the alpha.85.local assembly and the prior audit output.
The [receipt](review.json) covers 68 catalogs including the unmodified
fixture. Nine compile and 59 stop during compilation. Each session
records 264 observations with 229 unassessed, 15 valid, 19 invalid and
one unsupported assessment. The [reader](../particlesdb006-review/Reads.cs)
also compares 11 ordered string values and six XML exports per session.
The original audit remains at 190/196 with 118 valid matches, 72 invalid
matches and six unsupported cases.

Use the signed beta.12 replay directory for `$payload` and the qualified
alpha.85.local Bosak.Schema.dll for `$library`.

```powershell
python -B docs/schema-rc-readiness/assert019-review/replay.py $payload $library
```
