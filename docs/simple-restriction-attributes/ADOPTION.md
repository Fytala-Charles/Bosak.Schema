# Explicit attribute references in text simple-content restrictions

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2.2 and 3.4.2.4 define simple-content restriction and the union of explicit and inherited attribute uses. Section 3.4.6 governs validity of complex restrictions. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native text restriction slice admits explicit reference-only redeclarations of optional global attributes already used by the base. Omitted base uses remain effective. The explicit use retains the actual global declaration, and the restriction has its own governing type and atomic content. Facets or assertions combined with attribute uses, local declarations, wildcards, prohibited uses and value-constraint changes remain outside the slice.

The ctE019 inline diagnostic replaces the include with the recovered source declarations. The resulting schema validates the original instance with both the explicitly redeclared integer attribute and the inherited ID attribute. Both facades reject an invalid ID control. The next slice is bounded source projection of named global attributes and the extension and restriction links that refer to them. The original source documents and instance remain the acceptance gate.

## Verification

All 31,975 Release tests passed (2,349 internal and 29,626 public). Four new tests cover both facades and the original ctE019 instance under the inline diagnostic schema. The original attributes retain their integer and ID values, and an invalid inherited ID is rejected. The existing diagnostic for local restriction declarations is preserved. All 806 replay observations match the preceding candidate. [Replay summary](REPLAY-SUMMARY.json) [Inline controls](INLINE-CONTROLS.json)
