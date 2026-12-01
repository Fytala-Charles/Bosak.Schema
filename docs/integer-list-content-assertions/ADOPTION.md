# Integer-list simple-content assertion adoption

Recorded 1 December 2026 before implementation against Schema commit fde1f36ead256839e9b83e47948bbe5d22c28e8c.

The [XSD 1.1 Structures Recommendation of 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-assertion), SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a, defines complex-type assertions in §3.13.4. Bind the typed integer item sequence to $value during admitted simple-content extension assessment. Count compares the number of items. A universal predicate succeeds on the empty sequence, and dynamic arithmetic errors reject a value when the item predicate is evaluated. Integer modulo and count use exact arithmetic.

Admit count($value) comparisons and every-variable modulo comparisons over $value or data($value). Only extensions of already admitted lists with a single integer-family item type and no application attributes or wildcards are included. Keep the existing expression, token, numeric, list-size, and assertion-count limits. Context navigation, compound restrictions of asserted owners, and general XPath remain outside the profile.
