# cta0013 inherited chapter selection adoption

Recorded before implementation on 13 December 2026 at Schema commit
`250287cf`. The immutable XSD 1.1 Structures Recommendation and its
hash are recorded in the [inline alternative adoption](CTA0013-INLINE-ALTERNATIVE-ADOPTION.md).
Sections 3.2.2.2, 3.3.4.1, 3.3.5.6 and 3.12.4 apply to the original
optional attribute uses and the inherited selector context.

The qualified finite chapter graph accepts an omitted type or explicit
xs:string on its two original optional ancestor attributes. A present
inheritable use contributes its value to descendants. A nearer
inheritable use replaces the same expanded name. A non-inheritable or
absent intervening use leaves the inherited value available. The
chapter's physical selector takes precedence over inherited context.
Inherited values create no instance attributes. The explicit xs:error
default still rejects an absent or unmatched selector.

Both original references remain bounded in this slice.
[Preflight evidence](CTA0013-REFERENCE-ALTERNATIVE-PREFLIGHT.md)

## Replay results

Both compilation routes match the 34 finite assessment observations.
The original valid and invalid instances reproduce their expected
outcomes when only the two schema reference maxima are bounded. The
internal check confirms both original attribute declarations, their
canonical anySimpleType and the inherited German branch without an
inserted chapter attribute.

The four observations of the unchanged unbounded schema still stop at
the reference occurrence guard. The gap, earlier, broader, cta0015 and
previous inline chapter replays match byte-for-byte.

[Replay request](CTA0013-INHERITANCE-REQUEST.json) and [Replay results](CTA0013-INHERITANCE-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,413
source tests and all 30,997 consumer tests against the exact local
0.56.0-beta.11.19 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](CTA0013-INHERITANCE-QUALIFICATION.json)
