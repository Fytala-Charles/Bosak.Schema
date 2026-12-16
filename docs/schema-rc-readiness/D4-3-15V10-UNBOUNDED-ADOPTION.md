# Unbounded named anyType restriction adoption

Recorded before implementation on 12 December 2026 at Schema preflight
commit `937045e3`. The immutable normative sources and hashes are recorded
in the [finite adoption](D4-3-15V10-FINITE-ADOPTION.md). This extension
applies XSD 1.1 Structures section 3.4.6.3 and section 3.9 to preserve the restriction
relationship and original particle bounds. Assertions retain the existing
section 3.13.4 profile.

The sole previously qualified local anyType particle may carry the original
unbounded maximum. The original maximum participates in derivation checks,
so a finite restriction of an unbounded base is valid and an unbounded
restriction of a finite base is invalid. The assessment profile limits
matching occurrences to 16 and retains the dynamic lax input and value
ceilings. Work above those ceilings returns Unsupported.
[Preflight evidence](D4-3-15V10-UNBOUNDED-PREFLIGHT.md)

## Replay results

The local package matched all 26 observations. The unchanged upstream
fixture passes through both compilation routes and assessment facades.
Empty and text-bearing children pass at 16 occurrences and return
Unsupported at 17. A child containing a known string payload contributes
two value states, so eight pairs pass and nine return Unsupported. An
undeclared nested payload still requires projection. The widening control
returns Invalid at compilation.

The broader sample improves from 18 to 19 of 35 matches. Only the original
fixture changes in that sample. The gap, earlier and assert005 replays are
byte-for-byte identical. The finite replay changes only the two observations
of the original unbounded input.

[Replay request](D4-3-15V10-UNBOUNDED-REQUEST.json) and [Replay results](D4-3-15V10-UNBOUNDED-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,403
source tests and all 30,987 consumer tests against the exact local
0.56.0-beta.11.13 package passed. The public API remains at 55 types and
663 members.

[Qualification receipt](D4-3-15V10-UNBOUNDED-QUALIFICATION.json)
