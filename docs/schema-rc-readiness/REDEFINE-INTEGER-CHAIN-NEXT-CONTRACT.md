# Chained integer enumeration redefine in stZ034

The unchanged stZ034 fixture stops during assembly because its redefine target contains another composition directive. Both public facades agree across 36 observations over the original instance and 17 controls, with zero harness errors. [Inputs](REDEFINE-INTEGER-CHAIN-PROBE-REQUEST.json) [Outcomes and exact binary hashes](REDEFINE-INTEGER-CHAIN-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Middle document as the entry point | The existing direct redefine admits 2 and 3 and rejects 1. |
| Materialize both restrictions with separately named bases | Both roots use the final enumeration. Both accept 3 and reject 2, and the original value 1 is rejected. |
| Materialize both restrictions through nested anonymous bases | Both roots use the final enumeration. The entry accepts +03 and rejects the original 1. The included root accepts 3 and rejects 2 and decimal lexical form. |
| Widen the outer restriction to 1 or the middle restriction to 4 | Schema compilation is Invalid at either level. |
| Skip the middle restriction while binding the outer enumeration of 1 | Schema compilation succeeds and the instance containing 1 validates. |

Next qualify two successive same-namespace integer-enumeration redefinitions. Bind each self-base in source order so the final named type derives from both anonymous bases. Verify that both root declarations use the final type, that each level enforces its original facet subset and that cycles remain refused. [XSD 1.1 Structures Recommendation, ยง4.2.4](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Implementation adoption

The implementation adopts individual redefinition and anonymous original-base binding in ง4.2.4 and facet inheritance in ง3.16.6.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It covers two successive same-namespace redefinitions of the same integer enumeration. The inner restriction binds to the original xs:int enumeration and the outer restriction binds to the inner type. Named references in both sources resolve to the final type. Longer chains, cycles, chameleon composition and additional composition paths are outside this slice.

Both public facades now compile the unchanged stZ034 chain and reject its original instance. They accept 3 through either root, reject 2 through the included root, reject widening at either level, and refuse a circular redefine. The internal proof verifies that both roots share the final named type and that the two anonymous bases remain distinct and in derivation order. The frozen replay improves from 44 to 45 matches in 79 cases with only stZ034 changing. [Frozen replay delta](REDEFINE-INTEGER-CHAIN-RC-REPLAY.json)
