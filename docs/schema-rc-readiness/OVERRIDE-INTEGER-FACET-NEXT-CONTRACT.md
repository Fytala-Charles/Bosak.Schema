# Integer simple-type replacement in over028

The unchanged over028 pair stops at the catalog guard for named complex-type replacements. Removing the facet from the override still reaches the same guard. Both facades agree across 28 observations over the original pair and 12 controls, with zero harness errors. [Probe inputs](OVERRIDE-INTEGER-FACET-PROBE-REQUEST.json) [Results and binary hashes](OVERRIDE-INTEGER-FACET-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Include the original target without replacement | Both 16 and 18 validate. |
| Include a target containing the materialized replacement | 16 and 15 validate. 17 and 18 fail the upper bound. The signed, zero-padded boundary value validates and decimal lexical form fails. |
| Materialize a replacement using a prefix shadowed by the target | Preserving the replacement binding retains the 16 and 18 outcomes. Losing the binding stops compilation. |

Next admit one named integer simple-type replacement with a single maxInclusive facet in the existing direct same-namespace override path. Reuse integer restriction compilation, preserve the replacement QName binding, and verify both unchanged original instances plus the boundary and prefix controls.
