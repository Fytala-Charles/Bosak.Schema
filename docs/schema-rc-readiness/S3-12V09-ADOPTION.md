# Mixed lax sequences with local type alternatives

Recorded before implementation on 15 December 2026 on Schema base `1ce448f2b1cee9f87d4a376d944edef2f665bb55` with the [local s3_12v07 candidate](S3-12V07-QUALIFICATION.json).

The [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/) has SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.3.4, 3.4.2, 3.4.4 and 3.4.6 cover governing types, mixed extension and inherited attribute uses. Sections 3.8.4, 3.8.6.4, 3.9 and 3.10.4 govern sequence attribution and lax assessment. A competing element particle takes priority over a wildcard on each prefix. Sections 3.12.4 and 3.12.6 govern ordered type selection on untyped source attributes. [XSD 1.1 Datatypes](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/) sections 3.3.1, 3.4.17, 4.3.4 and 4.3.5 cover strings, int, patterns and enumeration.

Limit this extension to a named mixed base with an optional lax wildcard and bounded local attributes, direct mixed extensions appending required scalar leaves, and up to two levels of repeated local containers. Select a direct extension by an unqualified attribute equality test, in source order. Keep the declared base as fallback. Retain the existing cap of four lax children, document budgets and explicit refusal of unsupported shapes and instance overrides. No complete XPath or general extension support is implied.

The [request](S3-12V09-REQUEST.json) retains the original W3C xsdtests fixture at `7bc3365c652a322f3d762021b3879eb92dae7e30` and adds separate controls. [Earlier base probes](S3-12V09-BASE-REQUEST.json) isolate wildcard processing from the attributes.

## Results

The [preflight](S3-12V09-PREFLIGHT.json) on local 0.56.0-beta.11.47 refused all 26 observations during compilation. The [candidate replay](S3-12V09-REPLAY.json) matches all 26 through both public facades. Across the direct and catalog routes, eight assessments are valid and eighteen are invalid. The two original observations repeat one upstream instance. The other 24 are authored controls.

The [original component checks](S3-12V09-PROOF.json) verified that all four addresses retain one local declaration. The first uses usaddressType and the other three use canaddressType. The extensions share the original two attribute declarations and retain their mixed base. All eight attribute owner paths and the twelve selected child declarations match their positions. The US ZIP is the integer 75244 and the three Canadian postal values are M1V4K9, L3S3H6 and M3F2W5. The provider registers branch declarations before assessment so that typed reads use the original components.

All [54 base observations](S3-12V09-BASE-CANDIDATE.json) pass, including the 36 wildcard observations that previously refused. The [two-case reductions](S3-12V07-V09-PREFLIGHT-REQUEST.json) gained [14 valid observations](S3-12V09-FOLLOWUP.json) across both routes. The four previous s3_12v07 string-restriction and string-table refusals remain. Overlapping inputs are kept separate.

Only the original s3_12v09 row changed in the [broader replay](S3-12V09-BROADER.json). Both facades now match all 35 selected cases. The gap-focused sample remains 79 of 79. The earlier sample remains 747 of 748 with the [existing notation public identifier discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md). No fixture, expected result or published baseline changed. The samples do not establish overall XSD 1.1 conformance.

## Boundaries

The base contains one optional lax wildcard and up to two optional local string attributes. Each extension appends one to three required local string or integer leaves. The selection table accepts up to four lexical equality tests on one declared unqualified attribute. A missing or unmatched value selects the base, whose attribute facets still apply.

Up to four children can be consumed by the wildcard before the first matching declared particle. The wildcard cannot resume once the extension starts. A smaller schema maximum is enforced as a validity rule. Excess native capacity returns Unsupported. The sequence can repeat over two container levels, with a ceiling of four per level reduced by the nested budget. In the original shape this permits up to three items and four addresses per item, subject to the shared limits of 64 elements, 64 attributes and 16 typed values. The original invoice uses all 16 value slots. Instance type overrides on these owners remain outside this extension.

## Qualification

The Release build completed with zero warnings and errors. All 33,634 source tests passed, including 2,416 internal tests. The 31,218 public tests also passed against the isolated unpublished package 0.56.0-beta.11.48. Both inventories retained every prior test name. The 29 new tests cover mixed content, finite and unbounded wildcard limits, known and unknown declarations, competing particles, inherited attribute constraints, nested selection, typed reads and excluded shapes.

The Git-derived assembly informational version remains 0.56.0-beta.11.47. The source build, archive, consumer and replay DLL hashes agree. The public API remains at 55 types and 663 members. All nine Core 1.86.0 payloads and both package notice files match their baselines. Fifteen previous regression replays remain byte-identical.

Across 24 broader groups, all 58 distinct input paths match the SHA-256 and Git blob identities in the [frozen manifest](BETA11-BROADER-SAMPLE-MANIFEST.json). Compared with the [signed beta.11 replay](BETA11-BROADER-SAMPLE-REPLAY.json), the local package preserves all four matches and now matches the remaining 31 cases. This comparison uses the retained signed results. [Qualification receipt](S3-12V09-QUALIFICATION.json)
