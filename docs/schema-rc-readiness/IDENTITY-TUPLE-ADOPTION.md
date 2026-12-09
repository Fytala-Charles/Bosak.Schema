# Two-field key and forward keyref in idH019

## Implementation adoption

Use sections 3.8, 3.9.4.2, 3.11.2 through 3.11.4, and 3.11.6.1 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. The no-namespace profile admits a bare document-root sequence with one unbounded global reference. Its closed anonymous container has one unbounded local string child and one optional unqualified string attribute. The schema preserves both unbounded maxima. Assessment permits up to sixteen owner elements and sixteen string children in total, with larger inputs Unsupported.

A same-root key and keyref may appear in either order. The keyref must resolve to that key and select the same owner name and ordered fields. The admitted tuple is one string child followed by one string attribute. Exactly one child and a present attribute qualify each selected key row. Duplicate tuples, missing fields and multiple field matches are Invalid. Identical bound keyref rows necessarily match the completed key table. Different selectors or ordered fields, other tuple types and instance type overrides on selected fields remain outside this slice.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Verification

The unchanged idH019 catalog compiles through both native facades and its original instance assesses Valid. The frozen replay now has 49 matches, 26 assembly refusals and four compile refusals across 79 cases. Only idH019 changes outcome. Eight permanent controls exercise forward name binding, tuple equality with significant string whitespace, duplicate and incomplete tuples, multiple field matches, and the sixteenth and seventeenth owner occurrences.

[Frozen replay and binary hashes](IDENTITY-TUPLE-RC-REPLAY.json)
