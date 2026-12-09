# Nested purchase-order item sequence in addD001

The pinned original has two addresses, two items under a named Items container, and both country attributes supplied as US. Its positive expectation is Valid. Both facades agree across 54 observations over the original and 26 diagnostic controls. All inputs assemble. [Replay inputs](PURCHASE-ORDER-ITEMS-PROBE-REQUEST.json) [Replay outcomes and binary hash](PURCHASE-ORDER-ITEMS-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Original unbounded declaration, including with one or zero instance items or no country constraint | Compile Unsupported at extended particle admission |
| Bound the item declaration to two and keep both addresses | Compile Unsupported at the aggregate representation ceiling, even for zero instance items |
| Bound the original two-address shape to one item | Compiles. A complete item or empty items container validates. A second item is invalid |
| Keep two-item declaration bound and remove one address from the schema and instance | Two items validate and a third is invalid |
| Reduced shape with wrong country, out-of-range quantity, or missing or malformed SKU | Invalid |
| Reduced shape with country omitted while its fixed declaration remains | Assessment Unsupported. Removing the fixed constraint lets the omission validate |

The controls isolate three boundaries. The source particle guard refuses the unbounded nested occurrence. A finite two-item declaration with the original two addresses exceeds the current aggregate representation limit. An omitted fixed country attribute is a separate assessment gap exposed by the reduced controls.

Next qualify a bounded two-item representation for the original two-address shape using supplied country values. Preserve the named containers, original item order and existing checks for quantity, SKU, price, comment and date. Then qualify the original unbounded declaration under a measured runtime capacity before applying omitted fixed country attributes.
