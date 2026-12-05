# Extended occurrences with one optional integer attribute

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.2.4.1, 3.4.4.2–3.4.4.4 and 3.9.4.2–3.9.4.3. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The existing bounded two-child sequence can also carry one optional unqualified local built-in integer attribute without a value constraint. Each occurrence reserves three nodes, two scalar slots and one attribute slot. The original maximum still determines schema validity and the native scalar budget still limits assessment to eight occurrences. Original child and attribute declaration and owner identities are preserved by the normal assessment path. The identity-constraint field profile is unchanged in this slice.

Both facades match eight controls covering the original unbounded sequences after removing the keys, attribute presence and type, the native capacity boundary, and schema maximum enforcement. The original mixed keys still reach the field-binding refusal. All 806 frozen observations match the preceding candidate. [Facade controls](MIXED-KEY-REPETITION-CONTROLS.json) [Frozen replay](MIXED-KEY-REPETITION-REPLAY.json)

Release verification passed all 32,507 tests (2,367 internal and 30,140 public-consumer), including sixteen new facade checks.
