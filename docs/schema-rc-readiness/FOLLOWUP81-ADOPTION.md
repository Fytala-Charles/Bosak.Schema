# Attribute presence and integer casts in type alternatives

Recorded before implementation on 15 December 2026 at Schema revision `a2690d0b00b82670ecbb248f795bafbb6447ad71`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.3.4, 3.4.4, 3.4.6 and 3.12 for mixed content, restriction and type selection. Use [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 3.3.2 and 3.4 for boolean and int, [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 2.4.3, 3.5, 3.6 and 3.10.2 for effective boolean value, comparisons, conjunction and casting.

* Admit two optional unqualified boolean attributes on a named mixed type with no element particles. In the repeated local table the first test requires both nodes and selects the declared type. Single-attribute tests select simple-content restrictions. Neither attribute retains the mixed type. Test presence independently of the boolean value, then validate the selected content and inherited attribute uses.
* Extend ordered numeric comparisons to integer casts on the same pair of optional anySimpleType attributes. Missing values and dynamic cast errors make a test false. Retain the declared string content when neither branch matches. Preserve signed 32-bit bounds and reject decimal lexical forms as integer operands.
* Keep the existing 16-value sequence limit. Arbitrary XPath, unrestricted derivation and instance type overrides in these tables remain outside scope.

[Original cases](FOLLOWUP73-MANIFEST.json) and [separate controls](FOLLOWUP80-NEXT.json) supply the fixture evidence. Keep both dated review contexts.

## Local qualification

Unpublished `0.56.0-beta.11.81` matches 27 of 36 original instances in the [Unix epoch replay](FOLLOWUP81-EPOCH.json), up from 25. Eight return Unsupported. The date comparison in d4_3_15ii11 still differs from its invalid expectation at the Unix epoch. In the [1 January 2001 UTC replay](FOLLOWUP81-REPLAY.json) it fails as expected, bringing the match count to 28. Both sessions agree. Signed beta.11 gives identical results at both times.

All [36 controls](FOLLOWUP81-CONTROLS.json) match. XML export and typed readback verified both original instances. In s3_12v08 the fourth child retains mixed text even though the second attribute is false. In s3_12v10 the decimal-looking inputs fail integer conversion and retain the declared type. Separate tests with valid integer operands verify that the selected enumeration rejects incorrect content.

The [qualification receipt](FOLLOWUP81-QUALIFICATION.json) records 34,513 passing source tests. All 32,088 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 36 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## Derived suffix diagnostics

The [64 separate probes](FOLLOWUP81-NEXT.json) vary restriction versus extension, finite versus unbounded repetition and closed versus suffix content. Both sessions [stop at compilation](FOLLOWUP81-NEXT-RESULTS.json) in all cases. With an unbounded leading particle, the occurrence parser rejects the base before checking derivation. With a finite maximum of two, the restriction and extension compilers reject the sequence shapes independently.

Start with a repeated first particle and two optional siblings in a named base. For open015 verify that the restricted sequence removes b and c even when the suffix wildcard is retained. For open028 verify that the extension adds optional d before the wildcard. Keep an element in the wrong namespace and an interleaved suffix as negative controls.
