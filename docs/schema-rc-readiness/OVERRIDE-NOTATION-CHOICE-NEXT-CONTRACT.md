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

## Finite choice adoption

The implementation adopts single-choice branch selection and occurrence validation in §§3.8.4 and 3.9.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It covers one direct root choice with a scalar NOTATION branch or up to two occurrences of a named complex branch. The complex branch has three required anyType leaves and an optional NOTATION attribute. Each selected branch retains its original declaration. The unbounded form and multi-declaration override remain separate.

The materialized finite choice passes both original instance expectations. The scalar branch accepts bez and rejects baz. Both mixed orders, an empty required choice and a third record are invalid. The two accepted record occurrences retain distinct physical attribute owner paths, and both facades read foo and bez from the corresponding owners. The frozen replay remains at 38 matches in 79 cases with all 158 observations unchanged. [Frozen replay](OVERRIDE-NOTATION-FINITE-CHOICE-RC-REPLAY.json)

## Unbounded record branch adoption

The implementation adopts single-choice branch selection and unbounded particle validation in §§3.8.4 and 3.9.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). The existing text-only record shape now allows an unbounded occurrence on its branch. The nested scalar assessment budget permits five three-leaf records and reports Unsupported at the sixth. A finite declaration still rejects occurrences beyond its declared maximum as Invalid. Multi-declaration override remains separate.

The materialized unbounded choice passes both unchanged over015 instance expectations through both facades. Five records validate and the sixth reports Unsupported. A bad NOTATION value on the second record, mixed branches in either order and repeated scalar alternatives are invalid. The finite choice regression checks still pass. The frozen replay remains at 38 matches in 79 cases with all 158 observations unchanged. [Frozen replay](OVERRIDE-NOTATION-UNBOUNDED-CHOICE-RC-REPLAY.json)

## Multi-declaration override adoption

The implementation adopts replacement by declaration kind and name from §4.2.5 and Appendix F.2 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). The bounded direct catalog path admits two notation declarations, one NOTATION enumeration type and one root choice in a single override. It preserves replacement namespace bindings and keeps other target and entry declarations in scope. Broader override graphs and other multi-declaration shapes remain outside this slice.

Both public facades now match the unchanged over015 schema and instance pair. Direct override controls exercise the scalar branch, mixed branches, invalid later NOTATION values and the five-record assessment limit. Assembly checks verify that the two replaced notation public identifiers are retained, the entry notation and the unrelated named record remain present, and an unmatched replacement leaves the target declaration intact. The frozen replay improves from 38 to 40 matches in 79 cases with only the original over015 pair changing. [Frozen replay delta](OVERRIDE-NOTATION-CHOICE-RC-REPLAY.json)
