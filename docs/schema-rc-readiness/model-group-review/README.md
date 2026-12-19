# Named model groups after PR 225

19 December 2026. [PR 225](https://github.com/Fytala-Charles/Bosak.Schema/pull/225)
merged at f9e7940bba91b04d377cdf9562a5ffcb6444ceb4. The merged tree
matches the [qualified feature revision](../local-implicit-string-attribute/README.md).
The 196-case audit reproduced its recorded output byte for byte. It has
61 expected valid results, 34 expected invalid results and 101 refusals
across 88 groups. This investigation changes no engine behavior.

## Recommendation

Start with **particlesEa009 and particlesEa016**. Each schema defines a
named xs:all group with two required qualified local elements. Its root
uses one group reference. Both original instances supply only a1, so a
successful implementation must compile the schemas and return Invalid
at assessment. Both originals currently stop at compilation.

The [group resolver](../../../src/Bosak.Schema/Assessment/NativeModelGroups.cs)
resolves every definition during setup and requires a sequence. The
[all compiler](../../../src/Bosak.Schema/Assessment/NativeAll.cs) recognizes
a direct xs:all particle. Replacing the reference with its contents and
removing the named definition reaches that compiler. Leaving the unused
definition in place still causes a refusal.

## Results in both sessions

The [replay](replay.py) covers six original observations and 32 synthetic
controls. Inline controls copy occurrence bounds from the reference.
Typed controls give the two local members explicit xs:string types.
Single-occurrence controls deliberately remove the reference bounds.

| Fixture family | Observations | Result |
|---|---:|---|
| particlesEa009 and particlesEa016 | 22 | Both originals, typed named groups and unused definitions were refused. Inline variants compiled and rejected the incomplete instances. |
| particlesEc016 and particlesEc033 | 12 | Named and inline repeated choices were refused even with explicit types. Single inline choices accepted one child and rejected three. |
| particles00203m1 | 4 | Both instances stopped at compilation with either the named or inline nested choice. |

For each untyped inline xs:all control, six additional instances tested
both child orders, empty content, missing a1, a duplicate and an unknown
child. Both orders passed. The other four failed at assessment. The
22 observations above include these twelve additional instances.
The extra global element in particlesEa016 remains in every variant.

## Next implementation boundary

Before changing admission, record the specification revision and affected
sections separately. Investigate a single required reference to an xs:all
definition, preserving the original member declarations and namespace
context. Keep checks for unresolved and cyclic groups, duplicate members,
occurrence bounds and competing particles. Verify element readback in
both orders and retain coverage for unused definitions and existing
sequences. Repeated and nested choice support needs separate review.

## Reproduction

Use the signed beta.12 replay directory for the harness and frozen input.
Supply the Bosak.Schema.dll from the isolated 0.57.0-alpha.15.local
package qualified for PR 225. The verifier checks the [recorded DLL
hash](../local-implicit-string-attribute/package-replay.json) and
[harness and input hashes](../BETA12-PUBLICATION.json) before launch.
It writes only temporary copies. Six verifier tests and two full replays
passed locally. No synthetic result counts toward the frozen audit.

```powershell
python -B docs/schema-rc-readiness/model-group-review/test_model_group_review.py
python -B docs/schema-rc-readiness/model-group-review/replay.py $payload $library
```
