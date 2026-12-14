# open024 named suffix restriction

Recorded before implementation on 14 December 2026 at Schema commit `2fa5d0c6`. The immutable source is the [5 April 2012 XML Schema 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.

Sections 3.4.4.3 and 3.4.6 govern suffix assessment and complex-type restriction. Section 3.9.4.2 governs sequence matching, and section 3.10.6 governs wildcard subset and processing strength. The derived sequence keeps one required occurrence of the original leading particle name and type, drops the optional tail, and uses a finite namespace subset with lax processing over the skip base. The derived governing type retains its original base identity.

Admission is limited to one named skip base with the previously qualified unbounded leading particle and optional finite tail, one named restriction with a singleton particle and an explicit lax suffix, and one global owner. General particle restriction and arbitrary wildcard comparison remain outside this checkpoint.

## Replay results

Both facades agree across all 16 observations. The two unchanged original runs return Valid. Instance controls reject repeated or missing leading particles, removed optional tail particles and suffix elements outside the namespace constraint. Both widening the wildcard namespace set and replacing the leading element name return Invalid at schema compilation.

The broader sample improves from 26 to 27 of 35 matches. The gap-focused and earlier replays remain at 79 of 79 and 747 of 748. The remaining broader cases are Unsupported.

[Replay request](OPEN024-SUFFIX-RESTRICTION-REQUEST.json) and [replay results](OPEN024-SUFFIX-RESTRICTION-REPLAY.json).

## Next checkpoint

The remaining `d4_3_15ii12` assertion case first reaches the occurrence guard. Its source combines recursive references through `rootType`, unbounded optional particles, and descendant-count assertions on base and extended types. Use the original case and isolated controls to distinguish the occurrence and recursion requirements from assertion scope and inheritance.

## Qualification

The Release build completed with zero warnings and errors. All 33,472 source tests and all 31,056 consumer tests against the exact local 0.56.0-beta.11.32 package passed. The source and package public inventories match and retain all 31,050 prior test names. Both native identity checks confirm the original base type link, required particle and declaration-absent lax suffix leaves. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](OPEN024-SUFFIX-RESTRICTION-QUALIFICATION.json)
