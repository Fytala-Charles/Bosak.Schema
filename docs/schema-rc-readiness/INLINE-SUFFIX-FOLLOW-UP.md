# Inline suffix review and next candidate

The local source and test inputs and replay DLL match the `open009`
qualification receipt. The source review checked suffix routing, source
default precedence, per-member counts and the boundary where wildcard
assessment starts. The 36 focused package tests passed, including the
original orders and SKU consumer controls. The review found no blocking
regression in the exercised scope.
[Package qualification](OPEN009-QUALIFICATION.json)

Both facades agreed on 14 compile observations across the direct and catalog
routes. Overlapping wildcards, a repeated member on the sequence route, an
`all` member with maximum three, an optional `all` group and a strict
`all` default stayed Unsupported. A malformed `open001` ID was Invalid.
[Review request](INLINE-SUFFIX-REVIEW-REQUEST.json) ·
[Review replay](INLINE-SUFFIX-REVIEW-REPLAY.json)

## Remaining cases

The broader replay has 25 Unsupported observations. Both facades agreed on
38 follow-up observations. The original inputs used in the follow-up match
the fixture manifest. The modified schemas below are diagnostic controls.
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT) ·
[Follow-up request](NEXT-OPEN-CONTENT-REQUEST.json) ·
[Follow-up replay](NEXT-OPEN-CONTENT-REPLAY.json)

| Priority | Candidate | Evidence |
| --- | --- | --- |
| 1 | `open006` | Both originals are Unsupported. Moving the original lax wildcard to explicit interleave matches both original instance outcomes through both routes. Removing the default closes the type and rejects both instances. Omitted mode also remains Unsupported. |
| 2 | `open016` | Removing the default still exposes the attribute type guard. Explicitly typing the attribute as string makes the catalog variant match both original instances. The direct route also needs the default removed before that variant compiles. |
| 3 | `assert012` | Removing the assertion exposes the implicit attribute type guard. Substituting a castability expression still hits the empty-owner attributes and assertions guard. The original divide-by-zero result requires separate qualification. |
| 4 | `cta0013`, `cta0015` and remaining alternatives | The frozen replay still refuses these schemas. Their referenced particles, inherited attributes and type tables need independent isolation. |

Qualify `open006` by projecting the source document's lax interleave onto
the existing bounded inline sequence route. Exercise explicit precedence,
an omitted mode, wildcard children before and between declared particles,
and namespace rejection. Replay the unchanged pair through both routes and
compare all frozen reports. The orders and SKU controls passed and supplied
no observed consumer blocker that would change this order.
