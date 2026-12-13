# Explicit lax interleave with a named empty child

Adopted 13 December 2026 for the disjoint explicit control of `s3_4_1ii02`.

The immutable specification source is the [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2 and 3.4.4 govern open-content mapping and complex-type assessment. Section 3.9.4 governs particle assessment.

An explicit lax interleave wildcard may consume disjoint extra elements on either side of the required local element. The required element retains its declaration and its original named empty complex type. The admitted profile covers a schema with one inline global element owner and one bare named empty complex type, a singleton required local reference to that type, and an eligible disjoint wildcard. Other source shapes, wildcard overlap and schema default-open-content projection are outside this slice.

[Original fixture provenance and preflight](S3-4-1II02-DEFAULT-OPEN-PREFLIGHT.md)

## Replay results

Both facades agree on all 16 disjoint control observations across direct and catalog compilation. Extras before and after the required child are valid. Missing, duplicate, nonempty and extras outside the allowed namespace are Invalid. An ordinary undeclared attribute preserves the existing Unsupported classification. Both native checks retain the local declaration and named type on the required child and report declaration-absent wildcard children.

The explicit overlapping wildcard and the unchanged original schema both return Unsupported on both routes. The preflight replay changes only the six disjoint-control outcomes. The frozen gap, earlier and broader runs remain byte-identical at 79 of 79, 747 of 748 and 25 of 35 matches. The prior QName exclusion replay is also byte-identical.

[Replay request](S3-4-1II02-EXPLICIT-INTERLEAVE-REQUEST.json) and [replay results](S3-4-1II02-EXPLICIT-INTERLEAVE-REPLAY.json).

## Next checkpoint

Qualify explicit overlap with a wildcard that also admits the local child's expanded name. Verify particle attribution while the required slot is available and wildcard attribution after it is satisfied. Include a nonempty first occurrence to detect an incorrect wildcard fallback. Source default projection follows that checkpoint.

## Qualification

The Release build completed with zero warnings and errors. All 33,432 source tests and all 31,016 consumer tests against the exact local 0.56.0-beta.11.26 package passed. The source and package public test inventories match, including all 31,009 previous test names. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](S3-4-1II02-EXPLICIT-INTERLEAVE-QUALIFICATION.json)
