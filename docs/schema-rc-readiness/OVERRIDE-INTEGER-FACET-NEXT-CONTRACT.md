# Integer simple-type replacement in over028

The unchanged over028 pair stops at the catalog guard for named complex-type replacements. Removing the facet from the override still reaches the same guard. Both facades agree across 28 observations over the original pair and 12 controls, with zero harness errors. [Probe inputs](OVERRIDE-INTEGER-FACET-PROBE-REQUEST.json) [Results and binary hashes](OVERRIDE-INTEGER-FACET-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Include the original target without replacement | Both 16 and 18 validate. |
| Include a target containing the materialized replacement | 16 and 15 validate. 17 and 18 fail the upper bound. The signed, zero-padded boundary value validates and decimal lexical form fails. |
| Materialize a replacement using a prefix shadowed by the target | Preserving the replacement binding retains the 16 and 18 outcomes. Losing the binding stops compilation. |

Next admit one named integer simple-type replacement with a single maxInclusive facet in the existing direct same-namespace override path. Reuse integer restriction compilation, preserve the replacement QName binding, and verify both unchanged original instances plus the boundary and prefix controls.

## Implementation adoption

The implementation adopts replacement by declaration kind and name from §4.2.5 and Appendix F.2 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) and inclusive upper bounds from §4.3.7 of the corresponding [Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#rf-maxInclusive). This slice admits a named restriction of built-in xs:integer with one maxInclusive facet. The existing direct same-namespace catalog and integer representation limits apply.

Both public facades now match the unchanged over028 pair through the direct override. Six additional controls cover the inclusive boundary, lexical normalization, rejection of decimal lexical form and preservation of a prefix shadowed by the target. The frozen replay improves from 32 to 34 matches in 79 cases. Six other cases retain their previous outcomes and receive the broader type-replacement diagnostic. [Frozen replay delta](OVERRIDE-INTEGER-FACET-RC-REPLAY.json)
