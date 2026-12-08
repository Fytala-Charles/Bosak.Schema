# Override replacement and default open content in open043

The unchanged positive and negative instances stop during assembly because the source-default ordering guard encounters xs:override. Removing the default allows assembly to finish, then compilation refuses the surviving override directive. Both public facades agree across 30 observations over the original pair and 13 diagnostic controls, with zero harness errors. [Probe inputs](OVERRIDE-OPEN-CONTENT-PROBE-REQUEST.json) [Outcomes and binary hashes](OVERRIDE-OPEN-CONTENT-PROBE-RESULTS.json)

| Control | Assessment |
| --- | --- |
| Included target with a required old child on beta | The old child validates. Empty beta is invalid. |
| Include with beta replaced by the override's empty sequence | Empty beta validates. The old child is invalid. |
| Replaced beta, with a default on the entry document only | Matching extra content under either alpha or beta is invalid. |
| Replaced beta, with a different default on the target document | Both alpha and beta accept matching target-default content. Beta rejects content from the entry default's namespace. |
| Counterfactual replacement with an explicit suffix copied from the entry default | Beta accepts the entry namespace, making the competing behaviors observable. |

The original positive fixture has empty alpha and beta. The negative fixture adds content under alpha only. Neither fixture tests whether beta has open content. The entry schema comment points toward the entry default, but §4.2.5 and Appendix F.2 place a copy of the replacement in the transformed target document. Reading that transformed tree with the schema-ancestor rule in §3.4.2.3 implies that the target default controls beta in this shape. The transformed controls exercise that interpretation through the existing include path. [Override rules](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#override) [Override transformation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#override-transformation) [Open-content mapping](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#declare-type)

Next qualify a direct same-namespace closed-catalog override of one named complex type. Preserve the target's other declarations, apply the target's default after replacement, and retain the replacement's QName bindings when copying it. Use both original instances plus the divergent wildcard-namespace and old-child controls to verify the result.
