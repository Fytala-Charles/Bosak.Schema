# Root integer uniqueness

This slice adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.11.2–3.11.4 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile covers one root-scoped `xs:unique` with a prefixed direct child QName selector and a self field. The root has a direct sequence containing one local built-in integer particle. The check consumes the existing typed integer values after sequence assessment and respects the same capacity limits. Unprefixed or path selectors, constrained or nillable particles, composite fields, keys, references and nested constraint scopes remain outside this slice.

Both facades match the outcomes of the unchanged valid and invalid W3C cases. The controls confirm integer lexical aliases collide, an unbound selector prefix is invalid, and excess occurrences retain their capacity refusal. The exact two upstream admissions are the only changes in 806 frozen observations. [Facade controls](CONTROLS.json) [Frozen replay](REPLAY.json)

Release verification passed all 32,387 tests (2,365 internal and 30,022 public-consumer), including twelve new facade checks.
