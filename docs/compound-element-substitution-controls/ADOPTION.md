# Explicit blocking on list and union elements

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.2.1 maps explicit element block and final without distinguishing simple-type varieties. Sections 3.3.6.1 and 3.3.6.3 apply final to direct affiliations and block to particle matching. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile now applies its existing explicit controls to admitted list and union declarations. An element block overrides the schema default. Element final remains global and checks direct affiliations. Complex derivation and schema-wide finalDefault remain outside this slice.

## Verification

All 31,814 Release source tests passed (2,330 internal and 29,484 public). Eight new cases exercise both catalog facades, covering list and union heads, exact-type acceptance, restriction blocking, explicit empty override of a schema default, and direct affiliation exclusion by final. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
