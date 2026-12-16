# cta0013 shared chapter budget adoption

Recorded before implementation on 13 December 2026 at Schema commit
`b53a4893`. The immutable XSD 1.1 Structures Recommendation and its
hash are recorded in the [inline alternative adoption](CTA0013-INLINE-ALTERNATIVE-ADOPTION.md).
Sections 3.9.2 and 3.9.4 govern occurrence mapping and validation.
The [inheritance adoption](CTA0013-INHERITANCE-ADOPTION.md) governs
selector context.

Either or both required global references in the qualified three-
declaration graph may retain the original unbounded maximum. The
existing finite maximum range remains available on the other reference.
When either reference is unbounded, assessment of the whole graph
shares a 16-chapter limit across every matching part. This keeps the
qualified representation within 49 element states, 16 scalar states,
depth four and 33 attribute states. An otherwise valid input with
17 chapters returns Unsupported. The original source minima still
govern missing content.
[Preflight evidence](CTA0013-UNBOUNDED-PREFLIGHT.md)

## Replay results

Both original instances now match across both compilation routes and
assessment facades. All 90 profile observations match. The exact
package preserves both original reference intervals and their canonical
declarations. The wrong selector at chapter 16 returns Invalid. The
uneven 17-chapter input reaches the shared capacity check and returns
Unsupported. The previous out-of-profile finite maxima remain excluded.

Only the two original cta0013 cases change in the broader report,
which improves from 21 to 23 of 35 matches. The gap, earlier and
cta0015 replays match byte-for-byte.

[Replay request](CTA0013-UNBOUNDED-PREFLIGHT-REQUEST.json) and [Replay results](CTA0013-UNBOUNDED-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,415
source tests and all 30,999 consumer tests against the exact local
0.56.0-beta.11.20 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](CTA0013-UNBOUNDED-QUALIFICATION.json)
