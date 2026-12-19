# Wildcard namespaces and identity constraints after PR 229

19 December 2026. [PR 229](https://github.com/Fytala-Charles/Bosak.Schema/pull/229)
merged at f817f218d8b2ac7180503cc2068fcfc2a1feb689. The merge tree
matches the [qualified fixed integer branch](../fixed-integer-attribute-group/README.md).
The frozen audit reproduced its recorded digest with 65 expected valid
results, 38 expected invalid results and 93 refusals across 81 groups.

**Start with Wildcard/nsconstraint00302m1.** Changing only the two
namespace names consistently in the schema and instances enables both
assessments. Zone/zone301 has two independent compilation barriers.

## Inventory

The [replay](replay.py) scans all schema documents in groups refused at
compilation. It finds xs:any or xs:anyAttribute in 18 groups covering 24
cases, and xs:key, xs:keyref or xs:unique in 12 groups covering 14 cases.
These counts identify syntax present in the documents. Other features
can cause refusal. The experiments below isolate two groups with a
positive and a negative original each.

## Attribute wildcard

The original empty type has a skip wildcard listing ns_test1 and ns_test2.
The positive instance uses both. The negative uses the target namespace
for date, which is outside the list even though a global date exists.
The [wildcard parser](../../../src/Bosak.Schema/Assessment/NativeStrictAttributeWildcard.cs)
limits relative names to selected owners and a single token. The
[empty owner](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs)
does not enable that exception.

Ten variants cross namespace spelling and list size with presence or
absence of the global date. Each has two original-derived cases and
seven probes covering omission, each namespace, foreign and local
attributes, case differences and mixed allowed and forbidden names.
The one-entry variant excludes the second namespace, so the original
two-attribute instance must then fail.

| Namespace list | Variants | Valid | Invalid | Refused at compile |
| --- | ---: | ---: | ---: | ---: |
| One or two absolute names | 4 | 12 | 24 | 0 |
| One or two relative names | 4 | 0 | 0 | 36 |
| Absolute then relative | 2 | 0 | 0 | 18 |

Both public sessions agree. Removing the global date never changes the
outcome. For the next implementation, review and pin the specification
for namespace constraints before changing the empty owner's skip path.
Test exact, case-sensitive membership without resolving names against a
base URI. Preserve current limits, reserved tokens and other owner modes.
Recheck both original cases and all 196 results.

## Duration identity

Zone/zone301 compares a target of P1DT5H with references including
PT29H0M0.000S and P01DT300M. A difference of 0.001 seconds must fail.
The sequence requires one target followed by one or more references.

The 27 variants cross xs:dayTimeDuration, xs:integer and xs:string with
three constraint sets and three occurrence limits. The duration variants
retain both original instances. Expectations change when removing the
reference check or reducing the allowed number of children. Additional
probes cover repeated equal values, mismatches, missing children and
malformed numeric or duration values.

| Sequence and constraints | Variants | Valid | Invalid | Refused at compile |
| --- | ---: | ---: | ---: | ---: |
| Maximum one or two, no constraints | 6 | 18 | 14 | 0 |
| Unbounded, no constraints | 3 | 0 | 0 | 16 |
| Key alone or key with reference, all maxima | 18 | 0 | 0 | 96 |

First isolate unbounded local scalar repetition under the existing
assessment budget. Then qualify key selection and typed reference
equality separately. The current refusals occur before equality can
be evaluated. The bounded controls give no evidence of a duration
comparison defect.

## Reproduction

Use the signed beta.12 replay folder and the qualified 0.57.0-alpha.19.local
Bosak.Schema.dll. The verifier checks the [input and harness pins](../BETA12-PUBLICATION.json),
[DLL and output hashes](../fixed-integer-attribute-group/package-replay.json)
and both sessions for every control. It works in a temporary directory.
The four verifier tests can also run without the payload.

```powershell
python -B docs/schema-rc-readiness/wildcard-identity-review/test_review.py
python -B docs/schema-rc-readiness/wildcard-identity-review/replay.py $payload $library
```

This investigation changes no engine behavior, frozen inputs or adoption
records. Signed beta.12 remains the release baseline. RC promotion stays on hold.
