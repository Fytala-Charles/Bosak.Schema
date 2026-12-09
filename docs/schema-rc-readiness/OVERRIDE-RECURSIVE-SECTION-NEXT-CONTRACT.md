# Recursive global section replacement in over006

The unchanged over006 pair stops at the global element override guard. Both facades agree across 38 observations over the original pair and 17 controls, with zero harness errors. [Inputs](OVERRIDE-RECURSIVE-SECTION-PROBE-REQUEST.json) [Outcomes and exact binary hashes](OVERRIDE-RECURSIVE-SECTION-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Include the original target or materialize the replacement | Assembly succeeds. Compilation refuses the recursive global element graph. |
| Remove the decimal attribute or set the self-reference maximum to one | The same recursive graph guard stops compilation. |
| Materialized leaf with required decimal nr | Valid decimal content validates. A missing or malformed decimal and missing required head content are invalid. |
| Materialized one-level local section with the root and child decimal requirements retained | Both original outcomes match. Missing or malformed decimal values at a child and a missing root decimal are invalid. |
| Remove both decimal requirements from the one-level local control | The original negative instance validates. |
| Retain direct override with only the nonrecursive inline leaf replacement | The override still stops at assembly because its replacement uses inline content. |

The nonrecursive control demonstrates the attribute and sequence behavior without establishing recursive declaration identity. Next qualify a bounded optional self-reference on a global section without override, preserving the same declaration and type at every depth. Exercise termination, a missing or malformed decimal at a later level and resource-cap refusal before admitting the inline replacement through direct override.

## Implementation adoption

The implementation adopts recursive element assessment and governing declaration identity in §§3.3.4–3.3.5, particle validation in §3.9.4 and override replacement in §4.2.5 and Appendix F.2 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). The bounded profile admits one global element whose required string child is followed by an optional unbounded self-reference and which has one required decimal attribute. Assessment allows up to three section levels and sixteen section owners. Larger instances report Unsupported. The same governing declaration and type are used at each depth.

The materialized and direct override routes now match the unchanged over006 instances through both public facades. Controls exercise a terminating leaf, three accepted section levels, a fourth level refused, sixteen accepted owners, a seventeenth owner refused, and missing or malformed decimal values at a later occurrence. The internal proof verifies shared section declaration, type and attribute identities across three levels. Only the original over006 pair changes in the frozen replay, which improves from 36 to 38 matches in 79 cases. [Frozen replay delta](OVERRIDE-RECURSIVE-SECTION-RC-REPLAY.json)
