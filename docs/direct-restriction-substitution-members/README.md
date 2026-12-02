# Direct restriction substitution members

The native profile now admits a direct substitution member whose supported atomic type immediately restricts the head's atomic type. The member's own type and declaration govern assessment. The same reference-matching rules apply in bounded sequence, choice and all groups.

A head that blocks restriction excludes directly restricted members during particle matching but permits members with the head's exact type. An independently assessed member continues to use its own declaration and value facets. Source tests verify actual member type and declaration identity, and confirm the distinction between head and member facets.

The focused catalog replay matches 48 observations across both facades and all three supported compositors. All 748 frozen case rows and eight release-scope observations reproduced the previous candidate. The frozen structural cohort stays at 89 matches and 40 Unsupported. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Catalog replay](CATALOG-REPLAY.json)

The profile keeps its previous compositor, nesting and occurrence limits. Compound and complex member derivation, intervening restriction steps, and affiliation chains remain outside this slice.

All 31,724 Release source tests passed (2,330 internal and 29,394 public).
