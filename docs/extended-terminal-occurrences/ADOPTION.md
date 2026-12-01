# Extended terminal occurrence adoption

Recorded 1 December 2026 before implementation against 8d8eb775678a70106e90a1a3707222de21010dd1.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-particle), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines particle maxima and the unbounded value in sections 3.9.1–2 and sequence validation in 3.9.4.2.

Admit a finite Int32 maximum above 16 or an unbounded maximum for the sole effective simple-valued element particle in a supported sequence. The existing minimum restriction of zero or one and limit of 16 assessed occurrences remain. Instances beyond that limit are Unsupported as a representation-capacity refusal. Complex particles and multi-particle sequence shapes retain the earlier declaration boundary. Preserve element reference identity and use the capped instance size when checking the surrounding static representation limits.
