# Derived assertions and required skip wildcards

Recorded before implementation on 15 December 2026 at Schema revision `5ca0fde47329aadc6549ead8e54fda2ac4406e40`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.4.4, 3.9, 3.10 and 3.13 for restricted complex types, required particles, skip processing and assertions. Use [XPath 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 3.2, 3.5 and 3.6 for child and descendant paths, comparisons and logical combinations, and [Functions and Operators 2.0, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/) sections 10 and 15 for not and count.

* Retain inherited assertions on restricted sequences. Admit two literal attribute comparisons with a direct child count equal to or greater than zero in the first branch. Preserve literal whitespace.
* For an inline global owner with a single required skip wildcard, accept a singleton or unbounded sequence and an optional negated descendant name test. Match expanded names and preserve skipped elements in document order with untyped values. Limit the document to 64 elements across five levels, including at most 63 skipped descendant values, and the existing per-value string limit. Exclude application attributes and instance type overrides in skipped subtrees. General XPath and unrestricted wildcard composition remain outside this change.

[Original cases](FOLLOWUP73-MANIFEST.json) and [separate controls](FOLLOWUP78-NEXT.json) supply the fixture evidence.

## Local qualification

Unpublished `0.56.0-beta.11.79` matches 24 of the [36 original instances](FOLLOWUP79-REPLAY.json) through both sessions. The remaining 12 return Unsupported. The three new matches are assert_010 and the valid and invalid instances of assert009. Both valid instances passed XML export and typed readback. XML export preserves all 58 elements. Node-data reads verified all 54 skipped elements within three steps of the root. The remaining three leaves are four steps deep and can be verified through XML export.

All [56 controls](FOLLOWUP79-CONTROLS.json) match. They vary the literal pair and count comparison independently and check both wildcard maxima with and without the descendant assertion. The [qualification receipt](FOLLOWUP79-QUALIFICATION.json) records 34,444 passing source tests. The 32,019 public tests also passed against the isolated package. All prior test names and 115 frozen regression outcomes remain, with 36 new checks. The public API is unchanged. Signed beta.11 remains the baseline.

## Attribute assertion diagnostics

The [30 separate probes](FOLLOWUP79-NEXT.json) use a fixed assessment context of 1 January 1970 at midnight UTC with a zero implicit timezone offset. Both sessions match all 15 controls without assertions. The [other 15 results](FOLLOWUP79-NEXT-RESULTS.json) stop at compilation.

For d4_3_15ii11 the original instance supplies 12 December 2000. At the Unix epoch, current-date() le @date would be true. The original invalid expectation requires a later date. Keep the historical replay intact and qualify a separate fixed date after the cutoff alongside before, equal and absent controls. NativeSchemaProvider currently passes the implicit timezone to schema assessment. The assessment instant also needs to reach assertion evaluation.

For d4_3_15ii19 the probes isolate the presence check on an xs:string extension, including absent, empty and nonempty attributes. The original xs:anyAtomicType extension requires separate review.
