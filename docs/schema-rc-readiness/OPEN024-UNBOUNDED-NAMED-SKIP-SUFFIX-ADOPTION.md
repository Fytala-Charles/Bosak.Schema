# Unbounded leading particle on the named skip suffix base

Recorded before implementation on 14 December 2026 at Schema commit `9f642c8b`. The immutable source is the [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.

Sections 3.9.2 and 3.9.4.2 define particle occurrence bounds and sequence matching. Section 3.4.4.3 defines the suffix boundary. This slice preserves the original unbounded maximum for the first required anyType particle on a sole named skip suffix owner. Its tail consists of optional singleton particles. The existing 16-child open-content assessment budget applies to the complete sequence, including the suffix. Inputs beyond that implementation capacity return Unsupported. Derived restrictions remain outside this checkpoint.

## Replay results

Both facades match all 26 base observations across direct and catalog compilation. Repeated leading children use the same original declaration. The optional tail keeps its original order, and a skipped suffix leaf remains declaration-absent. Both routes assess 16 children and refuse 17, including a case where the suffix makes the total exceed the cap.

Fourteen preflight observations on the isolated original base change from Unsupported to their expected assessments. The unchanged derived fixture remains Unsupported. The broader replay remains at 26 of 35 matches.

[Replay request](OPEN024-UNBOUNDED-NAMED-SKIP-SUFFIX-REQUEST.json) and [replay results](OPEN024-UNBOUNDED-NAMED-SKIP-SUFFIX-REPLAY.json).

## Qualification

The Release build completed with zero warnings and errors. All 33,466 source tests and all 31,050 consumer tests against the exact local 0.56.0-beta.11.31 package passed. The source and package public test inventories match and retain all 31,043 previous test names. All seven frozen reports match byte-for-byte. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](OPEN024-UNBOUNDED-NAMED-SKIP-SUFFIX-QUALIFICATION.json)
