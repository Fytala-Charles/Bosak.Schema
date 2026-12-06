# Shared occurrence budget for two named sequences

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.4.4.3–3.4.4.4 and 3.9.4.2–3.9.4.3. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds a closed document-root sequence with two distinct local named particles using the scalar layouts of the department and employee fixtures. The first owner contributes three required scalar children and the second contributes four. Both consume a shared budget of sixteen scalar slots. This also bounds the total nodes below 64 and uses no application attributes. At least one particle declares an extended maximum. Original occurrence and order violations are invalid. An occurrence mix allowed by the schema but outside the shared budget is Unsupported. Root keys and keyrefs are separate slices.

Both facades match nine controls, including two qualified mixes, a seventeen-slot refusal, finite maximum enforcement, order, missing required particles and the built-in int value boundary. Both original sequences validate after removing identity constraints. All 806 frozen observations match the preceding candidate. [Facade controls](SHARED-REPETITION-CONTROLS.json) [Frozen replay](SHARED-REPETITION-REPLAY.json)

Release verification passed all 32,547 tests (2,367 internal and 30,180 public-consumer), including eighteen new facade checks.
