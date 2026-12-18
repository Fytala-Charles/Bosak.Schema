# Remaining unsupported cases after PR 213

18 December 2026 | [Merged source](https://github.com/Fytala-Charles/Bosak.Schema/commit/fb22bdd8a2787c253e0b3aa676afe05a9e846150) | [124 original refusals](cases.csv) | [22 diagnostics](copies.csv)

**Investigate a named xs:int extension with a target namespace and one
optional, unqualified local xs:int attribute.** Two original instances
share this schema. The name of the root element and its type must retain
their namespace while the local attribute stays unqualified. Keep the
existing namespace URI policy and the broader integer profile unchanged.

## Reconciliation

The merged source matched the [qualified package output](../optional-singleton-sequence/package-replay.json)
byte for byte. The two public catalog sessions returned 47 expected valid
and 25 expected invalid verdicts across 196 instances. Of the 124 refusals
in 110 groups, 50 occurred during assembly and 74 during compilation.
The catalog expects 75 valid and 49 invalid instances among them.

Only mgG007 and mgG008 left the [previous inventory](../after-212/README.md).
The verifier checks every remaining case ID, expectation, stage, code and
message. The earlier first-refusal families and trace details are retained.
The family counts measure instances, including repeated uses of one schema.

| First refusal | Instances |
| --- | ---: |
| Particles and occurrences | 30 |
| Identity paths | 19 |
| Catalog composition | 14 |
| Namespace URI policy | 11 |
| Derivation and facets | 9 |
| Attribute type resolution | 8 |
| Wildcards | 8 |
| Declaration structure | 7 |
| Mixed content and alternatives | 7 |
| Assertions and version conditions | 5 |
| Schema attributes | 4 |
| Recursive types | 1 |
| Identity value constraints | 1 |

## Diagnostic evidence

The [replay](replay.py) isolates eleven observations on modified copies
and eleven authored controls. Neither set contributes to the audit totals.
For modified originals, the expected column retains the catalog label.
Changing a name or selector may change the meaning of the schema.

### 1. Integer content and an unqualified attribute

In both derivationmethod00102m2 instances the element contains 123.
The valid instance has t="1" and the invalid one has t="x". The
[existing compiler](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs#L868-L888)
requires an empty target namespace for its [bounded int path](../FOLLOWUP77-ADOPTION.md).
The following copies preserve both declared xs:int types.

| Copy | Result in both sessions |
| --- | --- |
| Replace the relative namespace with an absolute URN in schema and instances | Both still refused at integer extension compilation |
| Remove the target and default namespaces and unprefix the instance root | Valid for 1, invalid for x |
| Omit the attribute or test both signed 32-bit endpoints | All three valid |
| Exceed either attribute bound, overflow element content or qualify the local attribute | All four invalid |

The seven authored controls use the no-namespace copy. They establish the
existing scalar behavior only. The absolute URN copy isolates the
nonempty namespace condition from relative URI handling. This is separate
from the eleven catalog namespace policy refusals. The earlier diagnostic
widened the integer types and added an attribute. This comparison avoids
both changes.

Before an implementation, record the specification pins for type and
attribute namespace mapping, integer bounds and assessment. Limit the
experiment to a single named root type, a direct xs:int base and a single
optional local xs:int attribute. Keep global references, inline restrictions,
repeated owners and qualified attributes outside the new admission. Test
relative and absolute namespaces, incorrect root namespaces, prefix changes,
absent and qualified attributes, overflow, typed reads, export and cancellation
through both creation routes and sessions. Replay the originals and the 13
consumer runs. Only the two derivationmethod00102m2 verdicts are proposed.

### 2. A choice with one repeated alternative

For mgJ023, moving the maximum of two from the choice to its only required
child preserved the choice and gave the expected valid result. Authored
copies accepted one and two children and rejected zero and three.
The [choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs#L217-L246)
already supports a bounded member maximum. Consider this one-case candidate
separately. Moving an outer bound to several alternatives would lose mixed
orders such as a followed by b.

### 3. Identity paths

Removing the descendant step from the unprefixed uid selectors in idF001,
idL001 and idL002 left all three blocked during assembly. Qualifying the
t selector with myNS in idF027, idF028 and idF035 let idF027 return Valid.
The other two stopped at reference occurrence limits. A prefixed selector
can select different nodes. These probes cannot establish the validity
of the original paths or justify a general selector rewrite.

## Reproduce

From the repository root, set `$request` to the [frozen input](../audit-97/REPLAY.md)
and use the pinned SDK with the merged commit available.

```powershell
python -B docs/schema-rc-readiness/after-213/replay.py $request
```

The verifier exports the merged source and diagnostic to a temporary
directory, checks the frozen input and output hashes and compares both
tables. Use `--write` only to regenerate them. Signed beta.12 remains
the published baseline. Keep RC promotion on hold.
