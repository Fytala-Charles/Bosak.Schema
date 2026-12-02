# Multiple substitution heads

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.2 and its common mapping rules define the QName list and select the first head's type when the member omits its type. Sections 3.3.6.1 and 3.3.6.3 require acyclic affiliations, derivation checks for each direct head, and transitive matching subject to target-head blocking. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#element-decls)

The native slice admits nonempty head lists within the existing 256-character and closed declaration bounds. Every head belongs to the member's namespace. Each edge uses the previously admitted simple-type eligibility check. Empty lists, inline member types, cross-namespace affiliation, and complex member derivation remain outside the slice.

## Verification

All 31,747 Release source tests passed (2,330 internal and 29,417 public). Eight new cases exercise both catalog facades. They cover first-head inheritance, explicit member types, repeated heads, XML whitespace, converging paths, cycles, and missing heads. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
