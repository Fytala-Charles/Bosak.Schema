# XSD anyType root scalar selection adoption

Recorded 1 December 2026 before implementation against 0a4459744bc4cc5e226df195c1e1694d6a572806 plus the working-tree block and subtraction candidate.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-elt), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, governs selection and validation in sections 3.3.4.3–4 and declaration, governing and normalized value reporting in 3.3.5. Section 3.4.7 describes the anyType ur-type.

Admit an already supported built-in atomic simple type on an explicitly or implicitly anyType global document root. The selected type governs content and atomic value while the original declaration retains authority, including nillability. An ordinary attribute or child element is invalid under the selected simple type. Namespace declarations and the existing four XSI attributes remain admitted. User-defined types, complex or compound selections, and non-root anyType selections remain outside this slice.
