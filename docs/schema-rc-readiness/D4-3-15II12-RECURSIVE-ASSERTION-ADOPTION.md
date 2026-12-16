# Recursive named extension assertions in d4_3_15ii12

Recorded before implementation on 14 December 2026 at Schema commit `c13b209c`. The immutable sources are the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`, and the dated [XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/) and [Functions and Operators Recommendation](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/).

XSD §§3.4.2 and 3.13.4.1 govern extension and assertion evaluation. Each assertion sees only its owner subtree. The admitted recursive model retains each original base back edge and supports an assertion-only or empty named extension. Each owner may have one inherited or local count matching a declared entry particle, with an equality threshold of one or two. Both absolute and relative forms retain their assertion default namespace. The implementation retains the existing sixteen-element traversal capacity. Other recursive models, extension content and arbitrary expressions remain outside this checkpoint.

## Replay results

Both facades agree across all 18 observations. The two unchanged original runs reach assertion evaluation and return Invalid. Removing only the extension-local count still leaves the original Invalid. Removing only the inherited count admits the original instance, isolating the inherited owner-local count as the cause of the expected failure. The positive control contains two locally valid derived children within the asserted owner. A matching child outside that owner cannot raise its count.

The original base-type links and inherited return declaration identities are verified on both routes. The broader sample gains this one match, reaching 28 of 35. The earlier and gap-focused replays remain at 747 of 748 and 79 of 79.

[Replay request](D4-3-15II12-RECURSIVE-ASSERTION-REQUEST.json) and [replay results](D4-3-15II12-RECURSIVE-ASSERTION-REPLAY.json).

## Next checkpoint

The remaining `vc008` pair stops at version-availability processing. Its original schema uses empty `vc:typeAvailable` and `vc:facetAvailable` values around an empty sequence and an attribute assertion guarded by `vc:minVersion="1.1"`. Isolate those predicates before testing assessment of the retained owner and its untyped attributes.

## Qualification

The Release build completed with zero warnings and errors. All 33,528 source tests and all 31,112 consumer tests against the exact local 0.56.0-beta.11.42 package passed. The source and package public inventories match and retain all 31,107 prior names. The replay receipt records each original and authored outcome that changed. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-RECURSIVE-ASSERTION-QUALIFICATION.json)
