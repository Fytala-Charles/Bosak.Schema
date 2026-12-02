# Empty substitution-head lists

Adopted 2 December 2026 from the immutable W3C XSD 1.1 Recommendations of 5 April 2012. Structures sections 3.3.2 and 3.3.2.1 define the QName list, the set of affiliations, and the order for choosing a declared type (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Datatypes section 2.4.1.2 allows empty list values (SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`). [Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) ? [Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)

The native profile interprets a zero-item QName list as an empty affiliation set. With no first head to supply a type, the regular explicit or inline type applies, followed by the existing anyType default when there is no declared type. The existing lexical input capacity and the closed global declaration boundary apply.

## Verification

All 31,784 Release source tests passed (2,330 internal and 29,454 public). Seven new cases exercise both catalog facades. They cover empty and whitespace-only lists, named and inline scalar types, the anyType default, and particle matching with a genuine affiliate and an unaffiliated element. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
