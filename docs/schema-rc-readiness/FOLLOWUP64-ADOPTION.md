# Recursive groups, temporal union assertions and interleaved all groups

Recorded before implementation on 15 December 2026 on Schema revision `ac407b8c301ee99f35f76e85baac0e16ba014aa2`.

- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`, sections 3.3, 3.4.4.3, 3.7 through 3.10, 4.2.5 and F.2 for element references, model groups, wildcard matching and override transformation.
- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`, sections 2.4.1.3, 3.3.7, 3.3.9 and 4.3.15 for union order, dateTime, date and assertions.
- [XPath and XQuery Functions and Operators 2.0, Second Edition, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/), sections 2, 7 and 17 for string conversion, starts-with and typed lexical forms.

Limit recursive group handling to a single direct model group with a required string head, optional repeated self-reference and required decimal attribute. Allow a second unused replacement only when it has a single string particle. Preserve declaration identity and the existing recursive budgets. Limit the union assertion to a one-to-four digit prefix of the string value of a typed date or dateTime. The typed year must reflect midnight rollover. Limit inline interleave to a required all group with local anyType members, disjoint lax wildcard and bounded member counts. No arbitrary recursive groups, general XPath expressions or unrestricted wildcard overlap.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`, [prior replay](FOLLOWUP63-REPLAY.json) and [diagnostic variants](FOLLOWUP63-NEXT.json) are separate from adoption evidence.

## Local qualification

The [local replay](FOLLOWUP64-REPLAY.json) retains all 15 prior matches and adds five. Both sessions agree on every case in the [unchanged selection](FOLLOWUP61-MANIFEST.json). All 17 remaining cases return Unsupported. The [signed beta.11 replay](FOLLOWUP61-SIGNED-FOLLOWUP61.json) retains two matches.

| Category | Cases | .63 matches | .64 matches |
|---|---:|---:|---:|
| Override | 6 | 5 | 6 |
| Assertion | 7 | 5 | 7 |
| Type alternative | 8 | 3 | 3 |
| Open content | 8 | 1 | 3 |
| Key reference | 8 | 1 | 1 |

- over007 rejects the trailing foot after replacement. The matching group allows a required string head and optional repeated references to the original owner. The other replacement adds no declaration. Nested positive and negative controls check the required decimal attribute at each level.
- assert-simple006 checks the typed year in each date and dateTime member. Midnight rollover crosses the year boundary before prefix comparison. The public package caller read the four members in their original date, dateTime, date, dateTime order through both sessions.
- open008 counts each named particle independently. A second occurrence remains available after intervening wildcard content. The wildcard is disjoint from declared names. Public package checks preserved the original element order and the three wildcard values.

The [30 previous diagnostic inputs](FOLLOWUP63-NEXT.json) and [results](FOLLOWUP64-CONTROLS.json) remain separate from conformance counts. A date-only assertion, a closed repeated all group and an all group mixing typed and anyType declarations remain outside this extension.

The [qualification receipt](FOLLOWUP64-QUALIFICATION.json) covers 2,423 internal and 31,588 public source tests. The same 31,588 public tests passed against the isolated package, including 37 additions. Public API comparisons against .63 and signed beta.11 retained 55 types and 663 members. All 33 Python and 22 Node workflow tests passed. The 35, 43 and 79-case selections remain green. The 748-case replay retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md). No release was published.

## Further investigation

The [60 diagnostic inputs](FOLLOWUP64-NEXT.json) and [results](FOLLOWUP64-NEXT-RESULTS.json) isolate three remaining open content groups. They have no effect on sample selection or counts.

1. For open027, a single-occurrence inline sequence accepts an extra after the declared elements and rejects it before the last declared element. The repeated leading particle and inheritance of the base suffix need separate review.
2. For s3_4_1v07, a flattened all group at the document root enforces suffix placement. A closed derived root also compiles. The nested form and the derived suffix form each still fail compilation.
3. For s3_4_1ii03, removing the default exposes strict processing and typed particle limits. The simplified lax anyType control works with an absolute namespace URI. Keep the original relative namespace and default declaration in the frozen case.
