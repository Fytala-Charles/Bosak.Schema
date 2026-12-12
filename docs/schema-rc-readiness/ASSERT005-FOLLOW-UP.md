# Inner-owner assertion review and remaining priorities

The local `assert005` checkpoint retains its qualified source and package
identities. All 27 focused package tests passed, including the orders and
SKU consumer controls. The review replay checked the original pair and
refusals for a different axis, a different threshold, a duplicate form and
a nonempty default namespace. Both routes and both facades agree on
all 20 of those observations. No blocking regression was found in the
exercised scope. [Qualification](ASSERT005-ASSERTION-QUALIFICATION.json)

Both facades agree across all 70 follow-up observations. Replayed originals
match the manifest's Git blob and SHA-256 identities. Edited schemas and
authored instances are diagnostic controls.
[Fixture manifest](BETA11-BROADER-SAMPLE-MANIFEST.json) ·
[W3C fixture terms](../expanded-conformance/cohort2/upstream/00COPYRIGHT) ·
[Follow-up request](ASSERT005-FOLLOW-UP-REQUEST.json) ·
[Follow-up replay](ASSERT005-FOLLOW-UP-REPLAY.json)

## Assertion priorities

1. **`d4_3_15v10`.** Removing both assertions leaves the extended-occurrence
   refusal. Making the occurrences finite moves the restriction to a
   different compiler guard. The finite base alone accepts zero and one
   member and rejects five. Adding its attribute-presence assertion
   exposes the attributes-plus-assertions guard. Start by isolating the
   named restriction with finite occurrences and the existing string
   attribute. Then qualify the base and derived assertions independently,
   including a control where the derived expression passes and the
   inherited base assertion fails.
2. **`d4_3_15ii12`.** Finite bounds and removal of assertions still expose
   recursive complex types. Its recursive structure needs a separate
   contract before descendant counts can be isolated.
3. **`vc008`.** The first refusal is version availability preprocessing.
   Treat that requirement separately from the attribute assertion.

## Type-alternative priorities

1. **`cta0015`.** A standalone temporal union accepts the gYearMonth
   control and rejects malformed lexical content. Removing the alternatives,
   using ordinary explicit string attributes, and bounding the reference
   occurrences lets the reduced schema match both original instance
   outcomes. Each of the last two edits alone leaves a separate refusal.
   Qualify finite reference and inherited attribute behavior independently,
   then use a control where selecting the wrong alternative changes validity.
2. **`cta0013`.** Prior isolation exposed reference occurrence after
   removing the inline branch table. It also needs a control proving
   that a non-inheritable attribute leaves the ancestor's inherited value
   available. [Prior replay](ASSERTION-CTA-FOLLOW-UP.md)
3. **`wild082`.** Removing either the wildcard or both alternative tables
   exposes a remaining compiler guard. Removing both admits the local
   simple-content control. Keep wildcard lookup and equivalent type-table
   checks separate.
4. **`s3_12v07`, `s3_12v01`, `s3_12v09`.** Retain these in the frozen
   sample. The original constructor and selection rules, mixed base, and
   repeated mixed address types need dedicated controls.

The broader result remains 18 matches and 17 Unsupported. Proceed first
with the finite named restriction in `d4_3_15v10`. The current orders and
SKU controls supplied no observed blocker that changes the ranking.
