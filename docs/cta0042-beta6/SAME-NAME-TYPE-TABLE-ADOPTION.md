# Fixed-one same-name type tables

This slice adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.3.2.3, 3.3.4.1, 3.8.4, 3.8.6.3, 3.8.6.4 and 3.12.6. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

Matching expanded names are admitted only when all matching positions have fixed-one occurrences and compile through the previously qualified local lexical table. Within this grammar, equivalence requires the same declared type and matching ordered comparison values and target components. The assessor consumes one element for each position and retains that position's original declaration. Other same-name shapes, including tables compared outside this grammar and repeated occurrences, remain outside this slice.

Both native facades validate the unchanged W3C fixture and preserve equivalent XML. The fixed-one controls cover lexical fallback, branch-sensitive invalidity, too few or too many positions, conflicting tables and the optional-position boundary. The earlier Unsupported control for the same upstream bytes is superseded by this admission and remains in the previous replay receipt. Exactly one of 806 frozen observations changed. [Facade controls](SAME-NAME-TYPE-TABLE-CONTROLS.json) [Frozen replay](SAME-NAME-TYPE-TABLE-REPLAY.json) [Previous receipt](LOCAL-TYPE-TABLE-CONTROLS.json)

All 32,340 Release tests passed (2,364 internal and 29,976 public-consumer). This replaces two facade assertions for the prior Unsupported control, adds fourteen same-name facade assertions, and adds one native declaration identity proof.
