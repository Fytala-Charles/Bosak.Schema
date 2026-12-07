# Empty floating-point value constraints under instance overrides

Adopts XSD 1.1 Structures sections 3.2.6.2, 3.3.4.3 clause 5.1.1 and 3.3.6.2 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). On an empty non-nilled element with an instance-specified type, the original constraint lexical form must validate against the governing type and map to the recorded value. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice checks compatibility after selecting an admitted same-kind floating-point restriction. Incompatible values report Invalid. Compatible constraints on empty instances still require schema-specified value transport and report Unsupported. Supplied content continues through the ordinary selected-type and fixed-value checks.

The original valueConstraint01101m2 now reports Invalid through both facades, including the comment-only control. A pattern-incompatible empty default also reports Invalid. The original compatible valueConstraint00501m5 still reports Unsupported at assessment. The 40 focused observations agree with those outcomes. The 79-case fresh audit changes only valueConstraint01101m2, and the 748 frozen case results and 28 catalog observations show no differences. [Replay and candidate hash](FLOATING-OVERRIDE-CONSTRAINT-REPLAY.json)

The full Release source suite passed all 32,832 tests, including 2,378 internal and 30,454 public consumer tests.
