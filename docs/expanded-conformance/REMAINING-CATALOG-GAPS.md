# Remaining conformance gaps after catalog replay

Replayed the frozen W3C cohorts on Bosak.Schema source commit 5932ab78 and corpus revision 7bc3365c652a322f3d762021b3879eb92dae7e30. The root-only runner covered 748 distinct case IDs. Each of its 14 refusals was then replayed through both native facades using the original root and all retained dependencies. Source hashes were verified before replay and the recovered schema bytes were additionally checked against their Git blob IDs. [Replay inventory](REMAINING-CATALOG-GAPS.json) [Dependency recovery](../catalog-dependency-recovery/RECOVERY.json)

| Frozen cohort | Cases | Root-only matches | Matches after catalog replay | Remaining Unsupported |
| --- | ---: | ---: | ---: | ---: |
| Pilot | 21 | 21 | 21 | 0 |
| Expanded 1 | 68 | 59 | 66 | 2 |
| Expanded 2 | 61 | 57 | 60 | 1 |
| Datatype | 598 | 597 | 597 | 1 |
| Total | 748 | 734 | 744 | 4 |

Both facades agreed on all 28 catalog observations. All 14 catalogs assembled. Ten reached the catalog's expected instance outcome, including wild011, wild012, vc004, open205, schE4, ctE018 and ctE019. All valid catalog assessments preserved equivalent XML on export. There were zero mismatches or harness errors in this combined replay.

| Remaining case | Compile diagnostic | Catalog evidence |
| --- | --- | --- |
| name00504m1 positive | Unexpected schema child structure | No external composition. Separate implicit-anyType globals carry self-selecting keys. |
| name00504m3 positive | Unexpected schema child structure | No external composition. Separate implicit-anyType globals carry self-selecting unique constraints. |
| isDefault076.v | Complex value constraints are outside the provided-content profile | No external composition. The fixed root has a mixed type with an optional sequence. |
| anyURI_a002_1337.v | Notation public identifier is outside the XML repertoire | The referenced path is absent at the pinned revision. The unchanged native diagnostic agrees with the earlier catalog review. |

The next preflight should target the name00504m pair. Both original instances use the separate root element. Retain the identity constraints on their declaring globals and add controls that directly assess each owner, so support for the original instances does not silently drop constraints. Keep anyURI_a002 in the inventory under the existing upstream expectation review. [Earlier notation review](../catalog-dependency-recovery/CURRENT-GAP-REVIEW.md)
