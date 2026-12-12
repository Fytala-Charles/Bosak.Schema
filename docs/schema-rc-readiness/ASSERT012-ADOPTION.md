# Bounded empty-owner attribute assertion adoption

Recorded before implementation on 12 December 2026 against Schema main
`89ada6988ed4a34bd1335900d9218a8f22d8a979` and the qualified local
`open016` checkpoint. [Baseline qualification](OPEN016-QUALIFICATION.json)

The immutable sources are the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`
(§3.2.2, §3.4.4 and §3.13.4), and the [14 December 2010 XPath 2.0 Functions and Operators Recommendation](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/)
(§6.2.4, §6.3 and §17).

The bounded owner is a sole non-nillable inline root with a bare empty
sequence and exactly two unqualified local attributes. Both are implicit
and unconstrained, with one required and one optional. They retain their
original declarations and native `xs:anySimpleType` and `xs:untypedAtomic`
representation. The owner may have one assertion of the form
`N div prefix:integer(@required) > T`. Both literals are positive integers
of at most six digits. The expression accepts ASCII identifiers for the
constructor prefix and attribute reference. The prefix must resolve to the XML
Schema namespace in the source assertion context. The required attribute
is validated before the assertion uses its lexical value.

The existing integer parser and digit budget apply to the cast. With a
positive divisor, compare `N` with `T * divisor` to avoid rounding. A
negative divisor yields false for the positive threshold. Zero, an
invalid lexical cast, and a false comparison are Invalid. A digit capacity
refusal stays Unsupported. This profile admits only the stated expression
shape. [Preflight and pinned fixtures](ASSERT012-PREFLIGHT.md)

## Local verification

The implicit attributes passed standalone controls with the assertion
removed on both compilation routes. With the assertion present, the
unchanged `assert012` instance compiles and returns Invalid through both
facades and both routes. The original schema accepts a cast yielding one
and rejects the equality boundary, a negative divisor, zero, a malformed
integer, a missing required attribute and a child element. The focused
suite also covers a rebound constructor prefix and an Unsupported lexical
capacity refusal.

The exact-package replay moved the broader sample from 14 to 15 matches
out of 35. Only the original `assert012` case changed. The earlier and
gap-focused replays retained identical results at 747 of 748 and 79 of 79,
respectively. [Candidate replay](ASSERT012-CANDIDATE-REPLAY.json) ·
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT)

The Release build passed with zero warnings. All 33,373 source tests and
30,957 exact-package consumer tests passed. The first public test hosts
exited before completing. Separate serial reruns completed both suites.
The unsigned local package `0.56.0-beta.11.7` retained all 30,953 prior
consumer names and matched the source and replay Schema DLL. The nine
Core 1.86.0 dependencies and the public API matched the prior qualification.
[Qualification receipt](ASSERT012-QUALIFICATION.json)
