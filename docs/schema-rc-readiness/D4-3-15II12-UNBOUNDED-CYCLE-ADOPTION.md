# Optional unbounded edges in a two-type named cycle

Recorded before implementation on 14 December 2026 at Schema commit `11bf6707`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.9.2 and 3.9.4.2 define unbounded particle maxima and particle assessment. Sections 3.3.2 and 3.4.4.2 govern type resolution and local validity.

The existing bounded two-type cycle also accepts the lexical maximum `unbounded` on either optional edge. The original maximum and local declaration are preserved. When the other edge has a finite maximum, its per-owner occurrence rule still applies. The implementation assesses up to sixteen elements across all branches, including the root. Beyond that capacity it returns Unsupported. The multi-particle model and assertions in the original fixture remain outside this checkpoint.

## Replay results

Both facades match all 16 isolated cycle observations across direct and catalog compilation. Repetition above two is valid on either unbounded edge, and an asymmetric control still rejects a third occurrence on its finite back edge. A wrong name is Invalid. A flat branch assesses sixteen total elements including the root and returns Unsupported at seventeen. Two native checks preserve the original unbounded maxima and local declarations.

The named-cycle preflight and both earlier cycle replays are byte-identical. The unchanged original remains Unsupported at its multi-particle occurrence guard. The broader sample stays at 27 of 35 matches.

[Replay request](D4-3-15II12-UNBOUNDED-CYCLE-REQUEST.json) and [replay results](D4-3-15II12-UNBOUNDED-CYCLE-REPLAY.json).

## Next checkpoint

Exercise a single named owner with multiple distinct ordered particles that share a recursive target. Start with an assertion-free control. Check omitted particles, ordering, declaration attribution and the same total traversal cap before reintroducing distinct extension routes from the original schema.

## Qualification

The Release build completed with zero warnings and errors. All 33,513 source tests and all 31,097 consumer tests against the exact local 0.56.0-beta.11.39 package passed. The source and package public inventories match and retain all 31,093 prior names. All twelve regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-UNBOUNDED-CYCLE-QUALIFICATION.json)
