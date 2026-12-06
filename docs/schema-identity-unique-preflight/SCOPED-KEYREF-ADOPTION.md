# A nested reference to a key on an ancestor

Adopts XSD 1.1 Structures (5 April 2012, SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a), sections 3.11.3?3.11.6, including clause 3 for field eligibility and clause 4.3 for reference lookup. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The depth-five profile admits one reference on the required inner container, using a self selector and one direct child field. The original refer QName must resolve to the outer key. Assessment checks the reference only when its owner exists. The field must have a simple governing type. A qualified reference cannot use an ancestor's key table, since lookup only sees tables at or below the reference owner. This slice is limited to the admitted fixed ancestor-target layout.

Both facades reject the unchanged W3C fixture and the explicitly typed equal-value control. The controls also check an ineligible reference field, empty selection and out-of-profile paths and targets. The sole frozen change is the admission of idZ008.i as an invalid instance. All other 805 observations match the preceding candidate. [Facade controls](SCOPED-KEYREF-CONTROLS.json) [Frozen replay](SCOPED-KEYREF-REPLAY.json)

All 32,669 Release tests passed (2,367 internal and 30,302 public-consumer), including twelve new facade checks.
