# Mixed text and extended string attributes on identity rows

Recorded before implementation on 16 December 2026 at Schema revision `9046768dcc62fc86df414658385cef3d9fed5b91`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 2.7.1, 3.2, 3.3, 3.4 (including 3.4.6.5), 3.11.4 and 3.12 for instance type selection, extension, attributes, mixed text, field values and attribute uses. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.1 for string equality.

Limit the new shape to named local-namespace types with no child particles, optional string attributes and at most one extension adding a distinct attribute without changing content variety. Preserve base declarations, governing types, occurrence budgets and extension blocking. General complex derivation and XPath remain outside scope. Use [the original idH034 input](FOLLOWUP87-REQUEST.json), [the selector matrix](FOLLOWUP95-NEXT.json) and [the mixed text controls](FOLLOWUP96-NEXT.json).

## Local qualification

Unpublished `0.56.0-beta.11.97` accepts the original idH034 through both public sessions with direct and catalog input. The [96 selector cases](FOLLOWUP97-SELECTORS.json) and [12 mixed text controls](FOLLOWUP97-MIXED.json) all match. An extension can add one optional string attribute to a base with one optional string attribute. A blocked extension fails validation. The inherited attribute retains its declaration, and the added attribute belongs to the original element under its selected governing type. The keyref reads the attribute even when the mixed text differs. The existing 16-value budget admits eight such mixed rows.

The [qualification receipt](FOLLOWUP97-QUALIFICATION.json) covers all 34,802 source tests and an isolated replay of the same 32,376 public tests. Both sessions match all 151 frozen instances and all 192 previous child-field controls. The [41-instance review](FOLLOWUP87.md) has 29 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP97-2001.json), and 30 on [1 January 2026 UTC](FOLLOWUP97-2026.json). All three have 11 Unsupported. Only assert_034 differs by date.

## Next investigation

The original d4_3_15ii08 has integer simple content, an optional string attribute and an assertion testing its presence. The [30 controls](FOLLOWUP97-NEXT.json) vary the base datatype, assertion and supplied values. Both sessions [match 15 and return Unsupported for 15](FOLLOWUP97-NEXT-RESULTS.json). String content works with and without the assertion. Decimal works without it. Integer rejects the attribute even without an assertion.

Start with the integer extension and preserve the original integer value and attribute declaration. Then check presence on integer and decimal content. An attribute containing an empty string or the word false is present. Retain the invalid numeric lexical controls.
