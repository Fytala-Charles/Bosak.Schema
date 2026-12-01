# XSD character-class subtraction

The bounded matcher now subtracts a nested character class from a positive or negative left-hand class. It handles nesting and composes subtraction with Unicode categories, Unicode blocks, and single-character ranges. Existing class-member, depth, and assessment-work limits apply.

The original SP-049 schema and instance are preserved. Both public facades compile the schema and classify the vowel instance as Invalid. Tests also cover positive membership, negative left-hand classes, nested subtraction, literal hyphens, malformed groups, and resource boundaries. [Specification adoption](ADOPTION.md) ? [Frozen replay](../unicode-block-patterns/REPLAY-SUMMARY.json)
