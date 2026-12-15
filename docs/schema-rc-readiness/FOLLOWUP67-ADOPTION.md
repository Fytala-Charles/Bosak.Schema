# Inline extension alternatives on repeated records

Recorded before implementation on 15 December 2026 on Schema revision `c91ad62bee22318cd0bd8a0502a8291cb495a808`.

The [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.12.2 and 3.12.4 govern type alternative mapping and selection. Sections 3.3.4, 3.4.4 and 3.4.6 cover governing types, validation and complex extension. Sections 3.8 and 3.9 cover sequence order and occurrence bounds. Select the inline extension separately for each element by exact equality on its own unqualified string attribute. Retain the named base declaration, its attribute and original particles. Apply appended elements only when selected.

Limit this extension to a single no-namespace record sequence with a required string, optional repeated strings and a required gYear. Allow one lexical test selecting an anonymous direct extension with required string leaves. Retain the 16-value shared assessment ceiling, even for unbounded particles. Exclude general XPath tests, instance type overrides on alternatives, named alternatives and arbitrary extension chains.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30` and [diagnostic variants](FOLLOWUP66-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished package `0.56.0-beta.11.67` matches 27 of the [37 original instances](FOLLOWUP67-REPLAY.json) through both session types. The cta0008 book selects the inline extension. A CD with the same extra fields fails, while the document with those fields only on the book passes. Public readback verified values from all three records and XML export on the valid input.

In the [60 earlier controls](FOLLOWUP67-CONTROLS.json), all 24 base and inline publication cases match, including independently repeated publications and authors. Twelve named extension controls and 24 lexical controls remain unsupported. Three type alternative and seven key reference instances remain unsupported in the separate W3C selection.

The [qualification receipt](FOLLOWUP67-QUALIFICATION.json) covers 34,076 passing source tests. The 31,653 public tests passed again against the isolated package, including 26 new tests. The API comparison found no public changes. Signed beta.11 remains the publication baseline.

## Simple content diagnostics

The [60 new controls](FOLLOWUP67-NEXT.json) compare direct declarations, root extensions, singleton local elements and repeated local elements without alternative selection. All 48 string, decimal, float and double [results](FOLLOWUP67-NEXT-RESULTS.json) match. Three direct anySimpleType cases compile and return Unsupported during assessment. Nine extension cases return Unsupported during compilation. Address these two stages separately before testing exact lexical selection with floating-point restrictions in s3_12v04.
