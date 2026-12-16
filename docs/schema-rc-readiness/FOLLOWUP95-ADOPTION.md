# Child fields on repeated identity rows

Recorded before implementation on 16 December 2026 at Schema revision `e2c116318876c399d006fa3e23aab9f458e33c07`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.3, 3.4, 3.8, 3.9 and 3.11, especially 3.11.4 clause 3 for the cardinality and governing type of selected fields. Retain the string comparison rules of [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.1.

Limit this extension to simple string children or empty complex children with one optional string attribute, under rows with one or two optional string attributes. A selected empty complex child fails field validation. Its attributes cannot supply an element field value. Preserve distinct occurrence limits and bound the combined child count at 16 for repeated child groups. General field XPath, skipped nodes and unrestricted nesting remain outside this extension.

Use the [original idH006 case](FOLLOWUP87-MANIFEST.json) and [192 authored controls](FOLLOWUP94-NEXT.json). Retain prior inputs and results.

## Local qualification

Unpublished `0.56.0-beta.11.95` matches the original idH006 instance. Direct and catalog sessions compile the schema and reject the instance. The pid element has empty complex content. Its p attribute cannot supply a value for the field selecting pid. No public API changed.

The [41-instance review](FOLLOWUP87.md) has 28 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP95-2001.json). Only assert_034 differs from its original expectation at those dates. At [1 January 2026 UTC](FOLLOWUP95-2026.json), 29 match. All three contexts retain 12 Unsupported. Signed beta.11 matches four. These sample counts do not measure overall conformance.

Both sessions match all [192 child-field controls](FOLLOWUP95-FIELDS.json) from [follow-up 94](FOLLOWUP94-NEXT.json), up from 44. Tests distinguish a single empty string from empty complex content, reject two matching field nodes even with equal text, and check the second optional row attribute. The repeated group permits up to 16 child elements across the source rows.

The [qualification receipt](FOLLOWUP95-QUALIFICATION.json) covers 34,789 source tests and an isolated package replay of the same 32,364 public tests. All 151 frozen instances remain green.

## Next investigation

The [96 nested-selector controls](FOLLOWUP95-NEXT.json) vary finite and unbounded repetition, mixed content, direct and extended attribute declarations, instance type overrides and the presence of identity constraints. Both sessions [match four cases](FOLLOWUP95-NEXT-RESULTS.json). Those four use a finite sequence, directly declared attributes, no mixed content and no identity constraints. The other 92 return Unsupported.

For idH034, start with the finite row and bind the two-step selector `.//t/c` to its attribute field. Then isolate unbounded repetition and mixed content. Compare declared extension types with xsi:type only after the simple cases pass. Record adoption evidence before semantic changes.
