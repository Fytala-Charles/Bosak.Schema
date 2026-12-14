# Distinct named targets in an ordered recursive sequence

Recorded before implementation on 14 December 2026 at Schema commit `792e35cb`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.2 and 3.4.4.2 govern type resolution and local validity. Sections 3.8.4 and 3.9.4.2 govern ordered groups and particle assessment.

An unqualified entry type can declare up to three distinct optional local recursive particles targeting one or more named types. Each target has one optional back edge to the original entry type. Each declared type participates in that structure. Local declaration identity, governing type, order and occurrence maxima are preserved, under the existing sixteen-element assessment budget. Named derivation and assertions on the recursive targets remain outside this checkpoint.

## Replay results

Both facades match all 28 bounded observations across direct and catalog compilation and both declaration orders. A return element from a different target is Invalid, as are recursive ordering and finite occurrence violations. The cycle accepts sixteen total elements and refuses seventeen. Four native checks verify distinct governing types and declaration identity on each of the forward and return edges.

The original fixture remains Unsupported at the occurrence guard. This checkpoint preserves the broader result of 27 of 35 matches.

[Replay request](D4-3-15II12-DISTINCT-CYCLE-REQUEST.json) and [replay results](D4-3-15II12-DISTINCT-CYCLE-REPLAY.json).

## Next checkpoint

Bind the original derived targets to their named recursive bases. Preserve each base particle's declaration and assertion namespace when applying a local or inherited count to a recursive owner. Replay the original invalid instance and controls that distinguish a count in the owner subtree from matches elsewhere.

## Qualification

The Release build completed with zero warnings and errors. All 33,523 source tests and all 31,107 consumer tests against the exact local 0.56.0-beta.11.41 package passed. The source and package public inventories match and retain all 31,102 prior names. All fourteen regression replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-DISTINCT-CYCLE-QUALIFICATION.json)
