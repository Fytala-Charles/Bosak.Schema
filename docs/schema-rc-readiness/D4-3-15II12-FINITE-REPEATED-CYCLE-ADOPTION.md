# Finite repeated edges in a two-type named cycle

Recorded before implementation on 14 December 2026 at Schema commit `0497c26f`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.9.2 and 3.9.4.2 define particle bounds and assessment. Sections 3.3.2 and 3.4.4.2 govern type resolution and local validity.

The existing bounded two-type cycle accepts an optional edge with a maximum of one or two on each owner. Assessment preserves the original type, declaration and occurrence bound on each edge. The existing limit of sixteen elements, including the root, applies across the complete traversal. Finite occurrence overflow is Invalid. A traversal that exceeds capacity is Unsupported. Unbounded occurrences and asserts remain outside this checkpoint.

## Replay results

Both facades match all 18 finite observations across direct and catalog compilation. Two occurrences on each edge are valid, three exceed the finite maximum, and a mismatched child is Invalid. The asymmetric control keeps different maxima on its two edges. The branching capacity controls keep path length below the existing singleton limit and vary total element count between sixteen and seventeen. They confirm that both branches consume the same traversal allowance.

Four preflight observations and the same four controls in the prior singleton replay now compile and match expected validity. Two native checks preserve the original bounds and local declarations. The original fixture remains Unsupported. The broader sample stays at 27 of 35 matches.

[Replay request](D4-3-15II12-FINITE-REPEATED-CYCLE-REQUEST.json) and [replay results](D4-3-15II12-FINITE-REPEATED-CYCLE-REPLAY.json).

## Qualification

The Release build completed with zero warnings and errors. All 33,509 source tests and all 31,093 consumer tests against the exact local 0.56.0-beta.11.38 package passed. The source and package public inventories match and retain all 31,087 prior test names. All nine frozen regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-FINITE-REPEATED-CYCLE-QUALIFICATION.json)
