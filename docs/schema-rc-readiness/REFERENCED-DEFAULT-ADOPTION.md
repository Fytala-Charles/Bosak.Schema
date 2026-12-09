# Default value application on a referenced string child

Adopts XSD 1.1 Structures sections 3.3.4.3 clause 5.1 and 3.3.5.5 from the immutable 5 April 2012 Recommendation (SHA-256 5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a). A non-nilled empty element takes the lexical default from its governing declaration. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice applies to a scalar child in the nested sequence path whose reference resolves to a global declaration with an anonymous direct restriction of xs:string. The child retains the declaration's type and must have no supplied content. The native facades expose the schema-supplied string and export it at the original child position on a detached XML copy. Local defaults, built-in string references, instance type changes and simple fixed-value application retain their existing profile boundaries.

The unchanged elemQ022.v fixture and its comment-only control now produce a schema-supplied value of Hello. The other preflight controls retain their outcomes, including the missing required child and supplied text. Regression tests verify the original node and anonymous governing type, shared reference declaration, nil precedence, and export and reassessment in the presence of a supplied-value sibling. [Focused and frozen replay](REFERENCED-DEFAULT-REPLAY.json)

The original fixture is the only changed case in the 79-case RC sample. The source candidate now matches nine cases. All 748 earlier frozen outcomes and 28 retained-catalog observations remain identical. Next isolate fixed and default constraints under floating-point xsi:type restrictions in valueConstraint01101m2 and valueConstraint00501m5. These original instances have empty children with instance-selected restricted types.

All 32,826 Release tests passed (2,378 internal and 30,448 public consumer).
