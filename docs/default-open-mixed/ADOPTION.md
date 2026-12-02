# Schema default suffix on a mixed root

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 3.4.2.3.3 clauses 1–3 and 5.2 govern mixed content and default selection. Sections 3.4.4.2 and 3.4.4.3 govern mixed-text and suffix validation. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice adds mixed content to the existing sole inline root scope for a schema default suffix and a bare empty sequence. It preserves the mixed root string value and applies the existing wildcard checks and scalar budget. Named, derived, nonempty and multiple-owner inheritance remain outside this slice.

## Next frozen case

The unchanged open007 pair still stops at compilation. Removing interleave leaves a refusal both with the original implicit anyType particles and with explicit string particles. Lowering the first particle's minimum from five to one lets both closed diagnostic schemas compile. Both then reject the unchanged instances. This isolates an independent occurrence-counting restriction. The next slice should support bounded repeated required particles before adding interleave validation. [Diagnostic replay](NEXT-CASE-DIAGNOSTIC.json)

## Verification

All 31,887 Release tests passed (2,331 internal and 29,556 public). Both facades accept the original open013 input, expose the mixed root text and round-trip the original XML. Both reject an authored wrong-namespace variant. Exactly one of 756 frozen and beta-scope replay observations changed. [Replay summary](REPLAY-SUMMARY.json)
