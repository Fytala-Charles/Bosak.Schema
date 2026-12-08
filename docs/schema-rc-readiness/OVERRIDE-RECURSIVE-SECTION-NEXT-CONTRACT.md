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
