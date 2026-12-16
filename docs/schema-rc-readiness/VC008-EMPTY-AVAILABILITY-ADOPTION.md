# Empty version-availability lists

Recorded before implementation on 14 December 2026 at Schema commit `7d2a8c84`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 4.2.2 defines conditional inclusion and the quantifiers for the type and facet availability predicates.

An empty list, including XML whitespace only, retains the owner for `typeAvailable` and `facetAvailable` and excludes the owner for `typeUnavailable` and `facetUnavailable`. Existing version bounds and the empty unavailability conditions can independently exclude an owner and its descendants. Retained nonempty lists and unknown versioning conditions remain outside the bounded profile. The `vc008` attribute comparison remains a separate assessment checkpoint.

## Replay results

Both facades match all 34 isolated observations, including two retained nonempty-list refusals. Empty available lists retain their owner and empty unavailable lists exclude it, including XML whitespace-only values. Version-bound exclusion still works, and an excluded subtree can contain a condition the retained profile would refuse.

Twenty preflight observations now compile and match expected validity. Sixteen observations on the original shape and its isolated predicates now stop at the attribute assertion grammar. In the broader replay the two original instances move from catalog assembly refusal to assertion compilation refusal. The broader sample remains at 28 of 35 matches.

[Replay request](VC008-EMPTY-AVAILABILITY-REQUEST.json) and [replay results](VC008-EMPTY-AVAILABILITY-REPLAY.json).

## Next checkpoint

Qualify the original `@x > 300` comparison against the required untyped attribute. Retain the optional attribute and existing version bound. Verify the unchanged positive and negative instances, the strict boundary at 300, and the behavior of an unconvertible lexical value.

## Qualification

The Release build completed with zero warnings and errors. All 33,534 source tests and all 31,118 consumer tests against the exact local 0.56.0-beta.11.43 package passed. The source and package public inventories match and retain all 31,112 prior names. The seven unchanged regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](VC008-EMPTY-AVAILABILITY-QUALIFICATION.json)
