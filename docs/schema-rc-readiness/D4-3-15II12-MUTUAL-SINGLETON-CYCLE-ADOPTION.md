# Bounded optional singleton cycle between two named types

Recorded before implementation on 14 December 2026 at Schema commit `153338c3`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.2 and 3.4.2 govern type resolution and content mapping. Sections 3.4.4.2 and 3.9.4.2 govern element and particle assessment.

A sole unqualified global element may use one of two named types. Each type declares one optional singleton local element of the other type. Both original types and local declarations retain their identities. The admitted path accepts at most sixteen elements including the root, and deeper paths return Unsupported. Self-cycles, repeated edges, other content and assertions remain outside this checkpoint. [Cycle preflight](D4-3-15II12-NAMED-CYCLE-PREFLIGHT.md)

## Replay results

Both facades match all 28 singleton-cycle observations across direct and catalog compilation, regardless of type declaration order. The expected alternating path is Valid. Wrong or duplicate edges are Invalid. Sixteen elements assess successfully, and seventeen return Unsupported. Four native checks confirm the original declarations and governing named types across both edges. Repeated local edge occurrences and the named self-cycle retain their compile refusals.

Twenty preflight observations now compile and match expected validity. The unchanged original remains Unsupported at the occurrence guard. The broader sample stays at 27 of 35 matches.

[Replay request](D4-3-15II12-MUTUAL-SINGLETON-CYCLE-REQUEST.json) and [replay results](D4-3-15II12-MUTUAL-SINGLETON-CYCLE-REPLAY.json).

## Next checkpoint

Qualify finite repeated edges on the same pair of named types. Test two occurrences under one owner, occurrence overflow, and an independent total traversal budget on a branching instance. The singleton path limit alone does not bound total work once the cycle can branch.

## Qualification

The Release build completed with zero warnings and errors. All 33,503 source tests and all 31,087 consumer tests against the exact local 0.56.0-beta.11.37 package passed. The source and package public inventories match and retain all 31,080 prior test names. All nine frozen regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-MUTUAL-SINGLETON-CYCLE-QUALIFICATION.json)
