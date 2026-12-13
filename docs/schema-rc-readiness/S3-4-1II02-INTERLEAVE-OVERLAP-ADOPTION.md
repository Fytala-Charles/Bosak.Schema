# Explicit lax interleave with an overlapping named empty child

Recorded before implementation on 13 December 2026 at Schema commit `314c32f0`. The immutable source is the [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.

Sections 3.4.4.3 and 3.4.4.4 define the interleave path test and attribution. Section 3.9.4 defines particle paths. Section 3.10.4.1 governs wildcard assessment. In the existing bounded singleton profile, the first matching expanded name consumes the required slot and is assessed against its original named empty type. Once that slot is consumed, a subsequent same-name element may be attributed to the lax wildcard. A failure during assessment of the required slot makes the instance invalid.

Admission extends only to the previously qualified inline global owner with one required local particle of the original bare named empty complex type. Existing wildcard leaf and capacity constraints apply. General overlapping particle models and schema default-open-content projection remain outside this slice.

## Replay results

Both facades match all 12 authored overlap observations across direct and catalog compilation. The identity checks observe the original local declaration and named type on the first unqualified child, and a declaration-absent wildcard state on the second. Both a text-bearing and an element-bearing first occurrence are Invalid. Namespace qualification is respected. A nested undeclared wildcard child retains the existing Unsupported classification.

Ten observations for the explicit outer interleave control change in the preflight replay. Two overlap observations in the preceding disjoint checkpoint change from Unsupported to Valid. The unchanged original is still Unsupported on both routes. The gap, earlier, broader and prior QName exclusion reports remain byte-identical.

[Replay request](S3-4-1II02-INTERLEAVE-OVERLAP-REQUEST.json) and [replay results](S3-4-1II02-INTERLEAVE-OVERLAP-REPLAY.json).

## Source-default follow-up

Direct compilation currently recognizes default interleave for a two-member schema with a sole inline owner. Catalog assembly has the same two-member limit at admission, then projects each global component individually. The original source adds the bare named empty type as a third member. Both routes need to recognize that pair of owners and skip projection on the bare empty type for false or zero `appliesToEmpty`. The focused overlap run confirms the explicit shape is ready for that projection.

## Qualification

The Release build completed with zero warnings and errors. All 33,438 source tests and all 31,022 consumer tests against the exact local 0.56.0-beta.11.27 package passed. The source and package public test inventories match, including all 31,016 previous test names. The public API stays at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](S3-4-1II02-INTERLEAVE-OVERLAP-QUALIFICATION.json)
