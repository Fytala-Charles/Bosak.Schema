# Declaration order and occurrence limits for paired identity constraints

Recorded before implementation on 16 December 2026 at Schema revision `3e469eeeebb46fad3c4bd129bbc847d398d49ca0`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.3, 3.8, 3.9 and 3.11 for element references, sequence particles, identity-constraint definitions, uniqueness and reference resolution. Retain the existing string comparison rules under [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.1.

Resolve the sole keyref against the named key or unique target in either declaration order. Preserve the sequence order of the instance elements. Enforce each declared occurrence bound separately for the existing pair of global complex element references. Retain the existing assessment capacity of eight occurrences per particle, the existing field and selector restrictions and the distinction between absent key and absent unique fields. General XPath and arbitrary reference graphs remain outside this extension.

Use the [original idH009 case](FOLLOWUP87-MANIFEST.json) and [80 authored controls](FOLLOWUP92-NEXT.json). Retain previous inputs and results.

## Local qualification

Unpublished `0.56.0-beta.11.93` matches the original idH009 instance. The schema declares keyref before unique and the document provides four reference rows followed by four distinct target rows. Both direct and catalog sessions accept the document. No public API changed.

The [41-instance review](FOLLOWUP87.md) has 26 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP93-2001.json). Only assert_034 differs from its original expectation at those dates. At [1 January 2026 UTC](FOLLOWUP93-2026.json), 27 match. All three contexts retain 14 Unsupported. Signed beta.11 matches four. These sample counts do not measure overall conformance.

Both sessions match all [80 paired-row controls](FOLLOWUP93-PAIRED.json) from [follow-up 92](FOLLOWUP92-NEXT.json), up from 20. The controls vary constraint order, occurrence limits, selector paths and key versus unique targets. Focused tests also check asymmetric limits, duplicate constraint names, unresolved targets and the distinction between declared maxima and assessment capacity.

The [earlier identity controls](FOLLOWUP83-NEXT.json) now [match all 90 cases](FOLLOWUP93-EARLIER.json). The only changes from the [previous results](FOLLOWUP86-CONTROLS.json) are ten previously unsupported finite string cases using direct and descendant selectors.

The [qualification receipt](FOLLOWUP93-QUALIFICATION.json) covers 34,771 source tests and an isolated package replay of the same 32,346 public tests. All 151 frozen instances remain green.

## Next investigation

The [60 named-row controls](FOLLOWUP93-NEXT.json) compare inline and named reference rows, optional substitution members, finite and unbounded repetition and the presence of identity constraints. Both sessions [match 25 cases](FOLLOWUP93-NEXT-RESULTS.json). All 20 inline cases and the five finite named cases without identity constraints match.

The finite named cases with constraints fail at the paired container check. Unbounded named references fail at occurrence admission. All 20 substitution cases fail because the head has a complex type. For idH029, first qualify a named type with one optional string attribute. Then admit a member sharing that type and check that the uid selector matches the actual uid name only. Record adoption evidence before changing the compiler.
