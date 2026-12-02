# Inline substitution member types

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.2.1 gives an inline type priority over substitution-head inheritance. Sections 3.3.6.1 and 3.3.6.3 check derivation for each affiliation and blocking for particle matching. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits inline simple types when the existing native compiler can compile them and their recorded atomic restriction chain reaches each direct head type. Existing bounds and outcomes for unsupported derivations still apply. Inline complex types and cross-namespace affiliation remain outside the slice.

## Verification

All 31,753 Release source tests passed (2,330 internal and 29,423 public). Six new cases exercise both catalog facades. They cover inline and inherited facets, target-head restriction blocking, direct assessment, and an incompatible secondary head. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
