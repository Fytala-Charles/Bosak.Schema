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

Next admit one direct integer simple-type redefine whose self-base binds to the original included enumeration as an anonymous type. Preserve the relative namespace and inherited facets. Verify the unchanged negative fixture, a positive boundary control and an illegal widening control before considering the chained redefine in stZ034. [XSD 1.1 Structures Recommendation, §4.2.4](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
