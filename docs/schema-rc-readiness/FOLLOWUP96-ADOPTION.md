# Two-step selectors on repeated rows

Recorded before implementation on 16 December 2026 at Schema revision `d39aae20d80e193332d66fd4c3fb5acddf1773c6`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.3, 3.4, 3.8, 3.9 and 3.11, especially 3.11.4 on selector scope, qualified node sets, key uniqueness and reference lookup. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.1 for string equality.

Bind a local descendant row selector and its required string key to a two-step descendant row/child selector with an optional string attribute field. Restrict traversal to the declared singleton children of a single repeated global row particle. Retain the existing assessment budgets for finite and unbounded repetition. Mixed content, derived attribute sets, instance overrides and general selector XPath remain outside this extension. Use the [prior diagnostic matrix](FOLLOWUP95-NEXT.json) without changing its inputs.

## Local qualification

Unpublished `0.56.0-beta.11.96` matches 16 of the [96 authored cases](FOLLOWUP95-NEXT.json), up from four. Both sessions [agree on every result](FOLLOWUP96-SELECTORS.json). Finite and unbounded rows support forward references, missing optional attributes, duplicate key detection and unmatched references. Direct input and catalog tests also distinguish an empty attribute from an absent one. A declared maximum of three rejects four rows. Unbounded rows accept 16 and return Unsupported at 17.

The [qualification receipt](FOLLOWUP96-QUALIFICATION.json) covers all 34,797 source tests and an isolated package replay of the same 32,372 public tests. Both sessions match all 151 frozen cases and 192 prior child-field controls. The [41-instance review](FOLLOWUP87.md) retains 28 matches at the Unix epoch and 1 January 2001 UTC, and 29 on 1 January 2026 UTC. All three have 12 Unsupported. Only assert_034 differs by date.

## Next investigation

The original idH034 remains Unsupported. Of the 80 remaining authored cases, 48 stop at mixed content and 32 at complex extension. The [12 focused controls](FOLLOWUP96-NEXT.json) isolate text on a mixed child with directly declared attributes. [Both sessions](FOLLOWUP96-NEXT-RESULTS.json) currently return Unsupported for all 12. Check that the selected attribute supplies the reference value even when element text differs. Then compare a declared extension with an instance type override and verify governing type and attribute provenance.
