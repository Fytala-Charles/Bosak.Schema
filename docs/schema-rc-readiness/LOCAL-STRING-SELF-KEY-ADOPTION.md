# Local string self-key in idL026

## Implementation adoption

Use sections 3.9.4.2, 3.11.2 through 3.11.4 and 3.11.6 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. The bounded no-namespace route admits one root key over a bare sequence containing one unbounded global reference to a non-nillable built-in string declaration. The selector is a local descendant name step and the field is the selected string element itself. The existing sequence assessment limit applies while the schema retains the unbounded maximum.

Complete string values compare ordinally, with significant whitespace preserved. Duplicate values are Invalid. QName namespace overrides, instance type overrides on key fields and typed anyType owners remain outside this slice.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Verification

The unchanged idL026 catalog now assembles and compiles, and its original instance assesses Valid through both facades. The frozen gap-focused replay reaches 54 matches, 23 assembly refusals and two compile refusals. Only idL026 changes outcome. All 748 earlier outcomes are preserved, with 747 matches and one Unsupported. Five new controls cover distinct values, duplicates, empty strings, significant whitespace and distinct string spellings. idF012 remains Unsupported. [Exact source replay](LOCAL-STRING-SELF-KEY-RC-REPLAY.json)
