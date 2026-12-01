# XSD word escape adoption

Recorded 1 December 2026 before implementation against Schema commit 17c764e9f698b3da3a7dc46c2d2fa9d4a3bc5dfa.

The [XSD 1.1 Datatypes Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#nt-MultiCharEsc) is pinned at SHA-256 cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8. Sections 4.3.4 and G.4.2.5 govern the pattern facet and the word escapes. XSD word characters belong to Unicode Letter, Mark, Number or Symbol categories. The uppercase escape matches the complement, including the Punctuation, Separator and Other categories.

The bounded automaton uses the runtime Unicode database for these two escapes. Existing limits apply per scalar and per class member. General category escapes and character-class subtraction are outside this adoption.
