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

Next bind exactly one attribute-group self-reference to the original included uses under the existing direct same-namespace redefine path. Resolve the second group in the redefining schema and preserve both groups' declaration identities. Replay the unchanged fixture and the conflicting-use and invalid-value controls. [XSD 1.1 Structures Recommendation, §4.2.4](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
