# Global substitution member type adoption

Recorded 1 December 2026 before implementation against Schema commit 6f41c4359c649eb98b7041768c6cc5d1335db4e4.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#declare-element), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines the type fallback and affiliation in §3.3.2.1, global declarations in §3.3.2.2, and element declaration constraints in §3.3.6. A global member with no explicit or inline type takes the declared type of its first affiliated head.

Admit one same-namespace head in the closed schema, when the head has an admitted simple type and is not itself affiliated. Reuse the head type component with an independent member declaration and its own constraints and flags. Explicit member derivations, chains, cross-namespace or multiple affiliations, and particle references to affiliated heads remain outside this slice. Particle matching does not substitute members for a head in this round.
