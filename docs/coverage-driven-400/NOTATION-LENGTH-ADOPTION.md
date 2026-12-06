# Deprecated NOTATION length facets

Adopts XSD 1.1 Datatypes ??3.3.19.1, 4.3.1, 4.3.2 and 4.3.3 from the immutable 5 April 2012 Recommendation. The bounded derived NOTATION profile admits length, minLength and maxLength over the existing direct enumeration. These facets use the existing expanded-name component consistency rules. Instance assessment continues to enforce enumeration and any pattern without measuring the length of the name or prefix. Further derivation and the direct primitive restriction retain their previous boundaries. [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)

Both facades match the four unchanged valid W3C fixtures. The authored controls verify that a one-character declared notation remains valid with length four, that an undeclared notation is invalid, and that negative lengths and inverted bounds invalidate the schema. These four original admissions are the only changes among 806 frozen observations. [Facade controls](NOTATION-LENGTH-CONTROLS.json) [Frozen replay](NOTATION-LENGTH-REPLAY.json)

All 32,721 Release tests passed (2,367 internal and 30,354 public-consumer), including sixteen new facade checks.
