# List xsi:type selection through union membership

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.4.2 applies valid substitutability and blocking to instance type overrides. Section 3.16.6.3 clause 2.2.4 permits membership through unfaceted unions. Section 3.3.5.4 describes the validated type and typed values. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits supported list selections through unfaceted union membership, including a recorded list restriction. Assessment uses the selected type's facets and exposes ordered typed items through the existing list readers. Existing blocking and result atom limits apply. Selection of another union through membership remains outside this slice.

## Verification

All 31,828 Release source tests passed (2,330 internal and 29,498 public). The union override theory was renamed to reflect its expanded scope. It adds five cases and now expects successful selection for the existing singleton list input. Both public facades verify empty lists, ordered items, selected length facets and restriction blocking. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
