# Bounded inline date simple-content adoption

Recorded before implementation on 12 December 2026 against Schema main
`89ada6988ed4a34bd1335900d9218a8f22d8a979` and the qualified local
`open006` checkpoint. [Baseline qualification](OPEN006-QUALIFICATION.json)

The immutable specification is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
This slice applies §3.2.2 (local attribute type fallback), §3.4.2
(simple-content mapping and default open content) and §3.4.4 (local validity).
It reuses the established native `xs:anySimpleType` declaration and
`xs:untypedAtomic` value projection.

The bounded profile covers a sole inline root extending built-in `xs:date`
with one local attribute. For an optional, unqualified attribute without
an explicit or inline type or a value constraint, preserve the original
declaration, with implicit `xs:anySimpleType` and the original lexical value
as `xs:untypedAtomic`. Date validation and the complex governing type continue
through the existing simple-content route. A bounded source lax suffix
default leaves this simple-content owner closed to child elements.

The [preflight](INLINE-SUFFIX-FOLLOW-UP.md) records independent controls
for default open content and implicit attribute typing.

## Local verification

The original valid and invalid instances match through both facades and
both direct and closed-catalog compilation. Independent controls remove
the default or give the attribute an explicit string type. Both variants
replay the expected outcomes. Tests check the date value and the attribute's
original whitespace, optional absence and invalid date rejection. With
`appliesToEmpty="true"`, the date still rejects a wildcard child.

Eight additional compile observations kept required implicit attributes,
implicit fixed attributes, a second implicit attribute and an implicit
attribute on a string base outside the bounded profile. Both facades agreed
on all observations.

The exact-package replay moved the broader sample from 12 to 14 matches out of
35. Only the original `open016` pair changed. The earlier and gap-focused
replays retained identical results at 747 of 748 and 79 of 79, respectively.
[Candidate replay](OPEN016-CANDIDATE-REPLAY.json) ·
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT)

The Release build passed with zero warnings. All 33,369 source tests passed.
The unsigned local package `0.56.0-beta.11.6` passed 30,953 package-consumer
tests from a fresh cache, retaining all 30,947 prior names. The same Schema
DLL ran in the source suite, restored package and replay runner. All nine
Core 1.86.0 dependencies and the public surface of 55 types and 663 reflected
member entries matched the prior qualification.
[Qualification receipt](OPEN016-QUALIFICATION.json)
