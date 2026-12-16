# wild082 matching alternative table adoption

Recorded before implementation on 13 December 2026 at Schema commit
`ead2d481`. The immutable XSD 1.1 Structures Recommendation and its
hash are recorded in the [strict local adoption](WILD082-STRICT-LOCAL-ADOPTION.md).
Sections 3.3.4.1 and 3.12.4 govern selection. Section 3.8.6.3 governs
consistency when a strict wildcard overlaps a same-name global element.

The qualified strict ##local sequence admits the original ordered local
and global tables. The two branches use the existing bounded lexical
attribute tests and directly derived string simple-content restrictions.
Comparison checks the ordered compiled tests, target identities and
implicit default type. Quote and spacing differences in this grammar
can compile to the same test. A missing or unequal table at the
overlap is Invalid at compilation.

Assessment selects each position independently and retains its
original local or global declaration and selected governing type.
General XPath predicates and broader table equivalence detection
remain outside this profile.
[Typed global evidence](WILD082-TYPED-GLOBAL-ADOPTION.md)

## Replay results

The unchanged original fixture passes through direct and closed-catalog
compilation in both assessment facades. All 30 replay observations
match, including ten compile-time Invalid outcomes for changed targets,
changed tests, reordered alternatives or an absent table. Exact-package
checks confirm the original local and global declaration identities,
the selected integer and double restrictions, and attribute ownership.

Only wild082 changes in the broader report, which improves from 23 to
24 of 35 matches. The gap, earlier and cta0013 replays match byte-for-byte.

[Replay request](WILD082-ALTERNATIVE-TABLE-REQUEST.json) and [Replay results](WILD082-ALTERNATIVE-TABLE-REPLAY.json)

The Release build completed with zero warnings and errors. All 33,423
source tests and all 31,007 consumer tests against the exact local
0.56.0-beta.11.24 package passed. The source and package public test
inventories match. The public API remains at 55 types and 663 members.

[Qualification receipt](WILD082-ALTERNATIVE-TABLE-QUALIFICATION.json)
