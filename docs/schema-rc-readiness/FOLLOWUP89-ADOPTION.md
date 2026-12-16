# Temporal simple content and conditional type selection

Recorded before implementation on 15 December 2026 at Schema revision `6252b11f55d74a477c6686d0e10a6327cccdcb75`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.3, 3.4, 3.9 and 3.12, [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 3.3.7?9 and 3.4.28 and [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) section 3.5.

Limit selection to unqualified global declarations with literal type attribute tests and inline or named simple-content extensions of date, dateTime, dateTimeStamp and time. Resolve the actual declaration before selection for repeated references and a single substitution member. Retain the existing resource limits. Limit implicit anyType fallback to text content. General XPath and unrestricted substitution graphs remain outside this extension.

Use the [original cases](FOLLOWUP87-MANIFEST.json) and [diagnostic controls](FOLLOWUP88-NEXT.json).

## Local qualification

Unpublished `0.56.0-beta.11.89` matches all four original cta0040 and cta0041 instances. For cta0040 only appendix requires a timezone on dateTime values. For cta0041 only chap requires it. Tests also move the local value between siblings, exercise each declaration as the root and read a selected dateTimeStamp through the node session.

The [41-instance review](FOLLOWUP87.md) has 12 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP89-2001.json). The original assert_034 expectation differs at these dates. At [1 January 2026 UTC](FOLLOWUP89-2026.json) there are 13 matches. All three contexts retain 28 Unsupported. Signed beta.11 matches four. These are sample counts.

Both sessions match all [90 temporal cases](FOLLOWUP89-NEXT-RESULTS.json) from the [previous controls](FOLLOWUP88-NEXT.json), up from 12. The [earlier controls](FOLLOWUP89-CONTROLS.json) improve from 66 to 90 matches out of 98. The remaining eight involve open content.

The [qualification receipt](FOLLOWUP89-QUALIFICATION.json) covers 34,721 source tests, including the 32,296 public tests repeated against the isolated package. All 151 frozen instances remain green. The public API is unchanged.

## Next investigation

The [language inputs](FOLLOWUP89-NEXT.json) vary the parent attribute declaration, child override, reference maximum and explicit error default. Both sessions return Unsupported for [all 80 cases](FOLLOWUP89-LANGUAGE.json). The 20 unbounded cases without child attribute declarations stop at occurrence handling. The remaining 60 report unsupported schema attributes.

Start with a finite reference and a local inheritable language attribute. Then test the global attribute use in cta0011 and local overrides in cta0010. Verify that a chapter override leaves the next sibling's inherited value intact. Record the specification scope before extending the compiler.
