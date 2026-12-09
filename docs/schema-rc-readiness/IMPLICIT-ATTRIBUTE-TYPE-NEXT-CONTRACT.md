# Omitted attribute types and nested choice in attP011 and attP018

The two pinned originals declare a qualified local fixed attribute with no explicit type on a named complex child. The parent uses a single required choice branch. The valid original supplies 37, and the invalid original supplies 36. Both facades agree across 52 observations over the originals and 24 diagnostic controls. [Replay inputs](IMPLICIT-ATTRIBUTE-TYPE-PROBE-REQUEST.json) [Replay outcomes and binary hash](IMPLICIT-ATTRIBUTE-TYPE-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Original, or sequence with the type omitted even after removing the fixed value | Compile Unsupported with the malformed QName diagnostic |
| Explicit xs:string or explicit xs:anySimpleType under the original choice | Compile Unsupported because the branch type is outside the admitted scalar choice route |
| Explicit xs:string under a sequence, matching or unequal supplied text | Valid or Invalid, respectively |
| Explicit xs:string under a sequence, omission | Invalid for the required use, Unsupported for application of the optional fixed value |
| Sequence with explicit xs:string and no fixed constraint | Supplied 36 validates |
| Sequence with fixed 37 and supplied 037 | Invalid with xs:string, Valid with xs:integer |

The attribute declaration mapping in XSD 1.1 uses xs:anySimpleType when the type is omitted and there is no inline type. The explicit scalar controls locate the guards and demonstrate the effect of declared type on equality. They do not determine the original implicit type's value mapping. [XSD 1.1 Structures, attribute declarations](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cAttribute_Declarations)

First qualify the original single-branch choice shape with the explicitly typed controls, preserving the original named child type and requiredness. Then qualify the canonical implicit xs:anySimpleType attribute and its fixed-value comparison separately, including the unresolved representation and optional omission boundaries.
