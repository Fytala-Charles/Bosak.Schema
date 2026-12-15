# Strict date assertion comparisons with current-date()

Recorded before implementation on 15 December 2026 at Schema revision `b9c4cfdfda39fb6fd8fcbe23cf35e096cb5528bc`.

Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 3.3.9 and 4.3.15, [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 2.1 and 3.5, and [Functions and Operators 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) sections 10 and 16.4.

Admit only the additional date facet forms `$value lt current-date()` and `$value gt current-date()`. Use the caller's fixed assessment date and its offset. Apply the implicit timezone to an unzoned value. An evaluation without an assessment date remains unsupported. General XPath, explicit casts against the clock and other clock functions remain outside this extension.

Use the [original sample](FOLLOWUP87-MANIFEST.json) and [separate probes](FOLLOWUP87-PROBES.json). Preserve both recorded contexts and also compare 1 January 2026 UTC, when the dates in assert_034 are in the past.
## Open-content restrictions

Recorded before changing the sequence compiler on 15 December 2026 at the same base revision. Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4.2, 3.4.4, 3.4.6, 3.8, 3.9 and 3.10 for complex restrictions, emptiable particles and wildcard containment.

Allow the supported repeated sequence to drop a lax suffix while narrowing to its required first child. Also allow an entirely optional element-only base to narrow to an empty sequence with a contained lax wildcard. Interleave and suffix are equivalent when there are no declared children. Preserve element-only text rules, the 16-child limit and mixed-content behavior. General wildcard composition remains outside scope. Use open014 and open020 from the same pinned sample.

## Local qualification

Unpublished `0.56.0-beta.11.88` compiles five additional instances in the [41-instance review](FOLLOWUP87.md). Both public sessions agree. At the Unix epoch and [1 January 2001 UTC](FOLLOWUP88-2001.json), eight match the original expectations, 32 return Unsupported, and assert_034 returns Valid against an Invalid expectation. Its three values from 2009 and 2011 all satisfy the strict future-date comparison at those dates. At [1 January 2026 UTC](FOLLOWUP88-2026.json) the same list fails, bringing the match count to nine. Signed beta.11 matches four at each date. The sample and original expectations remain unchanged.

All [36 date controls](FOLLOWUP88-CONTROLS.json) match. The 24 strict comparisons cover scalar, repeated, list and union inputs before, on and after the reference day. Tests also cover implicit and explicit offsets and successive assessments using one session. The three historical [clock probes](FOLLOWUP88-CLOCK.json) now return Valid since all their dates are later than the Unix epoch. The other 12 retain their [prior results](FOLLOWUP62-OVER010-RESULTS.json).

Open014 rejects the former suffix and permits exactly one required leading child. Open020 permits a contained wildcard after removing every optional declaration and rejects non-whitespace text. Both wildcard modes allow 16 children and return Unsupported at 17. XML export and typed readback verified both original open-content instances and the date list at the 2001 date.

The [qualification record](FOLLOWUP88-QUALIFICATION.json) covers 34,716 passing source tests including 32 new checks. All 32,291 public tests also passed against the isolated package. All prior test names and 151 frozen instances remain. The public API is unchanged. Signed beta.11 remains the publication baseline.

## Temporal type alternatives

The [90 separate probes](FOLLOWUP88-NEXT.json) isolate dateTime and dateTimeStamp selection before introducing substitution groups. Both sessions [match 12 and refuse 78 at compilation](FOLLOWUP88-NEXT-RESULTS.json). Direct simple-content declarations work alone and with a finite reference maximum of two. Unbounded references fail independently in six controls. All 72 named or inline alternatives fail even when the element is the document root.

Start with a standalone element selecting among date, time and dateTime or dateTimeStamp by an NCName attribute. Check missing zones, invalid values and unmatched selectors. Then add repeated references and check substitution groups separately for cta0040 and cta0041. Record specification evidence before each change.
