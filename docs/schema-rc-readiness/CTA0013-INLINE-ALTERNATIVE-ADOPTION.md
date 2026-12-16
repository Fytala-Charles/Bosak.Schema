# cta0013 finite inline alternatives adoption

Recorded before implementation on 13 December 2026 at Schema commit
`33651279`. The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81c9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
Sections 3.3.4.1 and 3.12.2 describe selected types and the explicit
default. Section 3.3.4.4 governs validation with the selected type.

The bounded three-declaration reference graph admits the two original
inline chapter branches and the final xs:error alternative. A physical
chapter attribute selects the first matching branch. Each branch retains
its original local child and optional attribute declarations. The
default rejects absent or unrecognized values. The finite control uses
ordinary explicit string attributes on the two reference owners.
Inheritance on those owners and either unbounded reference require
separate qualification.
[Preflight evidence](CTA0013-REFERENCE-ALTERNATIVE-PREFLIGHT.md)

## Replay results

Both compilation routes match the 30 finite assessment observations.
The first focused run exposed missing registration of the selected
anonymous type in the component provider. The provider now registers
each compiled branch and its original local declarations. The exact
package checks the selected type identity, original chapter and child
declarations, and each original attribute's anySimpleType and
untypedAtomic facts.

The two unchanged original fixtures reach the unbounded reference
guard. The finite original-attribute control exposes the remaining
attribute type or inheritance guard. Both broader sample outcomes stay
Unsupported and only their diagnostics change. The gap, earlier and
cta0015 replays are byte-for-byte unchanged.

[Replay request](CTA0013-INLINE-ALTERNATIVE-REQUEST.json) and [Replay results](CTA0013-INLINE-ALTERNATIVE-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,411
source tests and all 30,995 consumer tests against the exact local
0.56.0-beta.11.18 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](CTA0013-INLINE-ALTERNATIVE-QUALIFICATION.json)
