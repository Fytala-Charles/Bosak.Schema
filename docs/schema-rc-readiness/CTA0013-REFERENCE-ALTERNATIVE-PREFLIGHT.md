# cta0013 reference and type-alternative preflight

The exact local package `Bosak.Schema.0.56.0-beta.11.17.nupkg` from Schema commit
`9c9ddbebc2622a02d65aa60611bdcb31fd0fe71a` replayed 114 observations. The scalar and node facades
agreed through direct and closed-catalog compilation. Both unchanged
instances still stop at compilation. The original schema and both
instances matched the pinned SHA-256 and Git blob SHA-1 digests.
[Pinned fixtures](BETA11-BROADER-SAMPLE-MANIFEST.json)

| Control | Result |
| --- | --- |
| Original inline chapter branches with finite references | Unsupported at the child-structure guard |
| Finite branches with the xs:error fallback removed | Same child-structure refusal |
| Finite branches with explicit ordinary string attributes | Same child-structure refusal |
| Fixed German chapter body and explicit ordinary string attributes | Finite reference paths compile and assess through both routes |
| Fixed chapter with an omitted type at doc, part or chap, tested separately | Unsupported at the attribute type QName guard |
| Fixed chapter with an explicit string and the original inheritance flag at doc or part, tested separately | Unsupported at the schema attribute guard |
| Fixed chapter with either reference unbounded, tested separately and together | Unsupported at the complex-reference occurrence guard |
| Fixed or scalar chapter, finite 4-by-4 and 5-by-4 maxima | 4-by-4 passes. 5-by-4 exceeds the expanded representation ceiling at compilation. |
| Scalar chapter, finite outer reference and unbounded inner reference | The inner occurrence reaches the expanded representation ceiling. |

The fixed German branch reproduces the two original instance outcomes
because both originals have German ancestry. The French-ancestor control
requires the French branch and distinguishes actual selection from a
fixed German result. The paired inheritance controls also distinguish a
non-inheritable intervening attribute, a nearer inheritable override and
an absent or unknown selector that reaches the explicit xs:error default.

Start with a finite referenced chapter and original inline branch types.
Keep the two complex occurrence extensions out of that slice. The finite
controls show that expanding both maxima independently can exceed the
shared scalar budget. The unbounded form needs a budget for the combined
shape.

[Request](CTA0013-REFERENCE-ALTERNATIVE-PREFLIGHT-REQUEST.json) and [Replay](CTA0013-REFERENCE-ALTERNATIVE-PREFLIGHT-REPLAY.json)

- Package SHA-256 `e1ecefc60dc60f9909e307dbf06b9afe04e0251c6a017551d17ff5760007d998`
- Request SHA-256 `cce634d9dd3d2220b62aadc44396ff52e7dd621b4f2a2442219e4df3fa747bbc`
- Replay SHA-256 `09f3e3dabe88c879f6bf2bd3c903864dd205403aff348d8c58ece0d1d1f0f307`
