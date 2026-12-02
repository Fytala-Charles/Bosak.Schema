# Transitive substitution affiliations

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.6.1 requires acyclic affiliations. Section 3.3.6.3 defines the affiliation chain, target-head blocking, and type derivation. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec)

The bounded native profile admits chains of single-head, same-namespace affiliations among closed global element declarations. Each link retains existing simple-type eligibility. Multiple heads, cross-namespace affiliation, and complex member derivation remain outside this slice. The existing closed declaration budget bounds traversal.

## Verification

All 31,739 Release source tests passed (2,330 internal and 29,409 public). Nine new cases cover transitive matching, inherited facets, target-head blocking, direct assessment, and invalid affiliation paths through both catalog facades. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
