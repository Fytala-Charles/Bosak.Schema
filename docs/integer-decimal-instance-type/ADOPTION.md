# Integer xsi:type on decimal declarations

Adopted 2 December 2026 from the immutable W3C XSD 1.1 Recommendations of 5 April 2012. Datatypes section 3.4.13 defines integer as a restriction of decimal (SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`). Structures sections 3.3.4.2 and 3.3.4.3 define instance-type substitutability, blocking, and comparison with the declaration's fixed value (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). [Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#integer) ? [Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice admits an integer-family override of built-in decimal where the canonical type graph establishes derivation. It retains integer lexical rules, bounds, and typed values and compares supplied integer content with fixed decimal values exactly. Existing blocking and unsupported augmentation rules still apply.

## Verification

All 31,840 Release source tests passed (2,331 internal and 29,509 public). Seven new public cases cover root and local selections, integer lexical rules and bounds, blocking, and exact fixed-value comparison. XT-029, XT-047, and DI-151 retain their original inputs and now expect admission. Internal tests verify declaration identity and original-node provenance for built-in and named requests and retain an unsupported request control using xs:NOTATION. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
