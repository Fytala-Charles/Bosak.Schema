# Derived NOTATION enumerations on nested attributes

Adopts XSD 1.1 Datatypes ??3.3.19 and 4.3.5 from the immutable 5 April 2012 Recommendation. A restriction enumeration must remain within its base value space. The native profile admits one enumeration-only restriction over a direct NOTATION enumeration. It retains the base type chain and uses expanded-name equality. Other facets and additional derivation levels are deferred. [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)

Both facades match the unchanged valid and invalid W3C fixtures. Six regression cases and three include controls exercise base membership, lexical normalization, and original namespace context. The two W3C admissions are the only changes among 806 frozen observations. [Facade controls](NOTATION-DERIVED-CONTROLS.json) [Frozen replay](NOTATION-DERIVED-REPLAY.json)

All 32,693 Release tests passed (2,367 internal and 30,326 public-consumer), including twelve new facade checks.
