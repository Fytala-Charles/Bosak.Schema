# Named mixed types without explicit particles

Adopts XSD 1.1 Structures sections 3.4.2.3 and 3.4.4.2 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). A mixed type without explicit particles has an effective empty sequence. It permits character content and has no element transitions. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits a top-level named type with mixed content and no members other than an optional annotation. Explicit empty groups, anonymous particle-free mixed types, mixed types with attribute uses and instance selection from anyType retain their existing profile boundaries.

Both original W3C fixtures now compile through both facades and reach assessment, where named xsi:type selection from xs:anyType remains unsupported. Removing the fixed constraint alone reproduces that assessment outcome. Using the fixed root without the override accepts matching text and rejects mismatched text. The replay covers twelve cases through both facades. [Replay results](PARTICLE-FREE-MIXED-REPLAY.json)

The next implementation step is bounded named mixed type selection from xs:anyType, with the original declaration, effective type and fixed text constraint carried into assessment.

All 32,794 Release tests passed (2,369 internal and 30,425 public consumer). In the 150 frozen pilot and expanded-cohort observations, only the two targeted fixtures changed. They moved from compile refusal to assessment refusal. [Frozen comparison](PARTICLE-FREE-MIXED-FROZEN.json)
