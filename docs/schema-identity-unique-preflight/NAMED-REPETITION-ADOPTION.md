# Extended occurrences of a named simple-content particle

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.4.4.2–3.4.4.4 and 3.9.4.2 for particle occurrence and attribution. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds extended occurrences on a sole local document-root sequence particle with a named built-in integer simple-content or empty-content type and two optional unqualified attributes, one of each built-in type. It keeps the original schema maximum, including unbounded, and applies the existing per-document node, scalar and attribute budgets. Each element contributes one node, up to two attributes and one reserved scalar slot. Empty types reserve the same slot and contribute no typed value. The effective capacity is 16 occurrences. Wildcards, assertions, value constraints, and additional particles in this extended shape remain outside the scope.

Both facades match eight controls. The three original unbounded sequences validate when their unique declarations are removed. The unchanged originals now reach the compound unique boundary. All 806 frozen observations match the preceding candidate. [Facade controls](NAMED-REPETITION-CONTROLS.json) [Frozen replay](NAMED-REPETITION-REPLAY.json)

Release verification passed all 32,419 tests (2,367 internal and 30,052 public-consumer), including sixteen new facade checks and the native proof of declaration identity under unbounded occurrence.
