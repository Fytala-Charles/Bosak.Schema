# Bounded repeated required particles

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.9.1–3.9.4 define particle occurrence bounds and validation of a sequence against those bounds. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

Native local sequence particles with scalar types or anyType admit required minima up to the existing scalar occurrence limit of 16. Repeated required nested complex containers remain outside this slice. The declared maximum and existing aggregate, depth and value budgets continue to apply. Interleave, global references and the legacy decimal profile retain their existing scope.

The twelve diagnostic rows confirm that removing interleave now permits the original 5–10 bounds to compile with either implicit anyType or explicit string particles. Both original instances still fail under those closed diagnostic schemas. The unchanged open007 schema remains unsupported. The next slice is bounded interleave with declared-particle priority and wildcard matches that preserve instance node order without counting toward the declared minimum. [Diagnostic replay](DIAGNOSTIC-REPLAY.json)

## Verification

All 31,903 Release tests passed (2,331 internal and 29,572 public). Eight authored contracts check both native facades at counts four, five, ten and eleven for a declared range of five through ten. They exercise explicit strings and implicit anyType leaves. The existing nested complex-container refusal remains covered. All 756 conformance and beta-scope replay observations matched the baseline. [Replay summary](REPLAY-SUMMARY.json)
