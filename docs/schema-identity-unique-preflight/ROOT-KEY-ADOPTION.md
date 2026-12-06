# Root key over required scalar children

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.11.2–3.11.4 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds one root key on the qualified repeated named two-child sequence. A prefixed child selector may use the descendant abbreviation when the selected name can occur only at the admitted owner position. The fields select the required integer child alone, or the required integer and string children in either order. Assessment compares complete typed keys in the existing bounded document and uses ordinal string equality. Other descendant paths, missing field declarations, mixed attribute fields and keyref remain outside this slice.

Both facades match the two unchanged W3C cases and ten authored controls. The controls verify integer alias duplicates, an empty string key component, missing required children, unbound prefixes and selector qualification. All 806 frozen observations match the preceding candidate. [Facade controls](ROOT-KEY-CONTROLS.json) [Frozen replay](ROOT-KEY-REPLAY.json)

Release verification passed all 32,491 tests (2,367 internal and 30,124 public-consumer), including twenty new facade checks.
