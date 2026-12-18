# Remaining unsupported cases after PR 212

18 December 2026 | [Merged source](https://github.com/Fytala-Charles/Bosak.Schema/commit/7cfb2efcfd4d8bae3ded2e82144b493ce7606a49) | [126 originals](cases.csv) | [Diagnostic copies and controls](copies.csv)

**Investigate an optional sequence containing one required local element.**
mgG007 and mgG008 share identical schema text. Their instances exercise
one child and two children respectively. A bounded experiment could cover
both sides of the occurrence limit. Neither original has gained a verdict.

## Reconciliation

Both public sessions reproduced the [ID package output](../simple-content-id/package-replay.json)
byte for byte. Of 196 original instances, 46 received the expected valid
verdict and 24 the expected invalid verdict. The remaining 126 in 112
groups stopped before assessment, 50 in assembly and 76 in compilation.
The catalog expects 76 valid and 50 invalid instances among them.

Compared with the [previous audit](../after-210/README.md), only ctC001,
ctC008 and ctC012 left the inventory. All other case IDs, expectations,
first refusal stages, codes and messages match. Trace details come from
the earlier inventory. Families count instances by first refusal.

| Family | Instances |
| --- | ---: |
| Particles and occurrences | 32 |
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

The [verifier](replay.py) changes copies of five groups and retains the
six instance documents. Two additional empty instances test the lower
bound. All eight results are separate from the original audit.

| Cases | Change in copies | Both sessions |
| --- | --- | --- |
| mgG007 and mgG008 | Move minOccurs 0 from the sequence to its only child | One child valid, two invalid |
| Empty doc controls | Set the child minimum to 0 or 1 | Valid at 0, invalid at 1 |
| mgJ023 | Replace a one-branch choice with a sequence and move maximum 2 to its child | Two children valid |
| mgN002 | Flatten nested sequences with default bounds | Missing sixth child invalid |
| derivationmethod00102m2 | Widen both int types to integer and add an optional string attribute | t="1" valid, t="x" invalid |

Start with mgG007 and mgG008 because the same single change exposes
both verdicts and the empty control distinguishes optionality. The choice
and flattening copies exercise different group structures. The integer
copy changes both the allowed range and the attribute set. It gives no
evidence for int overflow handling. Defer those changes.

## Proposed experiment

Review [XSD 1.1 Structures REC 2012-04-05](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
sections 3.8.4.3 and 3.9.4.2-3 on sequence and particle acceptance before
implementation. Start with a named no-namespace type used by one global
element. Require a sequence with minimum zero and default maximum one,
containing one directly named local element with default type and bounds.
Keep multi-member sequences, optional children, references, nested groups,
mixed content, defaults and repeated groups outside the change.

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3442-L3464)
already carries singleton bounds for a different owner. Inspect its
[container checks](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs#L3686)
before reusing that path. Moving a bound to a child is a diagnostic
shortcut that would allow incomplete groups if applied across siblings.

Test zero, one and two children, wrong names and namespaces, explicit
child bounds, cancellation, typed reads and extra siblings through both
facades and both creation routes. Replay the 196 originals and all 13
consumer runs. Only mgG007 and mgG008 are proposed gains. Keep signed
beta.12 as the published baseline and RC promotion on hold.

## Reproduction

Set `$request` to the [frozen request](../audit-97/REPLAY.md). From a
Schema checkout with the merged commit and pinned SDK, run the following.

```powershell
python -B docs/schema-rc-readiness/after-212/replay.py $request
```

The verifier exports the merged source and diagnostic into a temporary
directory, checks the request and original output hashes, and compares
both tables. Use `--write` only to regenerate the tables.
