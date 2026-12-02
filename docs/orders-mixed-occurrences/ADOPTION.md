# Orders catalog mixed-content occurrences

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Sections 3.4.4.2 and 3.9.4 describe validation of mixed content and particles. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The published 0.56.0-beta.1 package returns Unsupported on the unchanged bundled orders catalog through both facades. Isolated OrderType and PriceType validate. NoteType with its unbounded emphasis sequence exhausts the compile-time scalar budget. A diagnostic copy with a finite maximum of 15 compiles, and a maximum of 16 exceeds capacity.

The candidate preserves the declared occurrence maximum and admits up to 15 children in an extended sole scalar sequence under a mixed parent. The parent uses one of the existing 16 scalar slots. Excess supported-shape input reports Unsupported with RepresentationCapacity. Finite, nonextended schema limits continue to drive instance validity.

## Verification

All 31,845 Release tests passed (2,331 internal and 29,514 public). Five new cases cover the original orders input, mixed text with zero or 15 children, the capacity refusal at 16, and an invalid child. The original isolated price case also remains valid. The 748 frozen case rows matched the published candidate source. The two orders observations changed from Unsupported to Valid, with equivalent exported XML. The other six release-scope observations matched. [Replay summary](REPLAY-SUMMARY.json)

Drafts #129–#136 were reviewed from the base upward for relevance to orders. The catalog limit here is independent of their default attributes, namespace, assertion, type-alternative, and simple-content restriction work.
