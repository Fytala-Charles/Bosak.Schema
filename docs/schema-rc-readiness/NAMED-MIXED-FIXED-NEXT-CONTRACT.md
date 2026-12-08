# Fixed value on the named mixed type in ctZ013b

The pinned original declares a global element with fixed value abc and a named mixed type CT. CT contains a sequence with one optional local xs:byte child. The instance supplies matching text. Both facades agree across 36 observations over the original and 17 controls. All inputs assemble. [Replay inputs](NAMED-MIXED-FIXED-PROBE-REQUEST.json) [Replay outcomes and binary hash](NAMED-MIXED-FIXED-PROBE-RESULTS.json)

| Control | Result through both facades |
| --- | --- |
| Original fixed declaration or any other content under the same schema | Compile Unsupported at the complex value-constraint guard |
| Fixed declaration removed, with text, empty or markup-only content, or a valid child | Valid and preserves the input |
| Fixed declaration removed, with a child outside the xs:byte range | Invalid |
| Same particle and type inlined with a fixed declaration | Compile Unsupported |
| Particle removed from the named type, with fixed declaration retained | Compile Unsupported |
| Either of those schema variants with the constraint removed | Valid for supplied text |

The content model already compiles and assesses with the constraint removed. The fixed edition remains outside the existing inline optional-group exception. That exception does not cover this shape, which has an optional particle inside its sequence.

Next admit a fixed value on a global declaration with this named mixed type. Preserve the original CT component and validate the original supplied text. Include controls for unequal text, mixed markup with equal aggregate characters, and the fixed constraint's prohibition on element children. Treat application on empty content as a distinct check with the existing schema-supplied export behavior. [XSD 1.1 Structures, element validity](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cvc-elt)
