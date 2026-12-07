# Fixed implicit anyType and named mixed type preflight

The two original W3C valueConstraint00801m1 instances use xsi:type to select the named Text type from a fixed implicit xs:anyType root. The matching text is alpha beta and the mismatching text is beta alpha. This preflight ran both originals and ten derived controls through the native and data facades at d5ef1db1.

| Schema and instance control | Matching text | Mismatching text |
| --- | --- | --- |
| Original fixed root and xsi:type | Compile unsupported | Compile unsupported |
| Remove xsi:type, retain Text | Compile unsupported | Compile unsupported |
| Fixed implicit xs:anyType alone | Valid | Invalid |
| Remove fixed, retain xsi:type | Compile unsupported | Compile unsupported |
| Declare Text directly, remove fixed and xsi:type | Compile unsupported | Compile unsupported |
| Fixed xs:string control | Valid | Invalid |

All 24 outcomes agreed across facades and the schemas assembled successfully. Every unsupported compile reported `Mixed content requires a supported sequence.` [Probe input](FIXED-ANYTYPE-PROBE-REQUEST.json) and [recorded outcomes](FIXED-ANYTYPE-PROBE-RESULTS.json).

First qualify the particle-free named mixed type with a directly typed root. Include text, empty content and rejection of an element child. Then rerun the original pair to expose any remaining xsi:type and fixed-value behavior, including the empty and mismatched instance paths. Record adoption against the immutable XSD 1.1 Recommendation before changing engine behavior. Relevant sections are 3.4.3 for complex-type representation and 3.3.4.1 through 3.3.4.4 and 3.3.6.2 for type selection and value constraints. [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
