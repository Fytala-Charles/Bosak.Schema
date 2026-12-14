# Owner-local descendant count on a finite nested sequence

Recorded before implementation on 14 December 2026 at Schema commit `0e8afa30`. The immutable sources are the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/), SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`, and the dated [XPath 2.0 Recommendation](https://www.w3.org/TR/2010/REC-xpath20-20101214/) and [Functions and Operators Recommendation](https://www.w3.org/TR/2010/REC-xpath-functions-20101214/).

XSD Structures §3.13.4.1 defines the assertion data model and evaluation. XPath §3.2 and Functions and Operators §15.1.3 govern the path and count. The assertion sees the validated owner subtree. Both `count(//n) eq 1` and `count(.//n) eq 1` count matching expanded names below its element. The bounded profile covers a direct inline root sequence containing a required singleton inline branch with a finite local string leaf. The unprefixed name must resolve to that declaration through the assertion default namespace. Its expanded name differs from the owner element name. Derived-owner scope, inherited assertions, arbitrary expressions and recursion remain outside this checkpoint.

## Replay results

Both facades match all 24 finite-profile observations across direct and catalog compilation. They accept one descendant and reject zero or two under either path form. The qualified namespace control binds the original leaf through the assertion default namespace. The finite baseline controls still match.

Twelve preflight observations move from Unsupported to their expected assessments. Both unchanged original runs still stop at the occurrence guard. The broader sample stays at 27 of 35 matches.

[Replay request](D4-3-15II12-DESCENDANT-COUNT-REQUEST.json) and [replay results](D4-3-15II12-DESCENDANT-COUNT-REPLAY.json).

## Qualification

The Release build completed with zero warnings and errors. All 33,478 source tests and all 31,062 consumer tests against the exact local 0.56.0-beta.11.33 package passed. The source and package public inventories match and retain all 31,056 prior test names. All six frozen replays are byte-identical. The public API remains at 55 types and 663 members. All nine pinned Core payloads and both package notice files match their recorded baselines. The qualification package remains local.

[Qualification receipt](D4-3-15II12-DESCENDANT-COUNT-QUALIFICATION.json)
