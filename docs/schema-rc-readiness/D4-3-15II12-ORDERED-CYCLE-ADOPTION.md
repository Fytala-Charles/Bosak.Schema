# Ordered recursive particles sharing a named target

Recorded before implementation on 14 December 2026 at Schema commit `c1bc3943`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.2 and 3.4.4.2 govern type resolution and local validity. Sections 3.8.4 and 3.9.4.2 govern ordered groups and particle assessment.

The existing bounded two-type cycle admits up to three distinct optional local particles on the entry type, each using the same second named type. The second type retains one optional back edge. The original declaration and maximum are retained independently for each particle. The sequence preserves order across omitted, finite and unbounded particles. The existing sixteen-element traversal budget applies across all branches. The original fixture's distinct derived targets and assertions remain outside this checkpoint.

## Replay results

Both facades match all 14 ordered cycle observations across direct and catalog compilation. Skipping leading optional particles is valid. Wrong order and finite occurrence overflow are Invalid, including wrong order after following the back edge. Mixed particles share the same traversal allowance, so sixteen elements assess and seventeen return Unsupported. Two native checks preserve three separate declarations and the common governing target type.

The original fixture still stops at the occurrence guard. The broader sample remains at 27 of 35 matches.

[Replay request](D4-3-15II12-ORDERED-CYCLE-REQUEST.json) and [replay results](D4-3-15II12-ORDERED-CYCLE-REPLAY.json).

## Next checkpoint

Qualify an assertion-free recursive sequence with distinct named targets and distinct original back edges. Verify that each path selects its own governing type and returns to the shared entry sequence without changing the order or traversal budget.

## Qualification

The Release build completed with zero warnings and errors. All 33,518 source tests and all 31,102 consumer tests against the exact local 0.56.0-beta.11.40 package passed. The source and package public inventories match and retain all 31,097 prior names. All thirteen regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-ORDERED-CYCLE-QUALIFICATION.json)
