# Product ID fixture preflight

The unchanged W3C `ID_test64335_2240.v` fixture combines an unbounded choice among four products, abstract complex-content extension chains, and an inherited optional `xs:ID` attribute. Both assessment facades agree on the following observations at source commit `33afc68b`. [Probe input](PRODUCT-ID-PROBE-REQUEST.json) [16 facade observations](PRODUCT-ID-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Unchanged fixture or flattened types with the original choice | Compilation stops at the unbounded occurrence. |
| Cap the choice at four, with either original or flattened types | Compilation stops at the bounded outer-choice shape check. |
| Keep the Apparel extension and replace the choice with a singleton sequence | Compilation stops at the complex-content shape check. |
| Flatten Apparel into a singleton sequence | The original apparel instance validates and preserves equivalent XML. An ID beginning with a digit is invalid. |
| Declare a standalone ID attribute | The valid ID is accepted. |

First qualify a bounded repeated choice of flattened product types. Verify mixed branch order, repeated selection of one branch, global ID uniqueness across branches, and representation limits. Then qualify the abstract extension chains and check that inherited IDs retain their type and declaration. Replay the unchanged fixture after both prerequisites are in place.
