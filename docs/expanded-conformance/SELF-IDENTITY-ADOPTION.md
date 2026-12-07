# Self-selecting key and unique constraints on global elements

Adopts XSD 1.1 Structures sections 3.3.4.3 and 3.11.1 through 3.11.4 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). Each constraint is scoped to the assessment of its declaring element. A self field on an assessed element requires a simple governing type or a complex type with simple content. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native profile binds one named key or unique with a self selector and one self field to a bare global implicit-anyType declaration. On the validation root, the declared anyType fails the field type rule. An admitted atomic override supplies one value, so there is no second selected node to compare. The owner is non-nillable. Nested assessment, references, additional fields and other selector or field paths remain outside this slice.

Both original W3C name00504m fixtures and all 26 authored controls matched through both facades at fixture revision 7bc3365c652a322f3d762021b3879eb92dae7e30. Valid assessments preserved equivalent XML on export. Both original positives were the only changed outcomes in the 748-case frozen replay. The catalog comparison yields 746 matches and two Unsupported outcomes, with zero mismatches or harness errors. [Facade and frozen replay](SELF-IDENTITY-REPLAY.json)

The next preflight should target isDefault076.v. Its original instance is empty and the root declaration specifies a fixed value on a mixed complex type with an optional sequence. Separate admission of the particle and fixed declaration from application of the fixed value to the empty instance.

All 32,804 Release tests passed (2,375 internal and 30,429 public consumer). The internal owner tests cover declaration and governing-type identity, empty string values and refusal below the validation root.
