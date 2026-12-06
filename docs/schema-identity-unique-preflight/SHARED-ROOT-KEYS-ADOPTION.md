# Independent root keys on the shared sequence

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.11.2–3.11.4 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds two named root keys to the qualified shared sequence, one for each distinct owner. Each key binds a single required, qualified built-in `xs:int` child field. A descendant selector is admitted only when its expanded name cannot match any scalar terminal under either owner. Each key compares values in its own set, and requires a field value for every selected owner. The shared document budget and original QName bindings apply. Keyref and other multiple-constraint shapes remain outside this slice.

Both facades match nine controls covering the two original instances with keyref removed, duplicate aliases within each key, equal values across different keys, missing fields, duplicate names, selector scope and unbound prefixes. All 806 frozen observations match the preceding candidate. [Facade controls](SHARED-ROOT-KEYS-CONTROLS.json) [Frozen replay](SHARED-ROOT-KEYS-REPLAY.json)

Release verification passed all 32,565 tests (2,367 internal and 30,198 public-consumer), including eighteen new facade checks.
