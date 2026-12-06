# Bounded NOTATION enumerations

Adopts XSD 1.1 Datatypes ?3.3.19 and ?4.3.5 from the 5 April 2012 Recommendation and XSD 1.1 Structures ?3.14 from the same immutable publication date (Structures SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). [Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) [Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits a direct restriction of xs:NOTATION with one to sixteen enumeration values. The values must name declared notations and are compared using namespace and local name. Typed values retain NOTATION identity with a QName payload. Derived restrictions and additional facets are deferred in this slice.

Both facades match six controls, including expanded-name aliases, missing declarations and excluded values. All 806 frozen observations are unchanged. [Facade controls](NOTATION-ENUMERATION-CONTROLS.json) [Frozen replay](NOTATION-ENUMERATION-REPLAY.json)

All 32,681 Release tests passed (2,367 internal and 30,314 public-consumer), including twelve new facade checks.
