# Floating-point instance type and empty value constraints

The new preflight replays two original W3C instances from the RC sample. Both empty children select a named xs:float restriction with xsi:type. The fixed negative, valueConstraint01101m2, declares a local child with fixed value -1. Its selected restriction admits zero and excludes -1. The default positive, valueConstraint00501m5, references a global child with default 1.0e-2. Its selected restriction requires a narrower lexical pattern that accepts the original default. [Pinned input hashes](MANIFEST.json)

| Control | Assessment in both facades |
| --- | --- |
| Original fixed negative and default positive | Unsupported |
| Empty child with fixed -1 and no override | Unsupported |
| Supplied -1 with no override | Valid |
| Supplied -1 with the zero-only override | Invalid |
| Supplied zero with the override and fixed -1 | Invalid |
| Supplied zero under the override without fixed, or with a compatible fixed zero | Valid |
| Empty child with compatible fixed zero under the override | Unsupported |
| Supplied 1.0e-2 or 1.0E-2 with the narrower pattern | Valid |
| Supplied 1.1e-2 with the narrower pattern | Invalid |
| Supplied 1.1e-2 with the declared pattern and no override | Valid |
| Empty child with a default of 1.1e-2 and the narrower override | Unsupported |
| Supplied 1.0e-2 with that same otherwise incompatible default | Valid |
| Empty child with the constraint removed | Invalid |
| Comment-only child with the original constraint | Unsupported |

Both facades agreed on all 40 observations. Every schema assembled and compiled. Successful supplied-content assessments exported equivalent XML. Supplied controls demonstrate that the engine already selects the floating restriction and enforces its bounds or pattern. The unsupported empty route reaches the provided-content requirement before checking the constraint against the selected type. [Probe requests](FLOATING-OVERRIDE-CONSTRAINT-PROBE-REQUEST.json) [Probe results](FLOATING-OVERRIDE-CONSTRAINT-PROBE-RESULTS.json)

First retain the original schema lexical form and qualify the empty-child compatibility check for the original fixed negative. Under XSD 1.1 Structures sections 3.3.4.3 and 3.3.6.2, the selected type must accept that lexical form and map it to the recorded value. An incompatible fixed or default value should fail during assessment, while a compatible empty value still needs the schema-supplied value path. Then qualify the positive application using the original lexical form on export so the narrower pattern also passes on reassessment. Keep original declaration and governing type identities in both slices. [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
