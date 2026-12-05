# Mixed child-and-attribute key preflight

The unchanged W3C cases `s3_11_2v04i` and `s3_11_2ii05i` use the same repeated named element-only shape as the qualified scalar key cases, with one optional unqualified integer attribute added. Their key selects the required integer child and that integer attribute. The positive instance repeats the child value with distinct attribute values. The negative instance duplicates both fields. The probes use the qualified Schema assembly from `57ba51ec` and the exact sources from W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. [Pinned test metadata](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmMeta/xpathDefaultNSonKeyKeyRefUnique.testSet) [Probe input](MIXED-KEY-PROBE-REQUEST.json) [24 observations](MIXED-KEY-PROBE-RESULTS.json)

| Control | Result through both native facades |
| --- | --- |
| Unchanged originals | Catalog assembly rejects the attribute field because the current key binder expects a prefixed child name. |
| Remove only the key | Assembly succeeds and compilation stops at the extended occurrence guard. |
| Remove the key and bound the particle at eight | The original instances validate and preserve equivalent XML. |
| Remove the key, bound the particle at eight, and omit the attribute values | Both instances validate because the declared attribute is optional. |
| Remove the key and the attribute declaration and values, keeping unbounded occurrence | Both instances validate. The optional attribute is the remaining occurrence prerequisite. |
| Replace the attribute field with the required string child and remove the attribute declaration and values | The existing two-child key compiles, and both instances validate because the string values differ. |

## Next implementation contract

1. Qualify an optional unqualified built-in integer attribute on the repeated named two-child particle. Charge one attribute slot per occurrence in the existing budget while preserving the original child and attribute declarations. The two scalar children still cap assessment at eight occurrences.
2. Allow the scoped attribute field through catalog assembly and bind it to the original declaration. Pair the integer child and integer attribute from the same owner. A missing attribute must make the key invalid even though the attribute declaration is optional. Verify numeric aliases, different tuples, and the original valid and invalid instances.

This preflight changes no engine behavior. Each implementation slice needs its own adoption record against the immutable specification revision. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
