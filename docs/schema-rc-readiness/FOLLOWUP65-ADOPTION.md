# Suffix inheritance and nested open content

Recorded before implementation on 15 December 2026 on Schema revision `c134c5f586d0b6893ffa5a09c09f883c29e90c1d`.

The [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2, 3.4.4.3 and 3.4.6 cover open content mapping, local validity and derivation. Sections 3.8, 3.9 and 3.10 govern model groups, occurrences, wildcard namespace constraints and processing. Apply the default to an eligible enclosing type while preserving an explicit suffix on its child type. Match a suffix only after the combined inherited and appended particles.

Bound the sequence extension to a disjoint lax suffix, one required unbounded leading anyType particle, optional singleton followers and an optional singleton extension. For nested all extension, require direct atomic members and unrestricted lax suffixes on both types. For default interleave with an explicit strict suffix, limit the inner type to required local integer elements and the outer sequence to one named child. Accept a simple relative namespace token for this default without resolving it against a base URI. Retain the native occurrence, node and value budgets. General open content derivation, arbitrary relative namespaces and general wildcard overlap are outside this extension.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`, [prior replay](FOLLOWUP64-REPLAY.json) and [diagnostic variants](FOLLOWUP64-NEXT.json) are separate from adoption evidence.

## Local qualification

Unpublished package `0.56.0-beta.11.65` matched 24 of the [37 original instances](FOLLOWUP65-REPLAY.json) through both scalar and node sessions. The four gains comprise the valid and invalid open027 documents, valid s3_4_1v07 and invalid s3_4_1ii03. Public readback preserved the extended sequence and the three nested integers. The 13 unsupported instances include one open content, five type alternative and seven key reference cases.

The [qualification receipt](FOLLOWUP65-QUALIFICATION.json) covers 34,032 source tests, including 31,609 public tests repeated against the isolated package. All passed, including 21 new tests. The public API comparison found no changes. Signed beta.11 remains the publication baseline.

The [60 previous controls](FOLLOWUP65-CONTROLS.json) now include assessment of the derived all root and the strict child without an enclosing default. The separate [s3_4_1ii01 variants](FOLLOWUP65-NEXT.json) compare default, explicit and closed enclosing content across five child combinations. Only the closed parent with one or two strict sequence children reached assessment, matching all [eight verdicts](FOLLOWUP65-NEXT-RESULTS.json). The other 52 controls returned Unsupported. Start with the isolated nested all group under a closed parent, then test explicit lax suffixes and default projection separately. These authored controls stay outside the original sample.
