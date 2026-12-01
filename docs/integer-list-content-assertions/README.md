# Bounded integer-list simple-content assertions

Supported simple-content extensions over an integer-family list can now assert a count comparison and an every-item modulo comparison. The expressions run against the already validated, ordered integer items in $value. The native validator retains the original compound value and governing declaration and type. Arithmetic uses exact integers. A modulo-by-zero predicate rejects a nonempty sequence, while a universal condition on an empty sequence is true.

The unchanged IBM assert_035_2 and assert_035_3 cases now reach their expected Valid and Invalid results through both catalog facades. The frozen structural cohort now has 87 matches and 42 Unsupported. The other 746 frozen case rows and all eight release-scope observations reproduced the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Original fixture replay](ORIGINAL-CATALOG-REPLAY.json)

The profile keeps the existing list and assertion limits and is scoped to the recorded expression forms and extension shape. Context navigation, mixed item types, application attributes on asserted extensions, and restrictions of asserted list owners remain outside this slice.

All 31,674 Release source tests passed (2,325 internal and 29,349 public).
