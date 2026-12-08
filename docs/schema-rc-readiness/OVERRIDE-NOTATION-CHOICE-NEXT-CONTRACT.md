# NOTATION replacements and the over015 choice

The unchanged over015 pair stops at the single-replacement assembly guard. Both facades agree across 56 observations over the original pair and 26 controls, with zero harness errors. [Inputs](OVERRIDE-NOTATION-CHOICE-PROBE-REQUEST.json) [Outcomes and exact binary hashes](OVERRIDE-NOTATION-CHOICE-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| All four replacements materialized | Assembly succeeds. Compilation refuses the unbounded choice branch. |
| Only the replacement choice materialized | The same occurrence diagnostic is reported. |
| NOTATION changes materialized while retaining the original sequence | The unbounded complex particle reaches the extended-sequence compile guard. Capping it at two lets both original instances match their expectations when the expanded enumeration is present. |
| All replacements materialized with finite or single para occurrences | Compilation reaches the scalar-only choice branch restriction on the named complex type. |
| Scalar root with the expanded NOTATION restriction | foo, bar and bez validate. baz is invalid. The original enumeration rejects bez. |
| Scalar-only choice with an unbounded string branch | Compilation refuses the unbounded occurrence before assessing either branch. |

Next qualify a finite choice containing the existing named structuredDate branch and the scalar NOTATION branch, with separate cases for each branch and for an invalid mixed sequence. Then qualify the unbounded branch within the existing assessment resource limits and revisit multi-declaration override. The current controls establish validation outcomes for NOTATION values. They do not compare notation component handles or public identifier metadata.
