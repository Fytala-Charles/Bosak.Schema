# wild082 typed global wildcard dispatch adoption

Recorded before implementation on 13 December 2026 at Schema commit
`a019a63c`. The immutable XSD 1.1 Structures Recommendation and its
hash are recorded in the [strict local adoption](WILD082-STRICT-LOCAL-ADOPTION.md).
Sections 3.10.4 and 3.3.4 govern strict declaration lookup and
assessment using the matched declaration's type.

The qualified strict ##local sequence may dispatch its same-name
suffix to a global declaration with the prefix's named string
simple-content type or an admitted direct restriction of that type.
The global declaration, governing type and original attribute use
are retained. The suffix's own content assertions still apply.
The original local and global type tables remain a separate slice.
[Typed prefix evidence](WILD082-TYPED-PREFIX-ADOPTION.md)

## Replay results

Both routes match all 26 assessment observations within scope. The
table-free original document passes. The matched direct restriction
rejects malformed double content and an invalid integer attribute.
Internal assessment confirms the global declaration, governing
restriction, original attribute owner and separate typed local prefix.

The unchanged original schema still stops at the local alternatives.
The different-name typed suffix remains Unsupported. The gap, earlier,
broader and cta0013 replays match byte-for-byte. The typed-prefix replay
changes only the six prior typed-global dispatch refusals.

[Replay request](WILD082-TYPED-GLOBAL-REQUEST.json) and [Replay results](WILD082-TYPED-GLOBAL-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,421
source tests and all 31,005 consumer tests against the exact local
0.56.0-beta.11.23 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](WILD082-TYPED-GLOBAL-QUALIFICATION.json)
