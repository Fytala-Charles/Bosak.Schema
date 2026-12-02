# Schema-wide element blocking

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.2.1 maps `blockDefault` to an element's disallowed substitutions when the element omits `block`. Sections 3.3.4 and 3.16.6.3 constrain restricted instance-type selection. Section 3.3.6.3 governs substitution-group matching. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile accepts the schema-level token set and applies it to admitted element substitutions and atomic instance-type selection, including the built-in atomic override on an anyType root. An explicit element block takes precedence on admitted declaration forms, including anyType. Complex derivation and catalogs with conflicting element-bearing source defaults remain outside this slice.

## Verification

All 31,777 Release source tests passed (2,330 internal and 29,447 public). Ten new cases exercise both catalog facades. Two existing schemas retain their input and now expect Valid for a restriction default on a string element and for explicit block on anyType. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
