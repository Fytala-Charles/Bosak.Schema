# Attribute keys on repeated simple-content elements

Recorded before implementation on 16 December 2026 at Schema revision `4545b119b3b83b50d800e477ccd46cab6b85dc3b`.

Apply [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.2, 3.3, 3.4, 3.9 and 3.11 for attribute uses, element references, simple content, occurrences, keys and key references. Apply [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 2.4, 3.3.1, 3.4 and 4.3.6 for lists, string, Name and whitespace.

Limit this extension to an unqualified, flat sequence with one repeated local or referenced string-content declaration. Bind a required atomic attribute key and an optional reference on the same row. Compare assessed string or Name values, including a one-item reference list. Absent references impose no constraint. A present empty or multi-item list cannot equal a single atomic key. Resolve forward references across the complete table. Preserve the 16-row assessment limit. General identity XPath, compound keys and arbitrary list comparisons remain outside this extension.

Use [Id/id022](FOLLOWUP87-MANIFEST.json) and the [192 authored controls](FOLLOWUP91-NEXT.json). Retain previous inputs and results.

## Local qualification

Unpublished `0.56.0-beta.11.92` matches both Id/id022 instances. Direct and catalog sessions accept the singleton list references and reject the multi-item reference. No public API changed.

The [41-instance review](FOLLOWUP87.md) has 25 matches at the Unix epoch and [1 January 2001 UTC](FOLLOWUP92-2001.json). Only assert_034 differs from its original expectation at those dates. At [1 January 2026 UTC](FOLLOWUP92-2026.json), 26 match. All three contexts retain 15 Unsupported. Signed beta.11 matches four. These sample counts do not measure overall conformance.

Both sessions match all [192 identity controls](FOLLOWUP92-IDENTITY.json) from [follow-up 91](FOLLOWUP91-NEXT.json), up from 32. The controls vary local and global rows, finite and unbounded repetition, string and Name values, atomic and list references, and the presence of a key and keyref. The focused tests also cover forward lookup, duplicate normalized keys, absent and empty references, session reuse and the assessment ceiling.

The [qualification receipt](FOLLOWUP92-QUALIFICATION.json) covers 34,761 source tests and an isolated package replay of the same 32,336 public tests. All 151 frozen instances remain green.

## Next investigation

The [80 paired-row controls](FOLLOWUP92-NEXT.json) use separate reference and target elements. They vary declaration order, finite and unbounded repetition, key and unique targets, and direct and descendant selectors. Both sessions [match the 20 unbounded cases with the target declared first](FOLLOWUP92-NEXT-RESULTS.json). The other 60 return Unsupported during compilation.

For idH009, first resolve the target by name when keyref precedes unique. Keep duplicate-name and unresolved-reference checks. Then qualify finite repetition on each sequence particle under the shared assessment limit. Record adoption evidence before changing the compiler.
