# Bounded inline date restriction and assertion adoption

Recorded before implementation on 12 December 2026 against Schema main
`89ada6988ed4a34bd1335900d9218a8f22d8a979` and the qualified local
`assert012` checkpoint. [Baseline qualification](ASSERT012-QUALIFICATION.json)

The immutable sources are the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`
(§3.4.6.3, §3.9 and §3.13.4), the [14 December 2010 XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/)
(§3.10.3), and its dated [Functions and Operators Recommendation](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/)
(atomization and casting).

The scope is an inline element-only global owner in a no-target-namespace
schema, restricting a named element-only base. The base and restriction
have one required local built-in date particle with the same expanded
name and type. Each keeps its own declaration and the derived type keeps
its base relation. The restricted global may be the sole required repeated
reference of a direct inline root sequence under the existing nested
node and scalar budgets.

The optional single assertion is `. castable as prefix:date` using an
ASCII prefix bound to the XML Schema namespace in the source assertion.
After child validation, use the assertion root's string value for the
date cast. Descendant typed values and the actual governing types stay
intact. Invalid date lexical forms produce Invalid and existing date
capacity refusals remain Unsupported. The scope excludes general XPath,
other particle restrictions and other repeated-reference owners.
[Preflight and pinned fixtures](ASSERTION-CTA-FOLLOW-UP.md)

## Local verification

The restricted owner passed independently with its assertion removed.
The tests cover its attributed date value, an invalid date, an unexpected
child and a restriction that changes the base particle name. Repeated
references passed independently with the required minimum and the
16-occurrence limit. A 17th occurrence was Unsupported. The assertion
controls cover its owning element's string value, a rebound XML Schema
prefix, and refusal of a prefix bound elsewhere.

The unchanged `assert016` instance matches through both compilation routes
and both facades. The broader replay moved from 15 to 16 matches out of
35, with only `assert016` changing. The earlier and gap-focused replays
reproduced 747 of 748 and 79 of 79, respectively.
[Candidate replay](ASSERT016-CANDIDATE-REPLAY.json) ·
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT)

The Release build passed with zero warnings. All 33,379 source tests
passed. The unsigned local package `0.56.0-beta.11.8` passed 30,963
package-only consumer tests using a fresh cache, retaining all 30,957
prior names. The source, package and replay runner used the same Schema
DLL. The nine Core 1.86.0 dependencies and the public API matched the
preceding qualification. [Qualification receipt](ASSERT016-QUALIFICATION.json)
