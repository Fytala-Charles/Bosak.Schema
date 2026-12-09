# Integer enumeration self-base in stZ032

The unchanged stZ032 fixture stops at the nonempty redefine assembly guard. Both public facades agree across 34 observations over the original instance and 16 controls, with zero harness errors. [Inputs](REDEFINE-INTEGER-ENUMERATION-PROBE-REQUEST.json) [Outcomes and exact binary hashes](REDEFINE-INTEGER-ENUMERATION-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Rewrite the fixture to an absolute namespace while retaining redefine | The same assembly guard is reached. |
| Include or empty-redefine the original enumeration | Compilation succeeds with the original relative namespace. The unchanged value 2 validates and the value 3 is invalid. The absolute-namespace include also accepts 2. |
| Materialize a standalone same-name restriction | Assembly succeeds. Compilation refuses the unresolved self-reference as a dependency cycle. |
| Bind the restriction to a separately named original base | Both relative- and absolute-namespace catalogs reject 2 and accept 1. The relative catalog also accepts the equivalent lexical form +01 and rejects 3 and decimal lexical form. |
| Widen the enumeration to contain 3 | Compilation reports Invalid for an illegal inherited integer facet restriction. |
| Use a direct xs:int enumeration instead of the original base | The boundary outcomes match, while the named original-base relationship is absent. |

Next admit one direct integer simple-type redefine whose self-base binds to the original included enumeration as an anonymous type. Preserve the relative namespace and inherited facets. Verify the unchanged negative fixture, a positive boundary control and an illegal widening control before considering the chained redefine in stZ034. [XSD 1.1 Structures Recommendation, ยง4.2.4](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

## Implementation adoption

The implementation adopts individual simple-type redefinition and anonymous original-base binding in ง4.2.4, simple-type mapping in ง3.16.2.1, and inherited facets in ง3.16.6.4 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It covers one direct same-namespace redefine of a named xs:int enumeration through another integer enumeration. The original source becomes an inline anonymous base with its original namespace and facets. Chained and chameleon redefine remain outside this slice.

Both public facades now compile the unchanged stZ032 catalog and reject its original instance. They accept 1 and +01, reject 3 and decimal lexical form, and reject a schema that widens the base enumeration. The internal proof confirms the anonymous original type in the unchanged relative namespace and its derivation from xs:int. The frozen replay improves from 43 to 44 matches in 79 cases. Two other cases retain their outcomes and receive updated assembly diagnostics. [Frozen replay delta](REDEFINE-INTEGER-ENUMERATION-RC-REPLAY.json)
