# Repeated sequences and count assertions in assert004

20 December 2026. Investigation against [draft PR 234](https://github.com/Fytala-Charles/Bosak.Schema/pull/234)
at e3bddb90861fa2bf30f8c3688bdd10fb2a238667. The
[qualified assembly](../local-lax-tail/package-replay.json) reproduces
the 196 frozen results with 76 refusals across 72 groups. This review
changes neither production behavior nor the audit inputs.

## Original cases

The [upstream schema](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/saxonData/Assert/assert004.xsd)
requires at least one inner child. An assertion on outer requires an
even child count. Another assertion limits the number of b descendants
to four within each inner. The original positive case has two inner
children and the negative one has three. Neither contains a b element.
Both sessions refuse compilation before reaching these instance checks.

## Reproduction and observations

The [replay](replay.py) generates 60 schemas. It varies repetition on
the group, on the reference or absent, the two attributes with implicit
types or explicit strings, and the inner count present or absent.
The five outer variants retain the original assertion and Saxon message,
remove just the message, use eq without the message, count a different
name without the message or remove the assertion.

Every schema receives the two original XML instances and 18 probes.
Only the two instances under the original schema keep the upstream
expectations. The remaining rows characterize current behavior.

| Outer assertion | Repetition | Schemas | Compile refusals in case rows | Valid | Invalid | Unsupported at assessment |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| Present | All forms | 48 | 960 | 0 | 0 | 0 |
| Absent | Group or reference | 8 | 0 | 80 | 56 | 24 |
| Absent | Singleton | 4 | 0 | 10 | 66 | 4 |
| Total per session | | 60 | 960 | 90 | 122 | 28 |

Both sessions agreed on all 1,200 rows. With repetition and no outer
assertion both original instances pass, including the three-child case.
With the inner assertion retained, four b descendants in each of two
inner children pass. Five split across two a elements in either owner
fail. Removing the inner assertion admits those five while five a
elements or five b elements in a single a still fail their particle bounds.
The repeated profile refuses a fourth inner or a seventeenth leaf at
assessment. A nested child in b also remains unsupported.

## Compiler findings

Local diagnostics on the pinned assembly identified separate checks.
The verifier checks public outcomes independently of diagnostic wording.

- The [nested schema compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
  recognizes the unbounded singleton group when the sequence is the
  only member. Adding the assertion prevents that path. The ordinary
  sequence reader refuses maxOccurs even with the message removed.
- Moving repetition to the reference still leaves two members. The
  direct root sequence condition no longer enables extended complex
  references, so the [reference compiler](../../../src/Bosak.Schema/Assessment/NativeElementReferences.cs)
  refuses the unbounded occurrence.
- A singleton reference reaches [structural assertion compilation](../../../src/Bosak.Schema/Assessment/NativeStructuralAssertion.cs).
  The original message attribute is refused there. Removing it exposes
  the unsupported child-count expression. Changing = to eq does not
  resolve the refusal. Existing integer parity evaluates a scalar value,
  whereas this assertion counts direct children.

## Recommended implementation

Record the immutable specification revision, relevant sections and
deviations before implementation. Restrict the new path to the recognized
bounded inner series with a single outer count assertion bound to its
actual child name. Treat the original Saxon message as diagnostic metadata.
Preserve existing inner assertions, required x, optional y, minimum one,
three-owner capacity and 16-leaf limit. Check the original group and the
equivalent repeated reference, an unrelated selector, namespace changes,
one through four children and the independent per-owner boundaries.
Verify typed readback and original XML through both public sessions.

## Run locally

Set `$payload` to the [signed replay](../BETA12-PUBLICATION.json)
directory and `$library` to the exact 0.57.0-alpha.25.local Bosak.Schema.dll.
The replay verifies the input and assembly hashes, reproduces the frozen
audit digest and runs the controls in a temporary directory.

```powershell
python -B docs/schema-rc-readiness/assert004-review/test_review.py
python -B docs/schema-rc-readiness/assert004-review/replay.py $payload $library
```
