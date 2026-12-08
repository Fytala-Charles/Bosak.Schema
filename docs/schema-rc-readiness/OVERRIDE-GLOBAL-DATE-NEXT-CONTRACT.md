# Global date element replacement in over004

The unchanged over004 pair stops at the catalog guard for named type replacements. Removing the date pattern while retaining the directive reaches the same guard. Both facades agree across 34 observations over the original pair and 15 controls, with zero harness errors. [Inputs](OVERRIDE-GLOBAL-DATE-PROBE-REQUEST.json) [Outcomes and binary hashes](OVERRIDE-GLOBAL-DATE-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Include the original target with the unbounded global reference | Both original instances validate using the original xs:date declaration. |
| Materialize the replacement and retain the unbounded global reference | The original timezone-free instance validates and the original UTC instance is invalid. Two timezone-free dates validate. A timezone on the second date, a missing required occurrence and an impossible calendar date are invalid. |
| Materialized replacement with a single global reference | Both original outcomes match. |
| Unbounded local particle using the same named date type | Both original outcomes match. |
| Assess the replacement as a validation root | A timezone-free date validates and a zoned date is invalid. |

Next admit one direct global element replacement referencing an existing named type through the closed same-namespace override path. Preserve the replacement's QName bindings and reuse the existing global reference validation. Verify both original instances and the later-occurrence controls through both facades.

## Implementation adoption

The implementation adopts replacement by declaration kind and name from §4.2.5 and Appendix F.2 of the immutable [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/). It covers one direct replacement of an existing global element with a name and a type reference in the same schema namespace. The existing declaration, reference, datatype and assessment limits apply. Inline content and additional replacement attributes remain outside this slice.

Both public facades now match the unchanged over004 pair through the direct override. Six additional cases verify repeated values, a timezone on the second value, missing required content, an impossible calendar date, and direct assessment of both timezone-free and zoned values. The frozen replay improves from 34 to 36 matches in 79 cases. Four other override cases retain their outcomes and receive updated diagnostics. [Frozen replay delta](OVERRIDE-GLOBAL-DATE-RC-REPLAY.json)
