# Bounded date assertions

Recorded before implementation on 15 December 2026 on Schema revision `9145d6f47c818625756cb52e323e0ff977322fac`.

- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/#rf-assertions), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`, sections 2.4.1.3, 3.3.9 and 4.3.15 govern union order, dates and assertions.
- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`, section 3.13.4.2 covers the evaluation episode.
- [XPath and XQuery Functions and Operators 2.0, Second Edition, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/), sections 10.4.9 through 10.4.11 define date comparisons. Use the supplied episode timezone for absent offsets. Preserve existing date bound semantics.

Admit a bounded value comparison with a prefixed date constructor, date castability of the value or absent context item, and constructor comparisons where concatenation appends characters that always invalidate the date. False results and dynamic errors reject the current candidate. Keep union fallback in declaration order. Reject unsupported expressions, unresolved constructor bindings and excess work. No general XPath evaluator is introduced.

[Original sample](DELIVERY49-MANIFEST.json), [prior results](DATE-OVERRIDE-REPLAY.json) and [diagnostic variants](DATE-OVERRIDE-NEXT-RESULTS.json) remain separate from the specification pins.

## Supported expressions and limits

A date restriction may carry up to eight effective assertions, including inherited predicates. The expression limit is 512 characters. A date constructor prefix must resolve to the XML Schema namespace in the source document. Literal dates use the existing bounded parser.

- Compare `$value` with a literal date constructor using `lt`, `le`, `eq`, `ne`, `ge` or `gt`. Explicit offsets take precedence over the supplied implicit offset. A mixed comparison outside an assessment episode is unsupported.
- Test `$value castable as xs:date` or `. castable as xs:date`. The latter fails because the context item is absent.
- The admitted constructor over `concat(string($value), suffix)` requires a literal suffix made solely of one or more exclamation marks, question marks or hash signs. Such a suffix always produces an invalid date. Other concatenations are unsupported.
- Derived bounds and enumerations on a base with date assertions remain outside this extension.

## Results

The [independent replay](DATE-ASSERTION-REPLAY.json) matches 27 of 43 originals. Both facades reject assert-simple007 and assert-simple008. For assert_033 the date assertion fails and the last union member accepts the value. The member tests check a date before the threshold, the threshold itself and the original date. Thirteen cases remain unsupported at assembly and three at compilation. No assessed instance has an incorrect validity result.

The [qualification record](DATE-ASSERTION-QUALIFICATION.json) compares local .53 with .52 and signed beta.11. All 33,721 source tests passed, including 31,302 public consumer tests that also passed against the isolated package. The public surface remains at 55 types and 663 members. All 25 retained outputs match .52 byte for byte, including the 35-case gate, the 79-case gap sample and the 747/748 earlier result. The [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) remains open.

## Follow-up diagnostics

[Authored probes](DATE-ASSERTION-NEXT-PROBES.json) and [results](DATE-ASSERTION-PROBE-RESULTS.json) are excluded from conformance counts.

- For name00505m1 the named string root with only a self key still fails compilation. Removing the constraints allows assessment. Review scalar element key ownership before adding the two sibling references.
- For addB050 removing key constraints exposes the repeated complex particle limit. For idZ007 the schema ID, dataset marker, identity constraints and unbounded choice each require separate review.
- Both vc_001 instances match when the lowercase minversion attribute is removed or spelled minVersion. The unchanged originals stay unsupported pending review of the versioning namespace rules.
