# Closed choice and all substitution adoption

Recorded 1 December 2026 before implementation against Schema commit f1db79d50810340cf172f2f71be34e1014793686.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cos-equiv-derived-ok-rec), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines same-type substitutability in §§3.3.6.3–4, choice and all recognition in §§3.8.4.1.2–3, deterministic particle attribution in §3.8.6.4 and particle matching in §3.9.4.

Extend the admitted direct same-type substitution matcher to existing choice and all reference particles. Choice selects one particle; the head and members of that particle share its bounds. All tracks each particle, so a head and member cannot fill the same single occurrence twice. Retain the matched original declaration and reject competing expanded names. The existing compositor, nesting, and occurrence limits and the exclusions for chains, cross-namespace affiliation, and derived member types remain.
