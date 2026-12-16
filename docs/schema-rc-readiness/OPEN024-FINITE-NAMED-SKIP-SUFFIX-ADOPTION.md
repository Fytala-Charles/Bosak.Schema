# Explicit skip suffix on a finite named sequence

Recorded before implementation on 13 December 2026 at Schema commit `f53c0bee`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.

Sections 3.4.4.3 and 3.4.4.4 define suffix ordering and attribution. Section 3.10.4.1 defines wildcard matching and the absence of a governing declaration under skip. The bounded named owner retains its original finite particle prefix and checks each suffix child's expanded name before producing a skipped leaf state. Skip bypasses global declaration lookup.

Admission is limited to the existing finite named suffix owner. Skipped children use the existing bounded text-only leaf representation. Nested skipped subtrees and arbitrary attributes remain outside the profile. The original unbounded base and derived restriction remain separate.

[Original fixture preflight](OPEN024-SUFFIX-RESTRICTION-PREFLIGHT.md)

## Replay results

Both facades match all 20 finite control observations across direct and catalog compilation. The controls include namespace rejection, required-particle failure, an optional particle appearing after the suffix begins, and the existing refusal of skip leaves with child elements or ordinary attributes. A suffix leaf matching the original global root's expanded name has no governing declaration. Both native checks retain the named governing type and local particle attribution on the sequence.

Eight finite skip preflight observations now compile and match expected validity. Fourteen unbounded skip base observations reach the occurrence guard and remain Unsupported. The original fixture remains Unsupported on both routes, and the broader replay remains at 26 of 35 matches.

[Replay request](OPEN024-FINITE-NAMED-SKIP-SUFFIX-REQUEST.json) and [replay results](OPEN024-FINITE-NAMED-SKIP-SUFFIX-REPLAY.json).

## Next checkpoint

Qualify an unbounded leading anyType particle with a finite optional tail and the existing open-content assessment budget. Preserve order and requiredness before assessing the skip suffix. Then assess the derived restriction that narrows the sequence and strengthens processing to lax.

## Qualification

The Release build completed with zero warnings and errors. All 33,459 source tests and all 31,043 consumer tests against the exact local 0.56.0-beta.11.30 package passed. The source and package public test inventories match and retain all 31,036 previous test names. All six frozen reports match byte-for-byte. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](OPEN024-FINITE-NAMED-SKIP-SUFFIX-QUALIFICATION.json)
