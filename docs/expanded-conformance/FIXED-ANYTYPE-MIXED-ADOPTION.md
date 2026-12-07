# A fixed anyType root with a named mixed xsi:type

Adopts XSD 1.1 Structures sections 3.3.4.1 through 3.3.4.4, 3.3.6.2 and 3.4.2.3 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). After valid type substitution, a mixed governing type must accept the supplied content. A fixed constraint additionally disallows element children and compares the supplied character content exactly. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This bounded adoption covers provided content on an anyType validation root whose xsi:type selects a top-level named mixed type with no particles or attribute uses. Roots with no value constraint and roots with a fixed constraint use the same mixed value representation. Applying a default or fixed value to an empty instance requires augmentation and remains Unsupported. Default constraints on this override route, complex true nil, nested overrides and other named types remain outside the scope of this adoption.

Both original W3C valueConstraint00801m1 instances match their expected validity through both facades at fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30. Both facades agree on all ten derived controls as well. The 150-observation frozen pilot and expanded-cohort replay changes only those two original assessments. Matching documents retain their original XML on export. [Replay results](FIXED-ANYTYPE-MIXED-REPLAY.json)

The next preflight can isolate ST_targetNS00101m. That schema declares a named string restriction with a pattern and has no global element declaration. Compare both original instances with a directly declared root control to identify whether the gap is schema compilation, validation-root type selection or pattern assessment.

All 32,798 Release tests passed (2,369 internal and 30,429 public consumer).
