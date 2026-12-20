# Local key scopes and capacity in idZ006

20 December 2026. **idZ006 remains unsupported at compilation.** Both
public sessions reproduce the 196 outcomes from the [mixed row candidate](../redefined-mixed-key/package-replay.json)
at eb473d66f3b3fa4dd964a916414ec74792d48fcf. This review uses the signed
beta.12 replay inputs at W3C test revision 7bc3365c652a322f3d762021b3879eb92dae7e30.
It extends the [eight-case review](../identity-constraint-review/README.md)
without changing the original inputs, engine or release baseline.

The original instance has 35 elements, six levels including the root and
20 application attributes. It repeats values across sibling containers.
A document-wide uniqueness check would incorrectly reject this instance.

## Which values share a key

The [independent comparison](comparison.json) uses the offline XSD 1.0
validator in libxml2 2.11.9 through lxml 6.1.2. It accepts the original.
The comparisons below change one active key at a time against the same
schema without keys. These are diagnostic results, not native XSD 1.1
verdicts or replacements for W3C expectations.

| Key | Owner and selection | Distinguishing observation |
| --- | --- | --- |
| a | Each a selects its direct a children | The model has no such children. Equal att_a on sibling owners passes. Removing the attribute use requirement admits absent att_a even with this key. |
| bb | Each bs selects its direct b children | Equal att_b within one bs fails. Reusing the value in another bs or a passes. Spaces in the string matter. |
| cc | Each cs directly under a selects its c children | With optional attributes, only this key catches a missing outer att_c. With two children allowed, it rejects equal values in that outer cs. |
| bc | Each cs directly under b selects its c children | The analogous missing and duplicate values fail only in the inner cs. Values can repeat in a different inner cs or on the outer path. |

Both cs particles use csType. Bind each key to its declaring particle
and maintain a separate set for each owner instance. In the unchanged
model c occurs at most once and att_c is required. The optional-attribute
and two-child variants expose key behavior that those rules otherwise mask.

## Independent representation limits

The [native report](review.json) records the first observed exception
from the scalar compiler. Both sessions agree on all 2,500 observations
across 100 schema variants. All 80 variants retaining keys were refused.
Of all 100 variants, 75 hit the guard against inline and named types
coexisting, 19 reached the expanded representation limit and one
reached the extended occurrence restriction. The five compiled variants
were shallow and keyless. They produced 20 valid and 105 invalid results,
all matching the independent comparison. The other 2,375 observations
have no native validity verdict.

| Probe | Native result | What it isolates |
| --- | --- | --- |
| full/single/none | Unsupported | Six levels fail even with every maximum reduced to one. |
| five-level/single/none | Unsupported | Replacing the inner cs container with its leaf still exceeds the ordinary four-level path. |
| shallow/single/none | Valid compilation | Removing the inner branch brings the path to four levels. |
| shallow/14/none | Valid compilation and assessment | One root, one a, four bs with 14 b each, and an outer cs and c total exactly 64 elements. |
| shallow/65-nodes/none | Unsupported | Allowing a second outer c adds one projected element. Even a minimal instance cannot reach assessment. |
| shallow/outer/none | Unsupported | With all inner maxima at one, the unbounded a particle still fails the extended occurrence rule. |

In `NativeNestedSchema.cs`, the named-type branch of `CompileParticles`
treats a local key as inline type content. `NestedBudget` expands
declared maxima before assessment. These are independent blockers.
The existing five-level exception applies to a different shape.
The original's three maxima of 11 multiply, so increasing depth alone
cannot admit it. Removing keys is also insufficient.

## Proposed implementation order

1. Bind only the local child selectors and string attribute fields on
   the declaring element use. Preserve key names and keep the two cs
   uses distinct. Prove the shallow two-owner case first.
2. Bound the exact six-level acyclic shape by actual element and attribute
   counts. Check valid occurrences through 11 and reject 12 as invalid
   when within the budget. A valid document with 64 a elements plus
   its root would exceed a 64-element budget and should be unsupported.
3. Exercise the original in both public sessions, verify the scope
   contrasts and replay all 196 audit outcomes before claiming support.

## Reproduction

Set `$payload` to the signed beta.12 replay directory and `$library`
to the qualified 0.57.0-alpha.38.local Bosak.Schema.dll. Use Python
3.10+ and the .NET 10 SDK. Only the optional comparison needs lxml.

```powershell
python -B docs/schema-rc-readiness/local-key-scope-review/test_review.py
python -B docs/schema-rc-readiness/local-key-scope-review/replay.py $payload $library
python -B docs/schema-rc-readiness/local-key-scope-review/compare.py $payload
```
