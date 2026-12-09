# Fixed value application on an empty named mixed root

Adopts XSD 1.1 Structures sections 3.3.4.3 clause 5.1 and 3.3.5.4–3.3.5.5 from the immutable 5 April 2012 Recommendation, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a. The qualified ctZ013b named mixed root applies its fixed value when the original governing type remains selected and the instance has no element or character children. The captured tree retains its original content. Detached export appends schema-supplied text after original markup. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

Both facades now validate the empty and markup-only controls and export the fixed value. These are the only changes among the 36 focused observations. The original ctZ013b supplied-text result is preserved. The fresh source audit stays at twenty-two matches in 79 cases. The 748 frozen case results and 28 catalog observations show no differences. [Replay and candidate hash](NAMED-MIXED-FIXED-APPLICATION-REPLAY.json)

All 32,862 Release tests passed, including 2,393 internal and 30,469 public consumer tests. The added proofs cover empty and markup-only content, empty CDATA, original type and captured input, detached export and reassessment in both facades.
