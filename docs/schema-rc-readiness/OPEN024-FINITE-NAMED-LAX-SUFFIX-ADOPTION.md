# Explicit lax suffix on a finite named sequence

Recorded before implementation on 13 December 2026 at Schema commit `840409fa`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.

Sections 3.4.2 and 3.4.4.3 define explicit suffix content and the required particle prefix. Sections 3.9.4 and 3.10.4.1 govern particle matching and lax wildcard assessment. The bounded named owner reuses the existing inline singleton particle and suffix assessment rules. Required and optional local particles match in sequence order before the wildcard suffix, and the original named type governs the global element.

The admitted shape is a sole global element with a named complex type containing one explicit lax suffix and one finite sequence of disjoint local required or optional singleton anyType particles. Skip processing, unbounded leading particles, and derived restrictions remain outside this checkpoint. The unchanged `open024` fixture still needs those features.

[Original fixture and controls](OPEN024-SUFFIX-RESTRICTION-PREFLIGHT.md)

## Replay results

Both facades match all 16 finite lax suffix observations across direct and catalog compilation. Optional particles can be omitted. A missing required particle, suffix content before the required particle, a local particle after suffix content, an out-of-namespace extra, and a duplicate required particle are Invalid. Both native checks preserve the named governing type and three original local declarations. The foreign suffix element remains declaration-absent under lax assessment.

Eight preflight outcomes change from Unsupported to their expected assessments. Twenty-two skip and eight unbounded lax observations retain Unsupported with more specific diagnostics. The original fixture stays Unsupported on both routes, and the broader replay remains at 26 of 35 matches.

[Replay request](OPEN024-FINITE-NAMED-LAX-SUFFIX-REQUEST.json) and [replay results](OPEN024-FINITE-NAMED-LAX-SUFFIX-REPLAY.json).

## Next checkpoint

Qualify an explicit skip suffix on the same finite named sequence. The existing required local skip particle already has a bounded skip assessment path. Verify that a suffix child matching the wildcard receives no governing declaration, while the namespace constraint and required particle remain enforced. The unbounded leading particle and skip-to-lax derived restriction follow separately.

## Qualification

The Release build completed with zero warnings and errors. All 33,452 source tests and all 31,036 consumer tests against the exact local 0.56.0-beta.11.29 package passed. The source and package public test inventories match and retain all 31,028 previous test names. All five frozen reports match byte-for-byte. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](OPEN024-FINITE-NAMED-LAX-SUFFIX-QUALIFICATION.json)
