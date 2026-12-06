# Root uniqueness with two attribute fields

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.11.2–3.11.4 and 3.11.6. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile adds one pair of direct unqualified attribute fields on the already admitted named attributed integer-content and empty-content particles. The fields must bind one built-in integer attribute and one built-in string attribute. A tuple is compared only when both values exist on the same selected element. Integer values compare numerically and strings use ordinal equality. The existing document budget and source selector binding apply. Pairs containing a self field and other field forms remain outside this slice.

Both facades validate the original positive case and reject the original duplicate case. Eight authored controls exercise lexical aliases, owner separation, incomplete tuples, empty strings, whitespace and undeclared fields. The original mixed-field case remains Unsupported at the field form check. All 806 frozen observations match the preceding candidate. [Facade controls](ATTRIBUTE-TUPLE-CONTROLS.json) [Frozen replay](ATTRIBUTE-TUPLE-REPLAY.json)

Release verification passed all 32,435 tests (2,367 internal and 30,068 public-consumer), including sixteen new facade checks.
