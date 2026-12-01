# Supplied value constraints on xs:anyType

Supported xs:anyType roots and sequence elements now retain bounded default and fixed declaration literals. Supplied text is checked against a fixed literal using ordinal equality, with element children disallowed. A default does not constrain supplied content. A nilled element with a default keeps its original typed-empty result. A fixed declaration still prevents nilling.

Four unchanged originals now compile and match their expected outcomes through both catalog facades.

| Original fixture | Assessment | Behavior exercised |
| --- | --- | --- |
| valueconstraint00401m3 | Valid | Unused anyType default declaration compiles |
| valueconstraint00402m3 | Valid | Unused anyType fixed declaration compiles |
| isDefault070 | Invalid | Supplied fixed text differs |
| isDefault071 | Valid | Supplied fixed text matches |

The frozen structural cohort now has 85 matches and 44 Unsupported. The other 744 frozen case results and all eight release-scope observations reproduced the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Original fixture replay](ORIGINAL-CATALOG-REPLAY.json)

The profile leaves default or fixed value materialization, non-self type overrides on constrained declarations, and other complex constraints outside this slice. Supplemental cases cover exact lexical whitespace, comments, processing instructions, and invalid fixed elements with children.

All 31,668 Release source tests passed (2,325 internal and 29,343 public).
