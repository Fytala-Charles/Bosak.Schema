# Attribute-backed root key and second reference preflight

The unchanged W3C fixtures `s3_11_2v06i` and `s3_11_2ii07i` add an optional, unqualified `dept/@id` of type `xs:int`, a required qualified `Employee/ID` of type `xs:int`, a third root key over the attribute, and a second root keyref from the employee field. The positive instance references attribute values 1 and 2. The negative instance references 22 on its second employee. These probes used the qualified assembly for source commit `2f0d8022` and fixture revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. [Pinned test metadata](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmMeta/xpathDefaultNSonKeyKeyRefUnique.testSet) [Probe input](ATTRIBUTE-KEYREF-PROBE-REQUEST.json) [24 observations](ATTRIBUTE-KEYREF-PROBE-RESULTS.json)

| Control | Result through both assessment facades |
| --- | --- |
| Unchanged originals | Catalogs assemble. Compilation stops at the root?s five identity-constraint declarations. |
| Remove all constraints and keep both particles unbounded | Compilation stops at the shared-sequence shape check. Adding either the attribute or the extra employee field alone reaches the same check. |
| Keep the previously admitted two keys and one reference with the expanded particles | Compilation stops at the shared-sequence shape check. |
| Remove constraints and cap both particles at two | Both instances validate and preserve equivalent XML. |
| Use finite occurrence controls with an absent, aliased or malformed attribute | An absent attribute and `+001` validate and preserve equivalent XML. A malformed integer makes assessment invalid. |

First qualify the expanded repeated named sequences under the current shared element budget. Two departments and two employees consume all 16 element scalar slots and contribute two attribute states. Include attributes in the representation estimate and verify the element capacity boundary independently. Then bind the third key to the original attribute declaration. The key must require a typed value on every selected department and use integer value equality, including aliases. Finally resolve and check both employee references independently and replay the unchanged fixtures. Use a missing attribute, a duplicate attribute value with a distinct lexical form, and a value present only in the other key?s domain as negative controls.

The preflight changes no engine behavior. Each implementation slice needs its own adoption record. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
