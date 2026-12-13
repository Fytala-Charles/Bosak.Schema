# wild082 strict local wildcard adoption

Recorded before implementation on 13 December 2026 at Schema commit
`b746481c`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.10.2 and 3.10.4 govern wildcard namespace mapping and strict
assessment. Section 3.9.4 governs particle validation.

This slice admits the single ##local namespace token in the existing
named strict singleton wildcard sequence profile. The optional prefix
particle and wildcard match retain their original declaration identities.
Strict lookup requires a global declaration with the expanded name.
The profile retains the existing implicit anyType declaration guards.
[Preflight evidence](WILD082-LOOKUP-TABLE-PREFLIGHT.md)

## Replay results

Both routes match all 14 strict lookup observations. The exact package
retains separate original local and global declarations. Lookup rejects
undeclared names, a same-name prefix without a global declaration,
foreign namespaces, and suffix counts outside the singleton interval.

The original wild082 fixture remains Unsupported. Both its catalog
diagnostic and the broader replay now identify the typed-prefix guard.
The broader match count stays at 23 of 35. The gap, earlier and cta0013
replays match byte-for-byte.

[Replay request](WILD082-STRICT-LOCAL-REQUEST.json) and [Replay results](WILD082-STRICT-LOCAL-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,417
source tests and all 31,001 consumer tests against the exact local
0.56.0-beta.11.21 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](WILD082-STRICT-LOCAL-QUALIFICATION.json)
