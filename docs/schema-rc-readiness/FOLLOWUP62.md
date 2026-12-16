# Date overrides, string assertions and float alternatives

15 December 2026

Both public sessions now match ten of the [37 frozen cases](FOLLOWUP61-MANIFEST.json). All six gains came from cases that previously returned Unsupported. The [new replay](FOLLOWUP62-REPLAY.json) preserves the four [earlier matches](FOLLOWUP61-REPLAY.json). All 27 remaining cases returned Unsupported in both sessions. No inputs or expectations changed.

| Category | Cases | Signed beta.11 matches | .61 matches | .62 matches |
|---|---:|---:|---:|---:|
| Override | 6 | 0 | 1 | 3 |
| Assertion | 7 | 1 | 1 | 4 |
| Type alternative | 8 | 0 | 0 | 1 |
| Open content | 8 | 0 | 1 | 1 |
| Key reference | 8 | 1 | 1 | 1 |

## What changed

- Both over010 instances now use the replacement date assertion. The [date adoption record](DATE-TYPE-ADOPTION.md) describes the scope. The [15 diagnostic results](FOLLOWUP62-OVER010-RESULTS.json) show that the explicit constructor preserves the date value. Fixed thresholds reject dates before or at the boundary and accept later dates. The two forms that call current-date remain unsupported when active.
- d4_3_15ii22 and d4_3_15ii24 fail their absolute path assertions because simple assertions have no context item. assert_005 evaluates a negated prefix test and a Unicode codepoint length bound.
- s3_12ii03 selects a restriction by comparing two float attribute constructors. The first pair compares equal after conversion and the instance fails the selected enumeration. The [assertion and alternative adoption record](FOLLOWUP-ASSERTIONS-ADOPTION.md) documents the grammar limits. Tests also cover rounding, NaN, infinity, signed zero, malformed input, missing attributes and mixed constructor refusal.

## Qualification and release scope

The [local .62 receipt](FOLLOWUP62-QUALIFICATION.json) covers 2,423 internal and 31,519 public tests. The same 31,519 public tests passed against the isolated package, including 31 additions. The Release build had no warnings or errors. All 33 Python and 22 Node workflow tests passed. API comparisons with .61 and signed beta.11 retain 55 types and 663 members. The 35, 43 and 79-case selections remain green. The 748-case replay retains its [single notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md).

Keep signed beta.11 as the public baseline. The new matches support these bounded changes only. No package was published.

## Next investigations

The [28 diagnostic inputs](FOLLOWUP62-NEXT.json) and [results](FOLLOWUP62-NEXT-RESULTS.json) are separate from conformance counts.

1. For assert_013, the two local integer assertions together accept 400 and reject 401 and 500. Keeping the parent comparison alone still produces a decimal lexical diagnostic during compilation. Investigate binding of the child name and integer comparison.
2. For over005, flattening the date attribute replacement still leaves the repeated untyped child unsupported. An explicit string child allows the valid and invalid attribute examples to separate. Preserve the untyped declaration in the original case.
3. For vc_007, correcting the case of the version attribute or removing the condition exposes the same integer extension attribute limitation. Review version handling and extension support separately.
