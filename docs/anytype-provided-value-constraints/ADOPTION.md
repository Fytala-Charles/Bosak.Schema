# anyType provided value constraint adoption

Recorded 1 December 2026 before implementation against Schema commit ab7ab09598e89a13646245f812ceb03744e36b5e.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-elt), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines declaration constraints in §3.3.2 and §3.3.6 and instance enforcement in §3.3.4.3. For a fixed value with a mixed governing type, a supplied initial value must match the declaration's lexical form and there must be no element children. A declared default does not constrain supplied content. A nilled element may have a default but cannot have a fixed value.

Admit bounded default and fixed literals on anyType roots and sequence terminals already supported by the native profile. Preserve original values and the original declaration, and use ordinal lexical equality for fixed text. Empty values that require materialization and non-self instance type overrides on constrained declarations remain outside this slice. All and choice restrictions remain in place.
