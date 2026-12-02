# Substitution-only schema block defaults

The native profile now accepts substitution-only or empty block defaults. The default supplies the declaration's block value when the element has no explicit block attribute. An explicit empty block clears the inherited setting. A supported local atomic declaration can also explicitly block a restricted instance type override.

Ordinary same-namespace includes must agree on their effective default before the catalog flattens the documents. The catalog checks demonstrate equivalent lexical settings, an explicit empty override on the included head, and refusal when source defaults differ. Both catalog facades reproduce the expected compile and assessment outcomes.

All 748 frozen case rows and eight release-scope observations reproduced the previous candidate. The frozen structural cohort stays at 89 matches and 40 Unsupported. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Catalog replay](CATALOG-REPLAY.json)

Restriction and extension schema defaults remain outside this slice because they also govern complex type substitutions.

All 31,715 Release source tests passed (2,329 internal and 29,386 public).
