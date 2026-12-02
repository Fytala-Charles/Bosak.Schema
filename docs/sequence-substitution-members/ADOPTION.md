# Closed sequence substitution adoption

Recorded 1 December 2026 before implementation against Schema commit 13c3be19ef3760c7ce93ba390b93978706f91d5e.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines affiliation and same-type substitutability in §§3.3.2 and 3.3.6.3–4, deterministic particle attribution in §3.8.6.4, and element sequence validation in §3.9.4.2.

Allow explicit member declarations with the same canonical simple type as their sole same-namespace head in a closed schema. Nested sequence reference particles accept their head and direct admitted members. Occurrence bounds apply to the particle across all names, and the original matched declaration governs each node. A sequence with overlapping admitted names is outside the profile. Existing restrictions on substitution controls, chains, cross-namespace heads, derived member types, and choice/all substitution remain.
