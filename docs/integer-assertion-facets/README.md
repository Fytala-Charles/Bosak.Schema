# Bounded integer assertion facets

Integer-family simple-type restrictions now evaluate the supported assertion grammar against the exact integer supplied in $value. The native compiler uses the existing bounded integer evaluator in value-only mode. There is no context item, and expressions depending on one are outside this finite grammar. Inherited assertions and local assertions both apply. Dynamic evaluation errors reject the value.

The original IBM assert_020_2 and assert_022_2 cases exercise exact equality and modulo with whitespace, and the latter preserves a comment in the original instance. Both unchanged cases now validate through both catalog facades. The structural cohort now has 77 matches and 52 Unsupported, and the other 746 frozen results and eight release-scope observations reproduced the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Original fixture replay](ORIGINAL-CATALOG-REPLAY.json)

The public tests exercise inherited and local assertions, exact integers above the IEEE double precision boundary, dynamic errors, and explicit refusal of a context item. General XPath and other datatype families remain outside this slice.

AI-095 keeps its original schema and instance. The valid XPath constant function true() remains outside the bounded grammar and now produces Unsupported instead of the earlier Invalid classification.

All 31,648 Release source tests passed (2,325 internal and 29,323 public).
