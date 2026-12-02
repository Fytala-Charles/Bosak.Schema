# Integer substitution under decimal heads

Adopted 2 December 2026 from the immutable W3C XSD 1.1 Recommendations of 5 April 2012. Datatypes section 3.4.13 defines integer as a restriction of decimal (SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`). Structures sections 3.3.6.1 and 3.3.6.3 apply the derivation to direct affiliations and particle matching (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). [Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#integer) ? [Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec)

The bounded native profile shares the canonical integer-to-decimal edge between affiliation checks and the existing instance-type index. Substitution uses the matched element declaration and preserves integer value transport and bounds. Existing instance-type representation limits continue to apply.

## Verification

All 31,767 Release source tests passed (2,330 internal and 29,437 public). Six new cases exercise both catalog facades. They cover typed integer results, lexical and unsignedByte bounds, instance matching with block, and affiliation rejection with final. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
