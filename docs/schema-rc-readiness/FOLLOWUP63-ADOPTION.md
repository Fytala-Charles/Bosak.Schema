# Integer child comparisons, attribute replacement and Boolean type selection

Recorded before implementation on 15 December 2026 on Schema revision `baa11164e55ad636d734e64de71210f367a00263`.

- [XSD 1.1 Structures, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`, sections 3.2 through 3.4 for declarations and simple content, 3.12.4 through 3.12.6 for alternatives, 3.13 for assertions, 4.2.2 for conditional inclusion and 4.2.5 and F.2 for override transformation.
- [XSD 1.1 Datatypes, 5 April 2012](https://www.w3.org/TR/2012/REC-xmlschema11-2-20120405/), SHA-256 `cc2ae20cdeab02600c73fd13f1cc31dbbdd61f62aa455026fa84388b540443b8`, sections 3.3.2, 3.3.9, 3.4 and 4.3.15 for Boolean, date, integer subtypes and assertion facets.
- [XPath 2.0, Second Edition, 14 December 2010](https://www.w3.org/TR/2010/REC-xpath20-20101214/), sections 3.2, 3.5.1 and 3.10 for child selection, value comparisons and casts.

Bound the parent comparison to a required singleton integer child and integer literal. Preserve independent local assertions and exact integer values. Admit a single matching global date attribute replacement in a closed same-namespace catalog. Keep the repeated untyped child as anyType under the existing assessment limits. For a positiveInteger root admit a Boolean attribute cast selecting a named simple-content extension with an integer assertion and an explicit error fallback. Treat unknown versioning metadata on alternatives and complex types as extension metadata without an optional warning. Keep all six recognized version controls case-sensitive. No general XPath evaluation or unrestricted composition.

The [fixture manifest](FOLLOWUP61-MANIFEST.json) at W3C xsdtests revision `7bc3365c652a322f3d762021b3879eb92dae7e30`, [prior replay](FOLLOWUP62-REPLAY.json) and [diagnostic variants](FOLLOWUP62-NEXT.json) are separate from adoption evidence.

The initial full run showed that admitting direct built-in integer children would change the M2C3-58 exclusion. Limit this extension to an anonymous integer restriction. Direct built-in and named integer child comparisons remain outside this extension.

## Local qualification

The [unchanged 37-case selection](FOLLOWUP61-MANIFEST.json) now has 15 matches in the [local replay](FOLLOWUP63-REPLAY.json). All ten earlier matches remain. Both public sessions report Unsupported on the other 22 cases and agree on every verdict. The [signed beta.11 comparison](FOLLOWUP61-SIGNED-FOLLOWUP61.json) retains two matches.

| Category | Cases | .62 matches | .63 matches |
|---|---:|---:|---:|
| Override | 6 | 3 | 5 |
| Assertion | 7 | 4 | 5 |
| Type alternative | 8 | 1 | 3 |
| Open content | 8 | 1 | 1 |
| Key reference | 8 | 1 | 1 |

The [28 prior diagnostic cases](FOLLOWUP62-NEXT.json) now all compile and give the [expected outcomes](FOLLOWUP63-CONTROLS.json). They remain separate from the original selection.

- assert_013 checks the integer child after its own parity and upper-bound assertions. Tests vary the parent threshold independently. The final implementation preserves the original M2C3-58 refusal without changing the historical fixture.
- over005 replaces the matching global attribute by name and kind. The repeated local element retains its implicit anyType. The required date reference rejects a missing value or invalid date.
- vc_007 has lower-case `vc:minversion` metadata. The recognized `vc:minVersion` spelling retains its version semantics. The selected extension enforces positive integer and parity constraints independently. Missing, malformed and false selectors reach the explicit error alternative. Instance type overrides remain unsupported.

A separate public package caller read the three new valid instances through both session types. The results preserved the child integer 400, the date attribute 2001-01-01, and the root integer 300 with its true Boolean attribute.

The [qualification receipt](FOLLOWUP63-QUALIFICATION.json) covers 2,423 internal and 31,551 public source tests. The same 31,551 public tests passed against the isolated package. All 32 additions and 70 existing integer tests passed together. API comparisons against .62 and signed beta.11 retained 55 public types and 663 members. All 33 Python and 22 Node workflow tests passed. The 35, 43 and 79-case selections remain green. The 748-case replay retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md). Signed beta.11 remains the release baseline. No release was published.

## Further investigation

The [30 additional probes](FOLLOWUP63-NEXT.json) and [results](FOLLOWUP63-NEXT-RESULTS.json) isolate three remaining groups. They are diagnostic variants and do not change the original counts.

1. In over007, the inline sequence accepts a nested section and rejects a trailing foot. With the same sequence behind a model group, recursion is unsupported. Review reference identity and the unused replacement separately.
2. In assert-simple006, the union accepts both date and dateTime when the assertion is removed. The date-only variant still refuses the string prefix expression. Check typed lexical conversion and assertion evaluation on union members.
3. In open008, the closed all group refuses a member maximum of two. A single occurrence compiles, and a sequence with interleave accepts the extra allowed element. Separate unordered occurrence accounting from open content.
