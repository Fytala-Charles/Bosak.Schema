# Bounded five-level sequence for the nested keyref fixture

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.3.2?3.3.4, 3.4.7 and 3.9.4.2?3.9.4.3. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds a closed, local element-only sequence shape with two optional singleton containers, a required singleton container, and two required anyType terminals along the inner branches. The root plan may use depth five. Node, scalar and attribute budgets continue to apply. Assessment uses the existing anyType projection. The original fixture with its identity constraints remains outside this structural slice.

Both facades validate the original instance against the constraint-free schema and preserve equivalent XML. Eight controls cover optional containers, missing and out-of-order particles, and refusal beyond the admitted compile-time or instance depth. The original schema still reports Unsupported at the identity declaration. All 806 frozen observations are unchanged. [Facade controls](NESTED-KEYREF-STRUCTURE-CONTROLS.json) [Frozen replay](NESTED-KEYREF-STRUCTURE-REPLAY.json)

All 32,645 Release tests passed (2,367 internal and 30,278 public-consumer), including sixteen new facade checks.
