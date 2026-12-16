# Broader-sample review and s3_4_1ii04 preflight

The exact local package `Bosak.Schema.0.56.0-beta.11.24.nupkg` at Schema commit
`a4984d8952590807ada17d9e80580ce1ad331eb9` reproduced the 35-case broader report byte-for-byte.
Both facades match 24 expected outcomes. The remaining 11
observations are Unsupported across nine schemas.

| Priority | Fixtures | Remaining work |
| --- | --- | --- |
| 1 | s3_4_1ii04 | Exact QName exclusion on a named empty lax interleave owner. The nested owner and lax lookup already assess the controls. |
| 2 | s3_4_1ii02, vc008 pair | Separate catalog preprocessing contracts for omitted default-open-content mode and empty availability predicates. |
| 3 | open024, wild074 pair | Suffix restriction from skip to lax, and default skip interleave with defined-sibling exclusions and substitution. |
| 4 | s3_12v07, s3_12v01, s3_12v09 | Typed numeric selector comparisons, mixed-base simple-content branch types, and repeated mixed address alternatives. |
| 5 | d4_3_15ii12 | Recursive repeated owners, inherited assertions and descendant context. |

The ranking favors controls whose surrounding structure already
assesses through the current package. It does not change any original
expectation. The leading case is a single explicit `notQName` exclusion
on an otherwise empty named lax interleave type referenced by a required
local child.

## Leading fixture replay

Both assessment facades agreed on 28 observations across direct and
closed-catalog compilation. The original schema and instance matched
the pinned SHA-256 and Git blob SHA-1 digests.

| Control | Result |
| --- | --- |
| Original exclusion, and the same exclusion with an absolute namespace URI | Unsupported at the schema attribute guard |
| Direct validation root using the named type with the exclusion present | Same compile refusal |
| Exclusion removed, original referenced owner | Empty, same-namespace undeclared and foreign undeclared content are Valid |
| Exclusion removed, known global integer | Valid integer passes and malformed integer is Invalid |
| Open content removed | Empty owner passes and the original extra child is Invalid |
| Exclusion retained with a matching declared global element | Still stops at the schema attribute guard |

The controls isolate the explicit QName exclusion from the original
relative namespace and nested type reference. The next slice can bind
the original expanded name on the qualified lax interleave plan and
apply exclusion before global lookup. Keep a same-local-name child in
a different namespace as a positive control, and test that a known
global declaration cannot bypass the exclusion.

[Request](S3-4-1II04-OPEN-QNAME-PREFLIGHT-REQUEST.json) and [Replay](S3-4-1II04-OPEN-QNAME-PREFLIGHT-REPLAY.json)

- Package SHA-256 `3e928e5146c0fe445a06378091a9a3bac50f4145ae52f0a8fa1954e4139cec3e`
- Frozen broader report SHA-256 `7b6b4020bf5fd08ebe56f261a62dc08895e88c60298586524ee549f627d0139f`
- Request SHA-256 `7f04342b5fee8a2d2fd4999878414f3f1ae4ff7dbd4f253b7208b93de4d4a02b`
- Replay SHA-256 `921691e581b8a6f5e472f0cbe3f7e186e63f0cdae62a57734c9c11a5f2e09958`
