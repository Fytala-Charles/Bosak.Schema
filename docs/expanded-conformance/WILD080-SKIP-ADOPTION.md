# A required local skip particle after a date

Adopts XSD 1.1 Structures ??3.8.6.3, 3.9.4.2 and 3.10.4.1 from the 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds a named root sequence with a required built-in date followed by one required local skip particle. The skip particle admits text-only leaves and retains their original XML and untyped value without resolving global declarations. The global type alternative in the unchanged fixture remains a separate prerequisite.

Both facades match nine controls covering same-name global declarations, required position and local namespace, invalid dates and projection limits. The internal identity proof verifies that the typed date retains its declaration and the skipped node stays untyped with no governing declaration. All 806 frozen observations are unchanged. [Facade controls](WILD080-SKIP-CONTROLS.json) [Frozen replay](WILD080-SKIP-REPLAY.json)

All 32,779 Release tests passed (2,369 internal and 30,410 public-consumer), including nineteen new checks.
