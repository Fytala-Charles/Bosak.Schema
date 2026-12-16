# Five remaining broader cases

On 14 December 2026 the local vc008 comparison candidate matched 30 of 35 broader cases. Both facades still refused the same five cases.

| Original | First observed obstacle | Further features in the input |
| --- | --- | --- |
| wild074 (two instances) | Catalog default wildcard rejects notQName | Named sequence, substitution group, skip interleave and ##definedSibling |
| s3_12v01 | Mixed content requires a supported sequence | Several extending alternatives and a default |
| s3_12v07 | Local type fails scalar resolution | Simple content and two integer constructor comparisons |
| s3_12v09 | Inherited integer alternative route rejects the owner | Nested unbounded items, country selection and mixed address content |

## Recommended next preflight

Start with wild074. The two instances exercise the same schema with different child ordering. The original positive uses A, zizz, b, c, d and e. The negative uses A, c, b, c and d. Preserve both unchanged.

The [probe request](WILD074-GAP-REVIEW-REQUEST.json) and [18 observations](WILD074-GAP-REVIEW-REPLAY.json) separate the original pair from authored controls. On both direct and catalog routes, removing default open content lets the control with a, b and c pass with or without the global substitution member. Retaining default interleave with skip still refuses compilation even after removing the member and replacing the sibling token with explicit names. Removing the exclusion entirely changes the catalog diagnostic to the lax suffix requirement. Direct compilation also refuses these shapes. Only catalog diagnostics are recorded for these probes.

In NativeStrictSuffix.ReadCatalogDefaultOpenContent the wildcard attribute check precedes the owner and processing checks. First isolate named-owner interleave and skip processing with a disjoint wildcard. Then qualify the sibling exclusion against local names, the referenced head and its substitution member, including order and duplicates. Record immutable adoption evidence before changing semantics. The probes establish no new wild074 admission.
