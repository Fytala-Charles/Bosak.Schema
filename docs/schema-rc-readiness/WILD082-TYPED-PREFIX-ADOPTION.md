# wild082 typed local prefix adoption

Recorded before implementation on 13 December 2026 at Schema commit
`7ac6f96a`. The immutable XSD 1.1 Structures Recommendation and its
hash are recorded in the [strict local adoption](WILD082-STRICT-LOCAL-ADOPTION.md).
Sections 3.3.2, 3.3.4, 3.4.4 and 3.9.4 govern the local declaration,
its governing type, and its required occurrence in the sequence.

The named strict ##local sequence in a no-target-namespace schema
admits a required singleton local declaration of the original
string simple-content shape with one optional integer attribute.
Assessment retains the local declaration, named complex type,
string content and original integer attribute use. The strict suffix
continues to require an implicit anyType global declaration.
Local and global alternative tables require separate qualification.
[Preflight evidence](WILD082-LOOKUP-TABLE-PREFLIGHT.md)

## Replay results

Both routes match all 14 typed-prefix and standalone typed-global
observations. The exact package retains the original named prefix type,
lexical string, integer attribute declaration, and distinct implicit
global suffix declaration. The typed global control compiles and
reaches the existing wildcard dispatch refusal. The standalone
restricted global type accepts 93.7 and rejects malformed double text.
The corresponding wildcard inputs both return Unsupported.

The unchanged original schema still stops at the local alternatives.
The gap, earlier, broader, cta0013 and strict local lookup replays match
byte-for-byte.

[Replay request](WILD082-TYPED-PREFIX-REQUEST.json) and [Replay results](WILD082-TYPED-PREFIX-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,419
source tests and all 31,003 consumer tests against the exact local
0.56.0-beta.11.22 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](WILD082-TYPED-PREFIX-QUALIFICATION.json)
