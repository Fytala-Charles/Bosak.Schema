# Skip interleave and sibling exclusions

Recorded before implementation on 14 December 2026 on Schema base `1ce448f2b1cee9f87d4a376d944edef2f665bb55` with the [local vc008 changes](VC008-COMPARISON-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.17.2 and 3.4.2 govern default projection. Sections 3.4.4.3 and 3.4.4.4, 3.8 and 3.9 govern attribution and ordered particles. Sections 3.10.2 and 3.10.4 govern wildcard matching and sibling exclusions. Section 3.3.6 governs substitution groups.

Bound the implementation to a no-namespace named sequence of singleton string leaves and the existing skipped text leaf representation. Apply skip only when the namespace is disjoint or the sole exclusion token is `##definedSibling`. Exclude the expanded names of all particles and their eligible substitution members regardless of current position. Keep overlapping unrestricted wildcards, arbitrary exclusion lists, nested skipped content and other owner shapes outside this extension.

[Original gap review](WILD074-GAP-REVIEW.md). The fixture pin is W3C xsdtests `7bc3365c652a322f3d762021b3879eb92dae7e30`.

## Assessment evidence

The [request](WILD074-SIBLING-REQUEST.json) retains the original schema and both instances. The [vc008 baseline](WILD074-SIBLING-PREFLIGHT.json) refused all 28 observations. The [new replay](WILD074-SIBLING-REPLAY.json) matches all 28 through the scalar and node-data facades on direct and catalog routes. The positive member A fills the optional head position, and unrelated text leaves can interleave with the remaining particles. In the negative case c precedes b. Neither can fall back to the wildcard.

The [binding controls](WILD074-SIBLING-BINDING-REQUEST.json) and [results](WILD074-SIBLING-BINDING-RESULTS.json) cover 28 additional observations with renamed declarations, absent, blocked and transitive members, and omitted mode. All match. An ineligible member may match skip as an unrelated name. A transitive member shares the head's position.

The [earlier controls](WILD074-GAP-REVIEW-REQUEST.json) now yield [ten matches and eight retained refusals](WILD074-SIBLING-CONTROLS.json). Overlapping unrestricted wildcards and explicit exclusion lists remain outside the bounded profile. These samples overlap and their totals are separate.

## Remaining cases

Only the two original wild074 rows changed in the [broader replay](WILD074-SIBLING-BROADER.json), moving from 30 to 32 matches out of 35. All three remaining cases return Unsupported during compilation.

1. Start with s3_12v01. Its title sequence has a finite maximum of five. Isolate the mixed base with an attribute and no child particles, then the simple-content restrictions, then the local alternatives and default.
2. For s3_12v07, separate simple-content derivation from constructor comparisons. Include the decimal-looking attribute strings in the original instance when checking conversion errors and fallback.
3. For s3_12v09, separate repeated nested address selection from mixed content, the lax wildcard and derived sequences.

These samples do not establish an overall XSD 1.1 conformance percentage.

## Qualification

The Release build completed with zero warnings and errors. All 33,563 source tests passed, including 2,416 internal tests. The 31,147 public tests also passed against the isolated unpublished package 0.56.0-beta.11.45. Both inventories retained every prior test name. Eighteen new tests cover the explicit and projected forms, required and optional particles, order, substitutions, exported content, skipped leaves and retained refusals.

The source build, archive, consumer and replay assembly hashes agree. The assembly informational version remains Git-derived at 0.56.0-beta.11.47. The public API remains at 55 types and 663 members. All nine Core 1.86.0 payloads and both package notice files match their baselines. Ten prior regression replays are byte-identical. The original fixture hashes match the frozen manifest. [Qualification receipt](WILD074-SIBLING-QUALIFICATION.json)
