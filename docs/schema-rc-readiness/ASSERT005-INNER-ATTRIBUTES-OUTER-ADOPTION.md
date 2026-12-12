# Implicit inner attributes and bounded outer reference adoption

Recorded before implementation on 12 December 2026 against Schema
`b910b05ffa9ac56866d5cab061a5a5d983f35ad3` and the qualified local
`assert005` inner-sequence checkpoint.
[Baseline qualification](ASSERT005-INNER-SEQUENCE-QUALIFICATION.json)

The immutable source is the [5 April 2012 XSD 1.1 Structures Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/),
SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`.
This slice applies §3.2.2 (attribute mapping), §3.4.4.4 (attribution),
§3.8.4.1.1 (sequence) and §3.9.4.2–3 (particle validity and repetition).

The no-target-namespace inline global owner has one optional local
container particle with maximum four. Each container has the qualified
singleton anyType sequence with effective bounds zero through four.
The owner may declare one required and one optional unconstrained
unqualified local attribute, each implicit or explicitly string-typed.
Implicit attributes retain their declaration and original lexical
value as `xs:anySimpleType` and `xs:untypedAtomic`, respectively.

A separate direct global wrapper may repeat its one required reference
to that owner. The unbounded maximum may be on the reference or on its
singleton sequence. The profile admits up to three inner owners under
the existing 64-node ceiling, with a shared actual ceiling of 16 leaf
values. Leaves on the repeated route must be text-only and carry no
application attributes. The implementation retains source declarations
and does not rewrite either occurrence form. Neither assertion form is
adopted in this slice.

## Local verification

The implicit attributes passed standalone tests on both compilation
routes, including lexical whitespace, optional absence and a missing
required attribute. Separate repetition controls first use explicit
string attributes. The combined controls then exercise implicit types
with both original occurrence forms, three owners, the 16-leaf boundary,
and refusal of a fourth owner, a seventeenth leaf or a nested wildcard
child.

Both facades agree across 74 packaged observations. The candidate now
matches 56 observations, up from 42. The original XML documents are both
Valid when only the assertions are removed from the schema. The original
schemas still reach Unsupported with the assertions present, and their
first diagnostic now identifies the attribute-and-assertion guard.
[Candidate replay](ASSERT005-INNER-ATTRIBUTES-OUTER-REPLAY.json)

The broader sample remains 16 matches out of 35. Only the diagnostic
text on the two original `assert005` rows changed. Earlier and gap-focused
replays remain byte-identical at 747 of 748 and 79 of 79.

The Release build passed with zero warnings. All 33,387 source tests and
30,971 package-only consumer tests passed. The unsigned local package
`0.56.0-beta.11.10` retained all 30,965 preceding consumer test names.
The source build, restored package and replay runner used the same
Schema DLL. The public API and all nine Core 1.86.0 dependencies match the
preceding candidate. [Qualification receipt](ASSERT005-INNER-ATTRIBUTES-OUTER-QUALIFICATION.json)
