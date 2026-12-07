# Optional mixed sequence and fixed-value preflight

The pinned W3C isDefault076.v schema declares an inline mixed root with fixed value abc and a sequence of two required element particles. The sequence itself has minOccurs=0. The original instance is the empty root from isdefault075.xml. Both originals were verified against the cohort manifest hashes at W3C revision 7bc3365c652a322f3d762021b3879eb92dae7e30.

| Probe | Compile result | Assessment when compilation succeeds |
| --- | --- | --- |
| Original fixed schema with empty, matching, mismatching, whitespace or child content | Unsupported at complex value constraint | |
| Remove fixed and retain the optional group with implicit anyType children | Unsupported at schema attribute | |
| Remove fixed and make the implicit-anyType group required | Valid | Both children accepted |
| Use string children, retain the optional group and omit fixed | Unsupported at schema attribute | |
| Use string children, require the group and omit fixed | Valid | Both children accepted and empty root rejected |
| Give the two string child particles independent minOccurs=0 and omit fixed | Valid | Empty root and single-child root accepted |
| Fixed xs:string or implicit xs:anyType root | Valid | Matching text accepted, mismatching text rejected and empty root Unsupported |

All 46 observations agreed across the two native facades. All schemas assembled and every valid assessment preserved equivalent XML on export. In the native compiler, the fixed declaration hits the complex value constraint guard. With fixed removed, sequence expansion checks the compositor without allowing occurrence attributes, which explains the second compile refusal. The scalar and anyType controls reach the separate empty-content application guard. [Probe requests](OPTIONAL-MIXED-FIXED-PROBE-REQUEST.json) [Probe results](OPTIONAL-MIXED-FIXED-PROBE-RESULTS.json)

First qualify a single optional sequence as a unit for this mixed root shape, with the fixed constraint removed in the diagnostic controls. An empty group match and the complete ordered pair should pass. A partial pair or reversed order should fail. The independently optional particle control shows why preserving group boundaries matters.

Then qualify the fixed constraint on the admitted emptiable mixed type. Cover supplied matching text, mismatching text, whitespace and child content before implementing application to the empty instance. Qualify how the applied value is represented in the assessment facts and on export. XSD 1.1 Structures sections 3.3.4.3, 3.3.5.5, 3.3.6.2 and 3.9 cover these validation and information-set requirements. [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
