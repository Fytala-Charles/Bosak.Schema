# Local single-field key and unique over repeated string owners

## Implementation adoption

Use sections 3.8, 3.9.4.2, 3.11.2 through 3.11.4 and 3.11.6 of the immutable 5 April 2012 XSD 1.1 Structures Recommendation. The no-namespace route admits a bare root sequence with one unbounded global reference and one key or unique constraint. The anonymous referenced owner has an unbounded local string child, with minimum zero or one, and one or two optional unqualified string attributes. The selector is a local descendant name step and the field is a local direct child name step. Both names bind to the original declarations.

Both maxima remain unbounded in the schema. Assessment permits up to sixteen owners and sixteen string children in total, under the existing node, attribute and depth limits. A key requires exactly one field value per selected owner. Unique permits an absent value. Multiple field matches and duplicate complete string values are Invalid. String comparison preserves whitespace. XPath namespace overrides, instance type overrides on selected fields and wider constraint or content shapes remain outside this slice.

[Specification](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Verification

Both unchanged catalogs now assemble and compile through both facades. Both original invalid instances are rejected for their actual identity constraints. The frozen gap-focused replay reaches 53 matches, 24 assembly refusals and two compile refusals. Only idG008 and idF005 change outcome. All 748 earlier outcomes are preserved, with 747 matches and one Unsupported. Ten new controls cover absent key and unique fields, multiple matches, duplicates, preserved string whitespace and occurrence limits. [Exact source replay](LOCAL-IDENTITY-PATH-RC-REPLAY.json)
