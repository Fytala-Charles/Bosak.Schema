# Element final and substitution affiliations

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.2.1 maps element `final` to substitution group exclusions. Section 3.3.6.1 applies those exclusions to each direct affiliation. Section 3.3.6.3 applies `block` when matching a particle through a direct or transitive affiliation. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec)

The bounded native profile admits explicit `final` on global atomic elements. It enforces restriction exclusions on the existing recorded derivation route. The extension token is recognized, and extension-derived and complex substitutions remain outside the profile. Schema-wide `finalDefault` is deferred because it also affects type definitions.

## Verification

All 31,761 Release source tests passed (2,330 internal and 29,431 public). Eight new cases exercise both catalog facades. They cover restriction and extension tokens, the empty value, #all, invalid syntax, same-type affiliation, transitive matching, and the distinction between schema rejection and particle blocking. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
