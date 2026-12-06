# Bounded repeated choice of product records

Adopts XSD 1.1 Structures ??3.8.4, 3.9.4.2?3.9.4.3 and 3.3.4.5 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds a named root choice of two to four distinct singleton branches with the flattened product layouts. Each product has four or six required built-in scalar children and one optional unqualified ID. Choice iterations may mix branches in document order. The shared budget is 24 scalar slots, which also bounds product owners and attribute states. Schema occurrence violations are invalid and otherwise permitted documents beyond the shared capacity are Unsupported. IDs are checked by the existing document-wide pass. Complex-content extensions remain a separate prerequisite for the original fixture.

Both facades agree on seven controls, including mixed branch order, document-wide ID uniqueness, the 24-scalar boundary and finite occurrence limits. The unchanged schema still needs complex-content extension support. All 806 frozen observations are unchanged. [Facade controls](PRODUCT-CHOICE-CONTROLS.json) [Frozen replay](PRODUCT-CHOICE-REPLAY.json)

All 32,735 Release tests passed (2,367 internal and 30,368 public-consumer), including fourteen new facade checks.
