# Bounded inner-owner assertion adoption

Recorded before implementation on 12 December 2026 against Schema
`b910b05ffa9ac56866d5cab061a5a5d983f35ad3` and the qualified local
attribute and outer-reference checkpoint.
[Baseline qualification](ASSERT005-INNER-ATTRIBUTES-OUTER-QUALIFICATION.json) ·
[Assertion preflight](ASSERT005-ASSERTION-PREFLIGHT.md)

The immutable sources are the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`
(§3.13.4.1 and §3.13.6.2), the [14 December 2010 XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
(§3.2.1.1 axes and §3.2.2 predicates), and its dated
[Functions and Operators Recommendation](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/)
(`count`, effective boolean value and `not`).

On the existing qualified owner, admit at most one of each original
expression, binding the unprefixed names to the original unqualified
container and leaf declarations. The assertion default namespace must
be empty. The descendant count measures only the owning element's
validated leaf children and rejects counts above four. The order test
rejects an owning element with an `a` after an earlier `a` with no
direct `b` children. No other owner contributes to either assertion.
The evaluation uses this reduction only on the closed qualified shape.
The `b` leaves may contain text and carry namespace declarations. Their
element children and application attributes are outside the assertion
profile. The existing declaration, attribute, occurrence and
representation limits apply. Other expression forms remain separate.

## Local verification

The count-only and preceding-only suites independently exercise positive
and negative results. They also demonstrate that only the preceding
assertion rejects the original negative fixture. Cross-owner controls
verify that an empty `a` in one inner owner cannot affect a later owner.
The combined tests accept the unchanged valid fixture and reject the
unchanged invalid fixture through both compilation routes and facades.

Both facades match all 52 packaged observations, including the authored
controls cross-checked against the detached XPath run. The broader sample
moved from 16 to 18 matches out of 35. Only the original `assert005`
pair changed. Earlier and gap-focused replays are byte-identical at 747
of 748 and 79 of 79. [Packaged replay](ASSERT005-COMBINED-REPLAY.json) ·
[Replay request](ASSERT005-COMBINED-REQUEST.json)

The Release build passed with zero warnings. All 33,395 source tests and
30,979 package-only consumer tests passed. The unsigned local package
`0.56.0-beta.11.11` retained all 30,971 preceding consumer test names.
The source build, restored package and replay runner used the same
Schema DLL. The public API and all nine Core 1.86.0 dependencies match the
preceding candidate. [Qualification receipt](ASSERT005-ASSERTION-QUALIFICATION.json)
