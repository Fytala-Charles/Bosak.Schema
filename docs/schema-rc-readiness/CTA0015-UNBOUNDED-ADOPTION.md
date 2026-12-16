# cta0015 unbounded event reference adoption

Recorded before implementation on 13 December 2026 at Schema commit
`e16c6d48`. The immutable XSD 1.1 Structures Recommendation and its
hash are recorded in the [finite inheritance adoption](CTA0015-INHERITANCE-ADOPTION.md).
Sections 3.9.2 and 3.9.4 govern the occurrence mapping and validation
of the original particle. The same adoption governs inherited attributes
and temporal selection.

The outer owner in the qualified three-declaration temporal graph may
use a sole required global reference with an unbounded maximum. The
middle owner's reference to the alternative-bearing leaf stays a
singleton. The original maximum remains unbounded in the compiled
declaration. The existing nested assessment budget limits matching
events to 16. An otherwise valid seventeenth event returns Unsupported.
[Preflight evidence](CTA0015-UNBOUNDED-PREFLIGHT.md)

## Replay results

Both original instances now match on both compilation routes and both
assessment facades. All 36 profile observations match, including the
Unsupported refusal at 17 events against the unbounded schema. The
declared finite maximum of 17 still returns Unsupported at compilation.
The internal checks confirm the original canonical event declaration,
unbounded maximum and singleton temporal leaf reference.

The broader sample improves from 19 to 21 of 35 matches. Only the two
cta0015 cases change. The gap, earlier and unbounded named restriction
reports match byte-for-byte.

[Replay request](CTA0015-UNBOUNDED-PREFLIGHT-REQUEST.json) and [Replay results](CTA0015-UNBOUNDED-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,409
source tests and all 30,993 consumer tests against the exact local
0.56.0-beta.11.17 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](CTA0015-UNBOUNDED-QUALIFICATION.json)
