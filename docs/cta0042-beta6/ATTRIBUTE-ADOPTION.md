# Adopted base attribute retention for string simple-content restriction

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.4.2 (attribute-use mapping, clause 3.2) and 3.4.6.3 (valid restriction). [Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits a named string simple-content restriction with no local members over a named base with one optional unqualified local xs:integer attribute. The derived type reuses the original attribute use and declaration. The existing text restriction path supplies the derived governing and atomic types. The slice excludes attribute changes, defaults, wildcards, and assertion facets.

Both facades accept the original cta0042 restriction types when each is selected directly with its assertion facet removed. The unchanged original still returns Unsupported. All 806 frozen observations match beta.6. [Isolated controls](ATTRIBUTE-CONTROLS.json) [Frozen replay](ATTRIBUTE-REPLAY.json)

All 32,259 Release tests passed (2,361 internal and 29,898 public). Six authored cases run through both facades and one internal check verifies retention of the original attribute declaration and separate derived type identities.
