# Descendant count scope on a finite nested owner

Recorded before implementation on 14 December 2026 at Schema commit `ab1c26e5`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 3.13.4.1 defines the assertion data model and its owner-local subtree. The [XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/) defines path evaluation in §3.2.

The existing bounded descendant count may also govern an inline local element in a sequence. Each assertion observes the descendants of that element, including when the path begins with `//`. Matching elements outside the owner, including preceding siblings and descendants of a sibling owner, cannot contribute. The count grammar and finite branch constraints follow the [root-owner adoption](D4-3-15II12-DESCENDANT-COUNT-ADOPTION.md). Named derivation and recursive types remain outside this checkpoint.

## Replay results

Both facades match all 24 nested-owner observations across direct and catalog compilation. A matching element outside the owner neither satisfies an empty owner nor causes a valid owner to overcount. Two valid sibling owners assess independently. An empty owner remains Invalid with a matching descendant in either a preceding or a following sibling owner. Two matching descendants in one owner are Invalid.

The unchanged original remains Unsupported at the occurrence guard. The descendant-count and assertion preflight reports remain byte-identical. The broader sample stays at 27 of 35 matches.

[Replay request](D4-3-15II12-NESTED-OWNER-SCOPE-REQUEST.json) and [replay results](D4-3-15II12-NESTED-OWNER-SCOPE-REPLAY.json).

## Next checkpoint

Exercise a named extension that keeps its finite base sequence and introduces one descendant assertion. The preflight reaches the extension's existing parity-only assertion guard. Once the extension-local count works, replay the separate base-assertion variant to verify propagation of the original assertion and its namespace context.

## Qualification

The Release build completed with zero warnings and errors. All 33,484 source tests and all 31,068 consumer tests against the exact local 0.56.0-beta.11.34 package passed. The source and package public inventories match and retain all 31,062 prior test names. All eight frozen replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-NESTED-OWNER-SCOPE-QUALIFICATION.json)
