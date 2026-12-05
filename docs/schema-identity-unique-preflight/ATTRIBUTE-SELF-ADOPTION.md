# Root uniqueness with an integer attribute and self field

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.11.2–3.11.4 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds a two-field unique tuple with one unqualified built-in integer attribute and the self field of the admitted named integer simple-content particle. Either field order is admitted. Assessment compares the two typed integers associated with the same original child, and a missing attribute omits the tuple. The existing document budget and selector binding apply. Self fields on empty types, other mixed field forms, and key or keyref remain outside this slice.

Both facades reject the unchanged mixed-field W3C duplicate. Eight authored controls cover separate field values, reordered fields, missing attributes, lexical aliases and excluded substitutions. All three original compound cases match their expected outcomes and the 806 frozen observations match the preceding candidate. [Facade controls](ATTRIBUTE-SELF-CONTROLS.json) [Frozen replay](ATTRIBUTE-SELF-REPLAY.json)

Release verification passed all 32,451 tests (2,367 internal and 30,084 public-consumer), including sixteen new facade checks.
