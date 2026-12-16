# Source-default lax interleave on the original s3_4_1ii02

Recorded before implementation on 13 December 2026 at Schema commit `3b3b8ae1`. The immutable source is the [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.

Sections 3.17.2 and 3.4.2 define the document default, the effective wildcard and the empty-content condition. Sections 3.4.4.3 and 3.4.4.4 govern interleave and attribution. An omitted mode means interleave. An omitted or false `appliesToEmpty` leaves the bare named empty type closed. The outer nonempty sequence inherits the lax wildcard unless it declares explicit open content.

This slice covers the qualified singleton inline sequence and its referenced bare named empty type within one source document. The paired-owner route covers false and zero `appliesToEmpty`, including the omitted value. Applying the same default to the bare empty owner remains outside this profile.

[Original fixture provenance](S3-4-1II02-DEFAULT-OPEN-PREFLIGHT.md)

## Replay results

Both facades agree across 46 observations. The two unchanged original runs return Invalid. The other 34 observations with false or omitted `appliesToEmpty` match their expected validity. Ten positive-flag observations retain the Unsupported classification. Both native checks retain the original local declaration and named empty type while assigning a later same-name child to the lax wildcard.

The preflight replay changes only the 34 original and false-default observations that previously returned Unsupported. The prior disjoint and overlap replays change only their two original-default observations each. The broader sample gains exactly one match, reaching 26 of 35. Gap, earlier and QName replay reports remain byte-identical.

[Replay request](S3-4-1II02-DEFAULT-INTERLEAVE-REQUEST.json) and [replay results](S3-4-1II02-DEFAULT-INTERLEAVE-REPLAY.json).

## Next checkpoint

The frozen `open024` fixture defines a named base with skip suffix open content and an unbounded leading `a` particle followed by optional `b` and `c` particles. The derived type keeps one required `a` and strengthens the same wildcard to lax. Isolate base sequence admission, particle narrowing and wildcard strength separately before testing the unchanged instance through both routes.

## Qualification

The Release build completed with zero warnings and errors. All 33,444 source tests and all 31,028 consumer tests against the exact local 0.56.0-beta.11.28 package passed. The source and package public inventories match and retain all 31,022 previous test names. The public API stays at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](S3-4-1II02-DEFAULT-INTERLEAVE-QUALIFICATION.json)
