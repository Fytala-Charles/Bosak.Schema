# Named element-only sequence restriction

This slice adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.4.2.3–3.4.2.4 and 3.4.6.3–3.4.6.4. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile covers named element-only complex types with direct sequences of distinct local built-in string particles, each with a maximum of one. A derived sequence may omit optional base positions and make optional retained positions required. It retains the base's single unqualified, optional, unconstrained Boolean attribute and keeps the original derived particle declarations. The scope excludes wildcard and attribute changes, type changes, nested groups, mixed content, assertions, repetition, and restriction chains. Global type alternatives remain a separate slice.

Both facades match eight authored controls, including inherited attribute validation, narrowed content, and invalid schema restrictions. The unchanged upstream case now reaches the global type alternative refusal. All 806 frozen observations match the preceding candidate. [Facade controls](RESTRICTION-CONTROLS.json) [Frozen replay](RESTRICTION-REPLAY.json)

Release verification passed 29,992 public-consumer tests and 2,365 internal tests, including the native proof that the derived plan retains the canonical base attribute and its own child declaration.
