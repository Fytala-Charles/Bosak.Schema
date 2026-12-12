# cta0015 omitted attribute type adoption

Recorded before implementation on 12 December 2026 at Schema preflight
commit `29411965`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81c9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.2.2.2 and 3.2.4 govern the implicit type and assessment of the
original attribute declaration.

This slice applies to a single optional unqualified local attribute on
each of the two finite global-reference owners isolated from cta0015. The
referenced temporal leaf keeps the original unfaceted four-member union.
An omitted attribute type uses the existing canonical xs:anySimpleType
and untypedAtomic value path. Attribute spelling, owner and absence are
preserved. Inheritable uses, alternative selection and the unbounded
reference require separate qualification.
[Preflight evidence](CTA0015-REFERENCE-INHERITANCE-PREFLIGHT.md)

## Replay results

The exact local package reproduced 104 observations. Only the 12
omitted-type observations changed. Both original instance outcomes match
with the attribute type omitted on either owner or both in the finite
schema with the alternative table removed. Internal assessment checks
verified distinct original declarations with one canonical anySimpleType,
untypedAtomic values, preserved whitespace and an absent attribute on the
second event. Both compilation routes passed these checks.

The original schema still stops at the type-alternative table. The finite
inheritance controls still stop at the attribute guard. The gap, earlier,
broader and unbounded restriction replays are byte-for-byte unchanged.

[Replay request](CTA0015-REFERENCE-INHERITANCE-PREFLIGHT-REQUEST.json) and [Replay results](CTA0015-IMPLICIT-ATTRIBUTE-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,405
source tests passed. The first package run stalled before writing a
report. The retry exercised the exact local 0.56.0-beta.11.15 package
with four test threads and passed all 30,989 tests. The test inventory
matches the source consumer suite. The public API remains at 55 types
and 663 members.

[Qualification receipt](CTA0015-IMPLICIT-ATTRIBUTE-QUALIFICATION.json)
