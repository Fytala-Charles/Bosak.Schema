# Conditional equality assertions on repeated integer records

Recorded before implementation on 15 December 2026 on Schema revision `e5476934a8f1e225ee6d81a802105bcaca7530d6`.

- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.4, 3.4.4, 3.4.6, 3.9, 3.12 and 3.13 govern type selection, extension of a concrete base, occurrences and assertion evaluation.
- [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/), sections 3.5.2, 3.6 and 3.8 cover general comparisons, logical expressions and conditionals. Compare required singleton fields as integers and the required attribute by exact lexical equality.
- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`, section 3.4.25 covers positiveInteger.

Limit this extension to a no-namespace sequence of records with three required positive integer fields, one required string attribute and an optional named extension adding one positive integer. Admit one alternative with one or two attribute equalities and up to two conditional assertions with conjunctive field comparisons and an unconditional true fallback. Preserve the shared 16-value ceiling. General XPath evaluation, optional fields and arbitrary extension chains are excluded.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30` and [authored controls](FOLLOWUP68-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished package `0.56.0-beta.11.69` matches 29 of the [37 original instances](FOLLOWUP69-REPLAY.json) through both session types. The original typeAlternatives_001 instance selects the four-field extension for the square and rectangle and keeps the three-field triangle. Public readback verified all 11 integer values in document order and XML export. One type alternative and seven key reference instances remain unsupported.

All [60 polygon controls](FOLLOWUP69-CONTROLS.json) match. The [qualification receipt](FOLLOWUP69-QUALIFICATION.json) covers 34,122 passing source tests. The 31,697 public tests passed again against the isolated package, including 25 new tests. The API comparison found no public changes. Signed beta.11 remains the publication baseline.

## Nested attribute diagnostics

The [60 new controls](FOLLOWUP69-NEXT.json) separate a string attribute, explicit anySimpleType, zero and range tests, and their combination. Four singleton string controls match. The other [56 controls](FOLLOWUP69-NEXT-RESULTS.json) return Unsupported. Explicit anySimpleType on the local date-of-birth attribute fails even with one parent and child. Unbounded repetition of either level fails independently with a string attribute. Address these paths before restricting the attribute to a date or selecting empty content for zero.
