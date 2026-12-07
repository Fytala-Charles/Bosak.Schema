# A global unconditional integer type alternative

Adopts XSD 1.1 Structures ??3.3.2.1, 3.3.4.1?3.3.4.2, 3.12.2 and 3.12.4 from the 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits a single unconditional built-in integer alternative on a bare global declaration at the validation root. The declaration retains its implicit anyType. The alternative selects integer before any instance-specified override is checked. The same-name skip wildcard neither resolves the global declaration nor applies its alternative. General alternative tables and non-root use remain outside this slice.

Both facades match six controls covering the unchanged fixture, non-integer skipped content, direct integer validation and compatible or incompatible instance types. The internal identity proof verifies that the declared anyType and governing integer remain distinct. The original fixture is the only change among 806 frozen observations. [Facade controls](WILD080-ALTERNATIVE-CONTROLS.json) [Frozen replay](WILD080-ALTERNATIVE-REPLAY.json)

All 32,791 Release tests passed (2,369 internal and 30,422 public-consumer), including twelve new facade checks.
