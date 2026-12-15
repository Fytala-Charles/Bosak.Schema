# Assessment dates and simple-content attribute presence

Recorded before implementation on 15 December 2026 at Schema revision `5f9f8ff9ab7597cc5d28abf4819e72e9fde3c74e`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4.4 and 3.13, [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 3.2.2 and 3.3.9, [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 2.1, 2.4.3 and 3.5, [Functions and Operators 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) sections 10 and 16.4 and [XDM 3.1, 21 March 2017](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/) section 3.3 on typed values.

* Admit current-date() le @date on a finite sequence with one required string child and one optional unqualified date attribute. Use the fixed assessment date and its supplied offset. Apply the implicit timezone to an unzoned attribute. Missing dates fail the assertion.
* Admit an attribute presence test on a simple-content extension of xs:string or xs:anyAtomicType with a single optional unqualified string attribute. Preserve the latter base type and project its lexical value as untypedAtomic. General XPath and unrestricted atomic type derivation remain outside this change.
* Keep the [original inputs](FOLLOWUP73-MANIFEST.json) and [controls](FOLLOWUP79-NEXT.json) unchanged. Repeat the 36-instance review at both the Unix epoch and 1 January 2001 UTC. Report the date-dependent difference explicitly and preserve historical receipts.

## Local qualification

Unpublished `0.56.0-beta.11.80` matches 25 of the 36 original instances in the [Unix epoch replay](FOLLOWUP80-EPOCH.json), up from 24. Ten return Unsupported. The remaining instance, d4_3_15ii11, expects invalid but validates because 1 January 1970 precedes the attribute date of 12 December 2000. In the [1 January 2001 UTC replay](FOLLOWUP80-REPLAY.json) that comparison fails as expected, bringing the match count to 26. Both sessions agree. Only this instance changes outcome. Signed beta.11 gives identical results at both times.

All [30 controls](FOLLOWUP80-CONTROLS.json) match at the Unix epoch. XML export and typed readback verified the original date instance at that time and a separate valid control adding the missing attribute to the atomic instance. The original missing-attribute instance fails at both times.

The [qualification receipt](FOLLOWUP80-QUALIFICATION.json) records 34,477 passing source tests. All 32,052 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 33 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## Type alternative diagnostics

The [36 separate probes](FOLLOWUP80-NEXT.json) isolate owner declarations, repetition and type selection. Both sessions match all six repeated numeric controls without alternatives. The [other 30 results](FOLLOWUP80-NEXT-RESULTS.json) stop at compilation.

For s3_12v08 the mixed owner with attributes alone already fails. Address that shape before selecting branches by attribute presence, including attributes whose value is false. For s3_12v10 the repeated numeric owner compiles, while the standalone owner rejects the attribute type and the alternative table rejects cast comparisons. Compare integer lexical forms and failed conversions separately before admitting the original decimal-looking inputs.
