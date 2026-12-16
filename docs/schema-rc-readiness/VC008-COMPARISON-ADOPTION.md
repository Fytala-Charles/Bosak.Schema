# Required attribute comparison in vc008

Recorded before implementation on 14 December 2026 against Schema `1ce448f2b1cee9f87d4a376d944edef2f665bb55`.

The [XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) sections 3.2.2, 3.13.4.1 and 4.2.2 govern implicit attribute typing, assertion satisfaction and existing version filtering. [XPath 2.0 second edition](https://www.w3.org/TR/2010/REC-xpath20-20101214/) sections 2.4.2 and 3.5.2 govern atomization and general comparison. Use the [XSD 1.1 Datatypes Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) section 3.3.5 for double conversion. A conversion error or a false comparison fails the assertion.

Limit support to one required unqualified implicit attribute on the existing empty sequence with a second optional implicit attribute. Accept only strict greater-than against one to six ASCII integer digits. Keep the 512-character assertion and 256-character floating lexical limits. Capacity excess remains Unsupported. No typed-value changes or general XPath evaluator are introduced.

The [request](VC008-COMPARISON-REQUEST.json) retains the original schema and two instances at W3C xsdtests `7bc3365c652a322f3d762021b3879eb92dae7e30` and adds six authored instances on each route.

## Qualification

The [preflight](VC008-COMPARISON-PREFLIGHT.json) on local package 0.56.0-beta.11.43 refused all 16 observations at the division grammar. The [candidate replay](VC008-COMPARISON-REPLAY.json) matched all 16 on both facades. The original 304 passes and 204 fails. The boundary 300, 3E2, NaN and bad fail. Values 300.1 and INF pass. The original schema and instance hashes match the frozen manifest.

The Release build had zero warnings and errors. All 33,545 source tests passed, including 2,416 internal tests. The 31,129 public tests also passed against the isolated local package 0.56.0-beta.11.44. The assembly retains its Git-derived informational version 0.56.0-beta.11.47. The source, package, consumer and replay DLL hashes agree. All prior test names remain. Eleven new tests cover both routes and both facades. The API remains at 55 types and 663 members. All nine Core 1.86.0 payloads and both package notice files match their baselines. No publication.

Seven regression replays were byte-identical. Only the two original vc008 rows changed in the broader sample, now 30 of 35. The earlier availability preflight and empty-list replay gained 22 and four expected results respectively. These observations overlap. See the [qualification receipt](VC008-COMPARISON-QUALIFICATION.json) and [remaining cases](WILD074-GAP-REVIEW.md).
