# Union restrictions in substitution groups

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Sections 3.3.6.1 and 3.3.6.3 apply derivation to direct affiliations and particle matching. Sections 3.16.6.3 clauses 2.2.1 and 2.2.2 and 3.16.6.4 cover recorded base ancestry and restriction facets. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits a union restriction whose recorded ancestry reaches the head's canonical union type. Assessment uses the matched element's facets and selected atomic type. The separate transitive union-membership rule in section 3.16.6.3 clause 2.2.4 remains outside this slice, along with explicit block and final on union declarations. Schema-level block defaults apply to particle matching.

## Verification

All 31,797 Release source tests passed (2,330 internal and 29,467 public). Seven new cases exercise both catalog facades. They cover transitive type ancestry, inherited enumeration and local pattern facets, selected atomic values, schema restriction blocking, direct assessment, unrelated unions and bare union membership. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
