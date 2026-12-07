# Fixed values on an optional mixed sequence with supplied content

Adopts XSD 1.1 Structures sections 3.3.4.3, 3.3.6.1 and 3.3.6.2 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). The admitted mixed sequence is emptiable. With a fixed declaration and supplied content, the root must have no element children and its character content must match the fixed lexical form exactly. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice binds the fixed value to the original declaration of the previously admitted inline mixed root. A default declaration and broader mixed content models remain outside this slice. An instance with no supplied character or element content requires fixed-value application and continues to report Unsupported.

Both facades agree on all 29 replay cases. The original schema accepts matching character content across text, comment and CDATA boundaries, including payloads that preserve equivalent XML on export. It rejects different text, whitespace differences and element children. Empty roots, comment-only roots and empty CDATA reach the fixed-value application guard. In the 748-case replay, only isDefault076.v changed. It now compiles and reports Unsupported during assessment. Both facades agree in the 28-observation retained-catalog comparison. [Replay results](OPTIONAL-MIXED-FIXED-REPLAY.json)

The next step is to qualify fixed-value application to the empty root with the original input node still identifiable. Specify how the supplied-by-schema value is exposed in the two facades and on export. Cover the unchanged W3C instance, comments and processing instructions, and an export and reassessment round trip.

All 32,817 Release tests passed (2,375 internal and 30,442 public consumer), including the matching, mismatch, whitespace, child and empty-content controls through both facades.
