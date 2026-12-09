# Direct xs:anySimpleType default declaration in valueConstraint00401m9

The pinned original validates root while the same schema also declares an unused global E of type xs:anySimpleType with default alpha. Both facades agree across 26 observations over the original and 12 controls. All inputs assemble. [Replay inputs](ANY-SIMPLE-TYPE-DEFAULT-PROBE-REQUEST.json) [Replay outcomes and binary hash](ANY-SIMPLE-TYPE-DEFAULT-PROBE-RESULTS.json)

| Control | Native result |
| --- | --- |
| Original, fixed alternative, or selecting E with the original default | Compile Unsupported with the complex value-constraint diagnostic |
| Remove the constraint and retain xs:anySimpleType | Compile Unsupported with the unresolved complex type diagnostic |
| Remove the unused declaration E | Original root compiles and validates |
| Replace xs:anySimpleType with xs:string and retain the default | Original root compiles and validates |
| Select the corresponding xs:string E | Empty E exports alpha and supplied text is preserved |
| Substitute xs:anyAtomicType with a default | Compile Unsupported with the complex value-constraint diagnostic |

The direct xs:anySimpleType declaration falls through simple-root compilation. A constraint triggers the complex declaration guard, and without the constraint the named complex lookup fails. The existing xs:anySimpleType component is used in bounded lax attribute assessment. The controls establish a separate direct declaration gap before default application.

Review declared-type identity and value representation before implementing a bounded route. XSD 1.1 Datatypes §3.2.1 gives xs:anySimpleType a lexical mapping that can associate one spelling with several values. The xs:string control demonstrates a working export mechanism. A candidate should retain the original E declaration and type, qualify the unchanged original root, and explicitly exercise direct use of E, including its value constraint and any retained assessment boundary. [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#anySimpleType)
