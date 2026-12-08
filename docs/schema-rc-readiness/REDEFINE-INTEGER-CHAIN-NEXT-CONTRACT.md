# Chained integer enumeration redefine in stZ034

The unchanged stZ034 fixture stops during assembly because its redefine target contains another composition directive. Both public facades agree across 36 observations over the original instance and 17 controls, with zero harness errors. [Inputs](REDEFINE-INTEGER-CHAIN-PROBE-REQUEST.json) [Outcomes and exact binary hashes](REDEFINE-INTEGER-CHAIN-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Middle document as the entry point | The existing direct redefine admits 2 and 3 and rejects 1. |
| Materialize both restrictions with separately named bases | Both roots use the final enumeration. Both accept 3 and reject 2, and the original value 1 is rejected. |
| Materialize both restrictions through nested anonymous bases | Both roots use the final enumeration. The entry accepts +03 and rejects the original 1. The included root accepts 3 and rejects 2 and decimal lexical form. |
| Widen the outer restriction to 1 or the middle restriction to 4 | Schema compilation is Invalid at either level. |
| Skip the middle restriction while binding the outer enumeration of 1 | Schema compilation succeeds and the instance containing 1 validates. |

Next qualify two successive same-namespace integer-enumeration redefinitions. Bind each self-base in source order so the final named type derives from both anonymous bases. Verify that both root declarations use the final type, that each level enforces its original facet subset and that cycles remain refused. [XSD 1.1 Structures Recommendation, §4.2.4](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
