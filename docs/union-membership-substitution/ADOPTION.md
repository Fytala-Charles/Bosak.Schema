# Union membership in substitution groups

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.16.6.3 clause 2.2.4 permits a type to qualify through membership in a union, with no facets on the head union or any intervening union. Sections 3.3.6.1 and 3.3.6.3 govern affiliation checks and particle matching. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-st-derived-ok)

The bounded native profile checks a member's recorded ancestry against the types reachable through unfaceted unions. It uses the matched element's own declaration and retains the native restriction-block rule for distinct simple types, consistent with the blocked simple-type derivation check in section 3.16.6.3 clause 2.1. This slice covers substitution affiliations and particle matching. Union membership in xsi:type overrides and complex derivation remain outside the slice.

## Verification

All 31,806 Release source tests passed (2,330 internal and 29,476 public). Nine new cases exercise both catalog facades, covering direct and nested membership, recorded derived members, an empty restriction, blocking, inherited and intermediate facets, unrelated types, and selected integer values. One existing schema keeps its input and now expects Valid for plain integer membership in an unfaceted union. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
