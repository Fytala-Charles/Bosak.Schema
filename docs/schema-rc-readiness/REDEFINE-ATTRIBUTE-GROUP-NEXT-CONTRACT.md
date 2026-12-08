# Attribute-group self-reference in attgC037

The unchanged attgC037 schema stops at the nonempty redefine assembly guard. Both public facades agree across 30 observations over the original instance and 14 controls, with zero harness errors. [Inputs](REDEFINE-ATTRIBUTE-GROUP-PROBE-REQUEST.json) [Outcomes and exact binary hashes](REDEFINE-ATTRIBUTE-GROUP-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Empty redefine or include of the original group | Compilation succeeds. The unchanged instance fails because the added group is absent from the effective uses. A document using only original attributes validates. |
| Owner referencing only the added group | The unchanged instance fails. A document using only the added attributes validates. |
| Materialized redefinition with the self-reference bound to the replacement | The compiler refuses a circular attribute group. |
| Bind the self-reference to a separately named copy of the original group | The unchanged instance and a document supplying all five attributes validate. A malformed integer from either group and an undeclared attribute are invalid. The included unrelated root remains available. |
| Materialize the original uses directly alongside the added group reference | The unchanged instance validates. |
| Give the added group a distinct use with the same expanded name as an original use | Compilation reports Invalid for conflicting attribute uses. |

Next bind exactly one attribute-group self-reference to the original included uses under the existing direct same-namespace redefine path. Resolve the second group in the redefining schema and preserve both groups' declaration identities. Replay the unchanged fixture and the conflicting-use and invalid-value controls. [XSD 1.1 Structures Recommendation, ยง4.2.4](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Implementation adoption

The implementation adopts the individual attribute-group redefinition and single self-reference rules in ง4.2.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It covers one direct same-namespace redefinition containing one self-reference and one reference to a group declared in the redefining document. The original included group supplies bounded direct named attribute uses with explicit types. The original use order and namespace bindings are preserved at the self-reference, and the attribute-group compiler performs its existing declaration binding and duplicate-use checks.

The direct redefine now validates the unchanged attgC037 input through both public facades. Controls validate all five effective uses and the unrelated included root, reject invalid values in either group and reject conflicting uses. The original type prefix remains bound even when the redefining schema shadows it. The internal proof confirms shared canonical declarations across two consumers of the redefined group. The frozen replay improves from 42 to 43 matches in 79 cases. Three other cases retain their outcomes and receive updated diagnostics. [Frozen replay delta](REDEFINE-ATTRIBUTE-GROUP-RC-REPLAY.json)
