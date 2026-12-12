# Attribute assertion review and remaining conformance priorities

The source and test inputs, package DLL and replay DLL match the local
`assert012` qualification. The review checked required-attribute binding,
constructor namespace resolution, integer capacity, zero and negative
divisors, and the exact comparison boundary. The 15 focused package tests
passed, including the orders and SKU consumer controls.
[Qualification](ASSERT012-QUALIFICATION.json)

Both facades agreed on all 76 follow-up observations. The `assert012`
subset includes 18 observations across both compilation routes. The
original zero-divisor case is Invalid, the positive control passes and the
equality boundary, negative divisor and malformed cast are Invalid.
An unbound prefix, an optional operand or a seven-digit literal leaves
compilation Unsupported. Excessive cast input returns Unsupported during
assessment. The review found no blocking regression in the exercised scope.
[Replay request](ASSERTION-CTA-FOLLOW-UP-REQUEST.json) ·
[Replay results](ASSERTION-CTA-FOLLOW-UP-REPLAY.json)

## Priorities

The frozen broader sample has 15 matches and 20 Unsupported observations.
The source documents and instances replayed as originals match the
manifest's Git blob and SHA-256 identities. Edited schemas and authored
instances are isolation controls.
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT)

| Priority | Candidate | Evidence and next isolation |
| --- | --- | --- |
| 1 | `assert016` | Removing the assertion or reducing the outer reference to a singleton leaves the restricted owner Unsupported. The restricted root alone also fails with and without the assertion. Replacing it with an unrestricted named date owner exposes the repeated-reference guard. The unrestricted singleton reference passes, and the standalone date-member control distinguishes valid and invalid dates. |
| 2 | `assert005` | Removing both assertions leaves the first refusal unchanged. Reducing the outer repetition and explicitly typing both attributes still fails. Isolate the repeated inner group before qualifying descendant counts and preceding-axis behavior. |
| 3 | `cta0015`, `cta0013` | Removing the table from `cta0015` exposes an attribute guard that remains with explicit string types. Removing `cta0013`'s inline table exposes the reference occurrence guard. Explicit string attributes alone leave the original table refusal in place. Start with separate inheritance and reference controls. |
| 4 | `s3_12v07` | Removing the alternatives leaves local type resolution Unsupported. Explicit string attributes expose a separate restriction-base attribute guard. The original constructor and selection rules need a distinct preflight. |
| Deferred | Other unmatched assertion and type-alternative groups | Keep `d4_3_15ii12`, `d4_3_15v10`, `vc008`, `s3_12v09`, `wild082` and `s3_12v01` in the frozen sample. Their first refusals do not establish which isolated change would admit an original. |

Start `assert016` with the restricted date owner in isolation. Qualify
matching and nonmatching dates and compare the attributed date value with
the unrestricted control. Then qualify the bounded repeated reference and
the assertion's context node independently before replaying the unchanged
fixture. The passing orders and SKU controls supplied no observed consumer
blocker that would change this order.
