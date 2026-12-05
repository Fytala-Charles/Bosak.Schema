# Extended occurrences of a named two-child sequence

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.4.4.3–3.4.4.4 and 3.9.4.2–3.9.4.3. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds a sole repeated named element-only particle with two distinct required local scalar children, one built-in integer and one built-in string. The closed named type has no attributes, wildcards, assertions or nested containers. The original maximum is retained and the existing document budget reserves three nodes and two scalar values per occurrence, allowing up to eight occurrences. A finite schema maximum remains a validity rule. A schema-valid occurrence count above the native representation ceiling remains Unsupported. Key and keyref stay outside this slice.

Both facades match ten controls. The original instances validate when only the key declarations are removed. Tests cover eight and nine occurrences, finite and unbounded limits, and required child validation. The unchanged originals still refuse the key declaration. [Facade controls](KEY-REPETITION-CONTROLS.json) [Frozen replay](KEY-REPETITION-REPLAY.json)

Release verification passed all 32,471 tests (2,367 internal and 30,104 public-consumer), including twenty new facade checks.
