# Two unbounded global references in a root sequence

## Implementation adoption

Adopt sequence matching in sections 3.8.4.1.2 and 3.9.4.2 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. The bounded route covers a bare inline document-root sequence containing two distinct global references with unbounded maxima. Each reference resolves to a closed anonymous complex container with one optional unqualified string attribute and either empty content or one required local string child. Existing per-particle minima apply. The schema retains the unbounded maxima and assessment supports eight occurrences per particle, with excess reported as Unsupported. Identity-constraint pairs remain a separate compiler slice.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Identity-constraint pair adoption

Adopt the selector static context, single-field key and unique assessment, and same-root keyref resolution in sections 3.11.2 through 3.11.4 of the same Recommendation. Within the two-reference sequence, support direct or descendant single-name selectors and one built-in string field per constraint, using either an unqualified attribute or a required string child. Unprefixed selector and element-field steps use the local namespace unless prefixed explicitly. The bounded shape proves there is no deeper selector hit. Incomplete key rows are invalid. Incomplete unique and keyref rows are omitted. Match strings by their assessed lexical value under ordinal equality. Schema or selector XPath default overrides, other paths, instance type overrides on selected fields and multi-field or cross-owner constraint scopes remain outside this slice.

## Verification

Both unchanged catalogs compile through both public facades. The original idH021 and idK010 instances both assess Valid. The frozen replay has 48 matches, 26 assembly refusals and five compile refusals across 79 cases. Only the two target outcomes changed. All 11 permanent controls pass, including duplicate values, missing fields, unresolved references, distinct string spellings, original local XPath namespace handling, explicit selector prefixes, and the eighth and ninth occurrences.

[Frozen replay and binary hashes](IDENTITY-PAIR-RC-REPLAY.json)
