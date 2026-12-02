# XSD digit escape adoption

Recorded 1 December 2026 before implementation against Schema main `c90177d6c524c1063fa521c37495819f38c469b3`.

The immutable [XSD 1.1 Datatypes Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) has SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8` (1,508,774 bytes). Section 4.3.4 defines the pattern facet. Appendix G defines the multi-character escape `\d` as `\p{Nd}`, the Unicode Decimal_Number category.

The candidate admits only `\d` in the existing bounded native grammar, including character classes. It uses the runtime Unicode category database and the existing Unicode-scalar automaton and work budgets. Numeric lexical alphabets retain their ASCII lowering. General property escapes, the complement escape and class subtraction remain outside this adoption.
