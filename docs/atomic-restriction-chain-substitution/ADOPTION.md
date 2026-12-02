# Atomic restriction-chain substitution adoption

Recorded 2 December 2026 before implementation against Schema commit 5aa4b55f890c1029f8b6110bc029d8a3d428fd6c.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines transitive type derivation and its interaction with head blocking in §§3.3.6.1 and 3.3.6.3–4.

Admit direct substitution affiliations when the canonical member type reaches the canonical head type through recorded atomic restriction steps. Resolve recorded named bases in the closed simple-type table. Cycles or absent links cannot establish eligibility. The particle checks the existing head restriction block when the member type differs. The existing affiliation, namespace, component, and compositor limits remain. Unrecorded edges and compound or complex derivations remain outside this slice.
