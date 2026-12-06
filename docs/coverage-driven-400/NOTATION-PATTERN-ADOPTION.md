# A lexical pattern on a derived NOTATION type

Adopts XSD 1.1 Datatypes ??3.3.19, 4.3.4 and 4.3.5 from the immutable 5 April 2012 Recommendation. A NOTATION restriction derived from the admitted direct enumeration can add patterns under the existing regex limits. Patterns inspect the collapsed instance lexical form, including its prefix. The inherited enumeration continues to compare expanded names. The primitive restriction still requires a direct enumeration. Additional derivation levels and length facets remain outside this slice. [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)

Both facades accept the unchanged W3C fixture. Six controls check lexical normalization, base membership and prefix-sensitive pattern matching. The original is the only change among 806 frozen observations. [Facade controls](NOTATION-PATTERN-CONTROLS.json) [Frozen replay](NOTATION-PATTERN-REPLAY.json)

All 32,705 Release tests passed (2,367 internal and 30,338 public-consumer), including twelve new facade checks.
