# Atomic xsi:type selection through union membership

Adopted 2 December 2026 from the immutable W3C XML Schema 1.1 Structures Recommendation of 5 April 2012 (SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`). Section 3.3.4.2 applies valid substitutability and element blocking to instance type overrides. Section 3.16.6.3 clause 2.2.4 permits a type to qualify through membership when the target and intervening unions have no facets. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile admits supported atomic selections through the same unfaceted membership paths used for substitution groups. It checks the original declaration's restriction block and assesses the instance using the selected type. Compound selections that would change the declared variety and complex derivation remain outside this slice.

## Verification

All 31,823 Release source tests passed (2,330 internal and 29,493 public). Nine new cases exercise both public facades. Six existing executions now expect successful atomic selection on their original inputs: the two integer member-order controls and four duration controls for DU-810-edge. The original duration fixture remains unchanged. All 748 frozen case rows and eight release-scope observations matched the previous candidate. [Replay summary](REPLAY-SUMMARY.json)
