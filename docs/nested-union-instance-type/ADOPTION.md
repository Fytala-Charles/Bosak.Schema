# Union-valued xsi:type through union membership

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.4.2 applies valid substitutability and blocking to instance type overrides. Section 3.16.6.3 clause 2.2.4 permits membership through unfaceted unions. Section 3.3.5.4 describes selection and typed values. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits selection of a union member type or its recorded restriction through an unfaceted union path. The selected union supplies its own facets and member order. Assessment retains the original declaration, applies its block flags, and returns atomic or list values through the existing APIs. The existing native type and result capacity bounds apply.

## Verification

All 31,832 Release source tests passed (2,330 internal and 29,502 public). Four new cases cover restriction blocking, a selected union's enumeration, and list-valued results. The existing inner-union case now expects successful selection. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
