# Adopted string castability predicates

Adopts XPath 2.0 (14 December 2010), section 3.10.3, its Functions and Operators Recommendation of the same date, sections 17.1.1 and 17.1.3.4, and XSD 1.1 Datatypes (5 April 2012), sections 3.3.5 and 4.3.13.3. [XPath 2.0](https://www.w3.org/TR/2010/REC-xpath20-20101214/) [Functions and Operators](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) [XSD Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/)

The native string assertion predicate accepts the singleton typed string as its operand and an explicitly namespace-bound integer or double atomic target. It reuses the bounded XSD 1.1 lexical parsers, including double +INF and exponential overflow to infinity. A malformed lexical value yields false. Existing character, integer-digit and assertion budgets still apply, and a capacity refusal remains Unsupported. Catalog assembly checks original prefix bindings before moving components. This slice exercises the predicates through the existing simple-type assertion path. Complex simple-content assertion facets are a separate step.

All 806 frozen observations match the attribute-retention candidate. The original cta0042 still reaches the local alternative declaration refusal. [Frozen replay](CASTABILITY-REPLAY.json)

All 32,309 Release tests passed (2,361 internal and 29,948 public). Nineteen authored direct cases exercise both facades and two catalog controls exercise both facades across three context timezones.
