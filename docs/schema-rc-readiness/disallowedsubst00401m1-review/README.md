# Transitive substitution and occurrence limits in disallowedsubst00401m1

24 December 2026. Diagnostic review of the [included member package](../elemz021f/package-replay.json)
from c03cf301bd996ecba9c40e04d5eeb2b45e31d781 and the identical
tree at 1e220daac52c22438371ff88e3f9bdee69ae4333.

The [original schema](https://raw.githubusercontent.com/w3c/xsdtests/7bc3365c652a322f3d762021b3879eb92dae7e30/sunData/ElemDecl/disallowedSubst/disallowedSubst00401m/disallowedSubst00401m1.xsd)
requires one or more occurrences of a global Head reference. Member1
affiliates with Head and Member2 affiliates with Member1. All three
omit type. The original instance contains one empty Member2 and the
upstream expectation is valid. Both sessions stop at compilation.

## What the controls isolate

| Change | Result |
| --- | --- |
| Limit the original chain to one, two or sixteen children | The implicit head still fails the simple-type check. Explicit xs:anyType gives the same result. |
| Keep just one affiliation or make both members direct | The same check fails even at one occurrence. |
| Give the first, second or both members xs:string or xs:anyType | All six variants still fail with the original implicit head. |
| Remove affiliations or keep only Head | The implicit and explicit anyType variants accept finite bounds. Both refuse the unbounded reference. |
| Give Head type xs:string and let both members inherit | The original instance validates. Member2 followed by Member1 yields two then one in document order. |
| Compare explicit maximum 16 with unbounded for xs:string | Both accept sixteen. Seventeen is invalid at the explicit maximum and unsupported at the unbounded processing limit. |
| Block substitution on Head for the two-child string chain | Only Head matches. Blocking Member1 instead leaves the observed Head reference results unchanged. |
| Reference Member1 in the two-child string chain | Member1 and Member2 match. Head fails. |
| Remove the intermediate declaration or create a cycle | Both variants are invalid for implicit and string heads. |

The [nested compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
walks affiliation chains and checks for cycles. Its existing implicit
head exception handles one explicit integer member. The original case
also needs the [element reference compiler](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
to admit repeated complex references with substitution members.
The string controls demonstrate the existing traversal and ordered
value behavior. They do not establish anyType declaration identity.

## Next implementation boundary

Qualify a required sequence with one repeated global head reference
and two direct affiliation edges. Preserve the actual declaration for
each occurrence, including mixed head and member input. Test the
inherited type, text-only leaf limits, blocking, missing and cyclic
affiliations and the 16/17 capacity boundary. Keep explicit occurrence
violations distinct from processing limits. This review changes no
engine behavior or specification adoption.

## Replay

The [runner](replay.py) checks the pinned input, package assembly,
dependencies and original audit output. The [receipt](review.json)
records 88 distinct catalogs and 2,288 observations per session.
39 compile, 45 are unsupported and four are invalid. The reused
[reader](../particlesdb006-review/Reads.cs) compares 698 ordered child
values and 265 XML exports per session. The original sample stays at
188/196 with 116 valid matches, 72 invalid matches and eight unsupported
cases.

Use the signed beta.12 replay directory for `$payload` and the qualified
alpha.83.local Bosak.Schema.dll for `$library`.

```powershell
python -B docs/schema-rc-readiness/disallowedsubst00401m1-review/replay.py $payload $library
```
