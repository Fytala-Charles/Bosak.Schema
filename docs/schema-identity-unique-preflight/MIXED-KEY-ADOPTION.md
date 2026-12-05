# Root key over an integer child and attribute

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.11.2–3.11.4 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native root-key profile admits a qualified integer child field paired with the original optional unqualified integer attribute of the same selected owner. Either field order is admitted. Every selected owner must supply both assessed integer values, and numerically equal pairs collide regardless of lexical spelling. Catalog assembly preserves the original binding of the prefixed child field and defers the local attribute field to the declaration binder. The eight-occurrence budget and existing selector scope apply. Other attribute field forms and keyref remain outside this slice.

Both facades match both untouched W3C cases and eleven authored controls. The controls verify that either selected owner missing the attribute fails the key, numeric aliases collide, zero is present, and undeclared attribute fields remain outside the scope. All 806 frozen observations match the preceding candidate. [Facade controls](MIXED-KEY-CONTROLS.json) [Frozen replay](MIXED-KEY-REPLAY.json)

Release verification passed all 32,529 tests (2,367 internal and 30,162 public-consumer), including twenty-two new facade checks.
