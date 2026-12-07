# Optional sequence on an inline mixed root

Adopts XSD 1.1 Structures sections 3.4.4.2, 3.8.4 and 3.9.4 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). A sequence particle with minimum zero and maximum one permits either no group match or one full ordered match. Mixed character data does not contribute element particles. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits a direct inline mixed global root with one optional sequence and two distinct required singleton local particles of built-in xs:string or implicit/explicit xs:anyType. Attributes on the owner, repeating groups, other particle shapes, mixed fixed declarations and application of fixed values to empty instances remain outside this slice.

Both facades match all 26 replay cases against the preflight controls or the original fixed-value refusal. The optional group accepts empty and text-only roots and one complete ordered pair. It rejects a partial pair, reversed order and a second group occurrence. Successful assessments preserve equivalent XML. All 748 frozen outcomes and 28 retained-catalog observations remain identical. [Replay results](OPTIONAL-MIXED-SEQUENCE-REPLAY.json)

The next implementation step is to compile a fixed value for this admitted emptiable mixed root and assess supplied content. Matching text should pass. Mismatching text, different whitespace and element children should fail. Application to the empty original instance requires a separate assessment-facts and export contract.

All 32,810 Release tests passed (2,375 internal and 30,435 public consumer), including six new mixed group cases exercised through both facades.
