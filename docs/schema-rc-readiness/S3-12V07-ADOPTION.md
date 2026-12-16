# Integer constructors in local type alternatives

Recorded before implementation on 14 December 2026 on Schema base `1ce448f2b1cee9f87d4a376d944edef2f665bb55` with the [local s3_12v01 candidate](S3-12V01-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.2, 3.3.4, 3.4.2, 3.4.6 and 3.12.4 through 3.12.6 cover attribute declarations, derivation and type selection. Section 3.12.4 treats dynamic conversion errors as false tests. [XPath 2.0 second edition](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 3.5.2 and 3.10, [Functions and Operators second edition](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) section 5.1 and [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 3.4.13, 3.4.17 and 4.3.5 govern comparison, conversion to signed 32-bit integers and enumeration.

Limit this extension to an inline root sequence containing a single local named string-content use. Preserve two optional unqualified attributes explicitly typed xs:anySimpleType in direct enumeration restrictions. Admit only ordered greater-than and equality tests between two bound xs:int constructors referencing those attributes. For missing, malformed, decimal-looking or out-of-range operands use the declared fallback when neither test succeeds. Retain the existing sixteen-occurrence assessment capacity even for an unbounded declaration. No general XPath evaluator, schema-wide attribute widening or new public API.

The [request](S3-12V07-REQUEST.json) retains the original W3C xsdtests fixture at `7bc3365c652a322f3d762021b3879eb92dae7e30`, earlier reductions and separate authored branch controls.

## Results

The [previous package](S3-12V07-PREFLIGHT.json) refused all 28 observations at compilation. The [candidate replay](S3-12V07-REPLAY.json) matched all 28 on both public facades. The two routes account for 22 valid and six invalid assessments. Only two observations repeat the original upstream case. The others cover authored controls and reductions.

For the first two dimensions, at least one decimal-looking attribute fails the xs:int cast. In the third, length is less than width. All three therefore use dimType. The [identity checks](S3-12V07-PROOF.json) verified this result, the shared element declaration and both original attribute declarations on each route. Separate integer controls select rectType for 10 and 2, squareType for +02 and 2, and dimType for 0 and 2. Invalid enumeration values fail assessment after branch selection.

The [earlier reductions](S3-12V07-V09-PREFLIGHT-REQUEST.json) gained [ten valid observations](S3-12V07-FOLLOWUP.json) across both compilation routes. The two string-attribute reductions that include enumerated restrictions still refuse on both routes. No s3_12v09 result changed. Only the original s3_12v07 case changed in the [broader sample](S3-12V07-BROADER.json), now 34 of 35. This sample does not measure total XSD 1.1 conformance.

## Remaining case

The [address base probes](S3-12V09-BASE-REQUEST.json) isolate the mixed address type from the enclosing invoice, derived types and country selection. The [54 results](S3-12V09-BASE-REPLAY.json) cover empty, text and child content with both original attributes, country alone and no attributes. Both direct and catalog routes produced the same results.

All 18 observations with a local string particle pass. The 36 observations with a lax wildcard refuse compilation both at maximum four and with the original unbounded maximum. Start with the named mixed base and its optional lax sequence. Preserve mixed text, known and unknown child handling, owner paths and attribute identity. Then handle the two derived sequences and repeated address selection. Keep the original invoice unchanged for the final replay.

## Qualification

The fresh Release build completed with zero warnings and errors. All 33,605 source tests passed, including 2,416 internal tests. The 31,189 public tests also passed against the isolated unpublished package 0.56.0-beta.11.47. Both inventories retained all previous test names. Twenty-five additional tests cover branch selection, enumeration failures, conversion limits, attribute reads, occurrence capacity, namespace binding and excluded shapes.

The source build, archive, consumer and replay DLL hashes agree. The public API remains at 55 types and 663 members. All nine Core 1.86.0 payloads and both package notice files match their baselines. Fourteen prior regression replays remain byte-identical. The original fixture hashes match the frozen manifest. [Qualification receipt](S3-12V07-QUALIFICATION.json)
