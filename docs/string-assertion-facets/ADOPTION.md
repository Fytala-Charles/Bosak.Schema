# String assertion facet adoption

Recorded 1 December 2026 before implementation against Schema commit 19b9a072092c13078e19296affc97c794704bb87.

The [XSD 1.1 Datatypes Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#rf-assertions), SHA-256 cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8, defines assertions in §4.3.15. The facet sees the whitespace-normalized typed value in $value without a context item. Inherited and local predicates are conjunctive.

Adopt bounded string equality and inequality against a string literal, optionally through normalize-space($value), and ends-with($value, literal) for the existing string family. Use XML whitespace and ordinal comparison for codepoint equality and suffix matching, following the [XPath 2.0 Functions and Operators Recommendation of 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) sections 7.3.1, 7.4.5 and 7.5.3. Only unprefixed function names and explicit $value operands are admitted. General XPath, context-item expressions, optional explicit collation arguments, and anyURI assertion facets remain outside the bounded profile. A maximum of eight effective assertions and the existing per-value work budget apply.
