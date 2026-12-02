# Extended sequence terminal occurrences

The native matcher can compile a supported sequence whose sole effective simple-valued element particle declares a finite maximum above 16 or an unbounded maximum. The original declaration or reference remains authoritative. Assessment checks at most 16 occurrences and returns Unsupported with a representation-capacity diagnostic before assessing occurrence 17. Surrounding static budgets use the capped size. Complex particles and multi-particle sequence shapes keep their previous limits.

All three unchanged frozen schemas now compile. Their instances return the expected Invalid result through both catalog facades.

| Original fixture | Particle | Rejected instance |
| --- | --- | --- |
| anyURI_b005_1355.i | Reference with maxOccurs 100 | URI enumeration mismatch |
| string_pattern002_1031.i | Unbounded list-valued leaf | String pattern mismatch in a list item |
| time_minInclusive006_1163.i | Unbounded time leaf | Time value outside the declared range |

The frozen datatype cohort now has 589 matches and nine Unsupported. The other 745 frozen case results and all eight release-scope observations reproduced the previous candidate. [Specification adoption](ADOPTION.md) ? [Frozen replay](REPLAY-SUMMARY.json) ? [Original fixture replay](ORIGINAL-CATALOG-REPLAY.json)

All 31,643 Release source tests passed (2,325 internal and 29,318 public). Public coverage verifies 16 successful occurrences, a capacity refusal on occurrence 17, and a missing required child through both facades.
