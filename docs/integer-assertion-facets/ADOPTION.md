# Integer assertion facet adoption

Recorded 1 December 2026 before implementation against Schema commit cfb358dd1d9254c7c6155efaa2f6eefa7aa74410.

The [XSD 1.1 Datatypes Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#rf-assertions), SHA-256 cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8, defines assertions in §4.3.15. The facet sees the typed value in $value without a context item. Inherited and local predicates are conjunctive, and a false result or dynamic error rejects the value.

Adopt the existing bounded integer expression grammar in value-only mode for integer-family restriction facets. Context-dependent expressions and general XPath remain outside the profile. The existing expression, token, depth, range, and digit limits apply, with at most eight effective assertion facets per value. Complex-type xs:assert retains its contextual semantics.
