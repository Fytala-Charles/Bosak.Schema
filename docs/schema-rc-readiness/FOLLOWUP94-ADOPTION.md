# Named identity rows and substitution members

Recorded before implementation on 16 December 2026 at Schema revision `ee972754a299d056a795edb4c23c9bfd21b39a32`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.3, 3.4, 3.8, 3.9 and 3.11 for substitution group affiliation, type identity, sequence particles and identity-constraint selection. Keep the existing string comparison rules under [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.1.

Limit named rows to empty complex content with one optional local string attribute. Admit one direct substitution member sharing the same named type in the unqualified paired sequence. Count the head and member against the same particle limit. Match identity selectors against the actual expanded element name. Preserve the existing assessment limits. Derived-type substitution, transitive complex affiliations and arbitrary identity paths remain outside this extension.

Use the [original idH029 case](FOLLOWUP87-MANIFEST.json) and [60 authored controls](FOLLOWUP93-NEXT.json). Retain previous inputs and results.

## Local qualification

Unpublished `0.56.0-beta.11.94` matches the original idH029 instance. Direct and catalog sessions accept alternating uid and uid2 elements sharing a named type. No public API changed.

The [41-instance review](FOLLOWUP87.md) has 27 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP94-2001.json). Only assert_034 differs from its original expectation at those dates. At [1 January 2026 UTC](FOLLOWUP94-2026.json), 28 match. All three contexts retain 13 Unsupported. Signed beta.11 matches four. These sample counts do not measure overall conformance.

Both sessions match all [60 named-row controls](FOLLOWUP94-NAMED.json) from [follow-up 93](FOLLOWUP93-NEXT.json), up from 25. Tests separately select the head and the substitution member, move the unresolved value between them, read back a member attribute and enforce the combined particle limit. A different named type with the same structure remains outside the profile.

The [qualification receipt](FOLLOWUP94-QUALIFICATION.json) covers 34,779 source tests and an isolated package replay of the same 32,354 public tests. All 151 frozen instances remain green.

## Next investigation

The [192 child-field controls](FOLLOWUP94-NEXT.json) vary outer and inner occurrence limits, string versus complex child content, one versus two parent attributes and the presence of identity constraints. Both sessions [match 44 cases](FOLLOWUP94-NEXT-RESULTS.json). The other 148 return Unsupported at compilation.

With constraints, the admitted cases require a single string child and one optional attribute. First isolate the additional parent attribute. Then distinguish a single selected value from multiple field nodes. For idH006, check the field rules for an element with complex content before extending the repeated child budget. Record adoption evidence before semantic changes.
