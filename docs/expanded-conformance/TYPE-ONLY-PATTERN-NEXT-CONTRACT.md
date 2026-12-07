# Type-only schema and patterned xsi:type preflight

The pinned W3C ST_targetNS00101m schema declares a named restriction of xs:string with the pattern 1|2 and has no global element declaration. Both original instances use xsi:type="Test". The positive supplies 1 and the negative supplies 3. Both original schemas assemble successfully and both assessments stop at compilation with "At least one root declaration is required."

| Control | Text 1 | Text 3 |
| --- | --- | --- |
| Original type-only schema | Compile Unsupported | Compile Unsupported |
| Type-only schema with an absolute namespace | Compile Unsupported | Compile Unsupported |
| Declare root as Test in the original relative namespace | Valid | Invalid |
| Declare root as Test in an absolute namespace | Valid | Invalid |
| Declare root as Test and use the same xsi:type | Valid | Invalid |
| Declare root as xs:string and select Test via xsi:type | Valid | Invalid |
| Declare root as xs:string and omit xsi:type | Valid | Valid |
| Declare root as xs:anyType and select Test via xsi:type | Assessment Unsupported | Assessment Unsupported |

All 32 observations agreed across the native and node-data facades, with no harness errors. The numeric text is evaluated as string content. The relative namespace and the pattern are accepted by the declared-root control. [Probe requests](TYPE-ONLY-PATTERN-PROBE-REQUEST.json) [Probe results](TYPE-ONLY-PATTERN-PROBE-RESULTS.json)

For the next implementation, qualify a closed schema with no global element declarations. Resolve a supported named string restriction directly from the validation root's xsi:type and preserve the absence of a governing element declaration in the assessed facts. Include controls for absent or unknown xsi:type and retain existing declaration-based selection. Keep the explicit xs:anyType declaration override outside this first implementation. XSD 1.1 Structures sections 3.3.4.4, 3.3.4.6 and 5.2 describe validation with a governing type when there is no governing declaration. [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
