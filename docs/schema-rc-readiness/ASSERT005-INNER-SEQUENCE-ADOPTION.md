# Finite singleton inner sequence adoption

Recorded before implementation on 12 December 2026 against Schema
`b910b05ffa9ac56866d5cab061a5a5d983f35ad3`.
[Baseline qualification](ASSERT016-QUALIFICATION.json) ·
[Preflight and pinned fixtures](ASSERT005-PREFLIGHT.md)

The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
This slice applies §3.4.4.4 (attribution), §3.8.4.1.1 (sequence)
and §3.9.4.2–3 (particle validity and repetition).

The bounded owner is an inline element-only type on a local member of a
direct global root sequence. Its sole content is a sequence with one
required singleton local anyType particle; explicit group bounds may
specify a minimum from zero to one and a finite maximum from one to four.
The owner's plan uses those bounds for the original element particle
without rewriting the schema or synthesizing a declaration. Each owner
counts its own children. The existing nested and text-only leaf limits
apply. Named and referenced groups, multi-member groups, and unbounded
groups remain separate, as do the implicit attributes, repeated outer
reference and assertions required by the original `assert005` pair.

## Local verification

Focused source tests exercise zero, one, four and five child occurrences,
independent counts in consecutive owners, a minimum of one, and refusal
of a group with two members. Both compilation routes exercise both
native facades.

Both facades agree on all 74 packaged isolation observations. Forty-two
observations match their expected assessment results, up from 20. The
original inner group bounds now compile on both routes with explicit string
attributes or with the attributes removed. The implicit attribute variant
now reaches the attribute type guard. The original complete fixtures and
the repeated outer-reference control remain Unsupported.
[Candidate replay](ASSERT005-INNER-SEQUENCE-REPLAY.json)

The broader, earlier and gap-focused replays are byte-identical to the
preceding candidate at 16 of 35, 747 of 748 and 79 of 79, respectively.

The Release build passed with zero warnings. All 33,381 source tests and
30,965 exact-package consumer tests passed. The unsigned local package
`0.56.0-beta.11.9` retained all 30,963 prior consumer names. The source,
restored package and replay runner used the same Schema DLL. The public
API and all nine Core 1.86.0 dependencies match the preceding candidate.
[Qualification receipt](ASSERT005-INNER-SEQUENCE-QUALIFICATION.json)
