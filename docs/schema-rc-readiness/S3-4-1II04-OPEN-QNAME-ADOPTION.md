# s3_4_1ii04 exact open-content exclusion adoption

Recorded before implementation on 13 December 2026 at Schema commit
`cf9df572`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81c9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.10.2 and 3.10.4 govern wildcard name constraints and matching.
Section 3.4.4 governs assessment of the named open-content owner.

The qualified named empty lax interleave owner admits one explicit
`notQName` token. The existing QName parser binds it in the source
namespace context. Matching applies the expanded-name exclusion
before considering global declarations. The excluded child is
Invalid even if a global declaration exists. The same local name in
another namespace remains eligible for lax lookup. Special exclusion
keywords and multiple tokens remain outside this slice.
[Preflight evidence](S3-4-1II04-OPEN-QNAME-PREFLIGHT.md)

## Replay results

Both routes match all 40 observations. The unchanged instance now
returns Invalid. The component checks confirm that a declared global
with the excluded expanded name is rejected inside the open content
while the declaration is valid as a standalone root. An allowed
integer child retains its governing global declaration.

Only s3_4_1ii04 changes in the broader report, which improves from
24 to 25 of 35 matches. The gap, earlier and wild082 replays match
byte-for-byte.

[Replay request](S3-4-1II04-OPEN-QNAME-REQUEST.json) and [Replay results](S3-4-1II04-OPEN-QNAME-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,425
source tests and all 31,009 consumer tests against the exact local
0.56.0-beta.11.25 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](S3-4-1II04-OPEN-QNAME-QUALIFICATION.json)
