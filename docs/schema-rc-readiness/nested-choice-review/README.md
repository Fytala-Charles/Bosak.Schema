# Nested typed choices after PR 227

19 December 2026. [PR 227](https://github.com/Fytala-Charles/Bosak.Schema/pull/227)
merged at 46050ca7750920e7ada7dbe0e142fe7a6beeebf3. The merged tree
matches the [qualified repeated choice revision](../repeated-named-choice/README.md).
The 196-case audit reproduced its recorded output byte for byte. It has
63 expected valid results, 36 expected invalid results and 97 refusals
across 84 groups. This investigation changes no engine behavior.

## Finding

Both original MGroup/particles00203m1 cases still stop at compilation.
Their schema references G1 once. Its outer choice contains two inner
choices. The first selects either date (xs:date) or marked (xs:boolean).
The second contains num (xs:int). All occurrences default to one.
The qualified root a uses the relative namespace particles. Its local
children are unqualified.

Removing only the group reference or only the inner choices left the
schemas unsupported. With both changes, the original scalar types and
namespace worked. Both sessions accepted the supplied date and rejected
the instance containing marked followed by num. Changing to an absolute
namespace or replacing the three types with xs:string did not expand
the set of schemas that compiled.

## Evidence

The [replay](replay.py) crosses four independent changes to the frozen
schema. It compares named and inline placement, nested and flat choices,
relative and absolute namespaces, and original and string types. Each
of the 16 variants runs the two supplied instances and twelve controls.
Both public sessions agreed on all 224 observations.

| Placement and shape | Schema variants | Unsupported | Valid | Invalid |
|---|---:|---:|---:|---:|
| Named nested | 4 | 56 | 0 | 0 |
| Named flat | 4 | 56 | 0 | 0 |
| Inline nested | 4 | 56 | 0 | 0 |
| Inline flat with original types | 2 | 0 | 8 | 20 |
| Inline flat with string types | 2 | 0 | 14 | 14 |

Each flat inline variant rejected missing, unknown, qualified, duplicate
and mixed children. Only the string variants accepted 2001-02-29 as date
text, yes as boolean text and 2147483648 as integer text. The typed
variants accepted a leap date, boolean 1 and the minimum 32-bit integer.
These synthetic outcomes do not count as frozen audit gains.

## Recommended implementation

Record immutable specification adoption before changing admission.
Keep this path separate from the repeated implicit choice profile.
The [named group compiler](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
currently binds qualified implicit members with a repeated reference.
The [ordinary choice compiler](../../../src/Bosak.Schema/Assessment/NativeChoice.cs)
requires direct alternatives and can already resolve these scalar types.

Start with a single required reference and one level of nested choices
whose particles all occur exactly once. Bind the original local declarations
in source order, preserving their namespace context and type identity.
Reject competing expanded names. Keep the existing namespace policy.
Test all three typed values, original-node readback, both supplied
instances, duplicate and mixed selections, optional or repeated inner
groups and depth limits. Preserve ordinary and repeated choices.

## Reproduction

Use the signed beta.12 replay folder and the Bosak.Schema.dll from
0.57.0-alpha.17.local qualified for PR 227. The verifier checks the
[recorded DLL hash](../repeated-named-choice/package-replay.json) and
[harness and input hashes](../BETA12-PUBLICATION.json) before launch.
It uses temporary copies. Five verifier tests and two full replays passed.

```powershell
python -B docs/schema-rc-readiness/nested-choice-review/test_nested_review.py
python -B docs/schema-rc-readiness/nested-choice-review/replay.py $payload $library
```
