# Multiple nested ID defaults in s3_3_4ii25

The pinned original declares two optional local xs:ID defaults on one named complex child. Its two required xs:IDREF children supply abc_ and xyz_, which differ from the defaults abc and xyz. Both facades agree across 32 observations over the original and 15 controls. All inputs assemble. [Replay inputs](NESTED-MULTIPLE-ID-DEFAULT-PROBE-REQUEST.json) [Replay outcomes and binary hash](NESTED-MULTIPLE-ID-DEFAULT-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Either ID default retained, even with both attributes supplied | Compile Unsupported at the identity-containing constraint guard |
| Both defaults removed, supplied IDs bind the child references | Valid |
| Both defaults removed, the same ID is supplied twice on the same owner and both references match | Valid |
| Both defaults removed, a reference is unbound or an ID is malformed | Invalid |
| Defaults changed to xs:string, attributes omitted | Compiles, then reports Unsupported, including with both children changed to xs:string |
| Defaults changed to xs:string, attributes supplied with matching spellings | Invalid with the children still typed as xs:IDREF |

The controls isolate both the compile-time constraint guard and the nested omission guard. Existing validation-root binding accepts multiple supplied IDs on one owner and rejects references with no matching ID owner. Matching strings do not contribute ID bindings.

Next qualify the two optional direct local ID defaults on the admitted named nested shape. The original should report Invalid for its unbound references. A matching-reference control should validate, expose both defaulted attributes under the original child owner, and export them on that child for reassessment. Keep supplied IDs authoritative and preserve the existing treatment of multiple distinct owners for the same ID. [XSD 1.1 Structures, validation-root ID and IDREF rules](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-id)
