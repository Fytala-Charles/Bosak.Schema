# Direct restriction substitution member adoption

Recorded 1 December 2026 before implementation against Schema commit 5a1fed98e402ef3214a6c8eddf76263a8922671d.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines affiliation constraints and substitutability in §§3.3.6.1 and 3.3.6.3–4. A restriction step prevents substitution when the head blocks restriction. The block affects the particle match, while independent member assessment still uses the member's declared type.

Admit direct members explicitly naming a supported atomic type whose recorded immediate restriction base is the head's atomic type. Preserve the actual member declaration, value and facets. Existing non-overlap, closed same-namespace, and compositor bounds apply. Transitive type derivation, substitution affiliation chains, compound and complex derivations, and additional derivation controls remain outside this slice.
