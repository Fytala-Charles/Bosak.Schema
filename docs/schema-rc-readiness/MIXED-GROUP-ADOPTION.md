# Mixed choices in a closed XML attribute catalog

Recorded before implementation on 15 December 2026 on Schema base `2abdacdf0f61cddf5706c722dbf1cd36424b5ec7`. The [previous qualification](RECURSIVE-ID-QUALIFICATION.json) predates the commit.

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.2 through 3.9 cover implicit attribute types, ID binding, global references, mixed types, group declarations, choices and particle occurrences. Sections 4.2.5, 4.2.6 and F.2 govern group replacement and imported namespaces. The [5 April 2012 XSD 1.1 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) has SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`. Sections 3.4.2, 3.4.8 and 4.3.5 govern token, ID and whitespace handling.

The [21 March 2017 XDM 3.1 Recommendation](https://www.w3.org/TR/2017/REC-xpath-datamodel-31-20170321/) has SHA-256 `a157e098f0de2fefd81ce95bb934762ff5a1f616a4745854f0340d177082acd3`. Sections 3.3.1.1 and 3.3.1.2 govern typed values. Retain mixed descendant text, original node ownership, global declaration identity and untypedAtomic values for implicit anySimpleType attributes.

Limit admission to one closed XML attribute library shared by an entry and its direct override target. Permit one group replacement, acyclic choice groups of global references, named repeated mixed choices, deterministic element-only sequences, and empty restrictions of anyType. Retain bounded depth, element, attribute and scalar budgets. Reject wider schema graphs, unsupported instance type changes and ambiguous models. No general XML namespace import or arbitrary XSD 1.1 coverage is implied.

The [original request](DELIVERY49-REQUEST.json) uses w3c/xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`. The [prior replay](RECURSIVE-ID-REPLAY.json) and [diagnostic variants](RECURSIVE-ID-NEXT-RESULTS.json) precede implementation.

## Local qualification

The unpublished 0.56.0-beta.11.60 [qualification receipt](MIXED-GROUP-QUALIFICATION.json) covers 33,867 source tests including 31,444 public tests repeated against the package. All passed. Public API comparisons with .59 and signed beta.11 retain 55 types and 663 members. The 33 Python release controls and 22 Node source-run controls passed locally. No registry publication was performed.

Both sessions match all 43 [unchanged cases](MIXED-GROUP-REPLAY.json) across 30 groups. SHA-256 and Git blob identities match the [manifest](DELIVERY49-MANIFEST.json) for all 82 distinct schema and instance paths. Only over030 changed from .59. The original expected-valid document now compiles and assesses successfully. The 35-case and 79-case samples remain green. The earlier sample retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

| Sample feature | Matching cases |
|---|---:|
| Override | 11 of 11 |
| Assertion | 8 of 8 |
| Explicit timezone | 7 of 7 |
| Default attributes | 10 of 10 |
| Key reference | 7 of 7 |

The [24 authored controls](MIXED-GROUP-CONTROLS.json) and [results](MIXED-GROUP-RESULTS.json) are separate from the original sample. They check recursive inline choices, element order, empty content, XML ID uniqueness, removal of xml:lang, mixed aggregate text and capacity boundaries. An independent native test confirms shared declaration identity across relative imports and recursive references.

The supported model uses acyclic groups, deterministic disjoint names, bounded recursive element references, a single replacement and an explicit shared XML namespace library. It does not admit arbitrary XML imports, cyclic group definitions, general schema overrides or arbitrary instance type changes. The exploratory sample is now a regression set. Further evaluation should use separate inputs.
