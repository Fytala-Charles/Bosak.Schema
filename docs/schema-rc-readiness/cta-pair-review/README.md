# Conditional type assignment in cta0002 and cta0044

20 December 2026. Investigation against [draft PR 235](https://github.com/Fytala-Charles/Bosak.Schema/pull/235)
at 480a885da745534dab40a3004eb9deb9b75b3a4a. The [candidate receipt](../repeated-inner-count/package-replay.json)
reproduces all 196 frozen results. The four original CTA cases still
refuse compilation. The candidate has 74 refusals across 71 groups.
No engine or upstream fixture changed.

## What the controls establish

The [replay](replay.py) checks 210 schemas with 12 instances each.
Only the four original cases on the two unchanged schemas retain their
upstream expectations. Every other row is a diagnostic probe, including
the original XML under a modified schema. In particular, removing a
wrapper or changing a namespace may leave the original document root
unmatched. The ten generated instances per variant use the selected root
and namespace. Both sessions agree on every row.

| Family | Schemas | Compiled | Compile refusals in case rows | Valid | Invalid |
| --- | ---: | ---: | ---: | ---: | ---: |
| cta0002 | 128 | 20 | 1,296 | 128 | 112 |
| cta0044 | 72 | 6 | 792 | 58 | 14 |
| Additional reductions across both families | 10 | 6 | 48 | 28 | 44 |
| Total per session | 210 | 32 | 2,136 | 214 | 170 |

Local diagnostics identified the first refusal on each path. The
verifier checks public outcomes independently of diagnostic wording.

## Qualified numeric selector

The [cta0002 schema](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/saxonData/CTA/cta0002.xsd)
has three messages in each original instance. The last is empty. A
qualified min of 1 selects a type requiring at least one decimal e,
while 0 allows the empty message. The two earlier messages demonstrate
that the selected type can vary between siblings.

The controls vary the wrapper between unbounded, maximum three,
singleton and absent. They use decimal or string children with unbounded
or singleton maxima, an enumerated or plain integer attribute, and four
declaration forms. Those forms select the restriction dynamically,
retain it unused, select it statically or remove it entirely.

- All 96 variants retaining the restriction refuse compilation, even
  when the alternative is removed. The [sequence restriction reader](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
  expects singleton string particles on this path. Reducing the particles
  to that shape exposes the requirement for one optional unqualified
  Boolean attribute.
- Without the restriction, all direct and singleton-wrapper forms compile.
  The original qualified enumeration accepts 0, 1 and 01, rejects 2 and
  rejects an unqualified min. An empty message with min 1 now passes
  because the selector is absent.
- The wrapper capped at three compiles only with singleton children.
  With unbounded children it exceeds the nested representation budget.
  The unbounded wrapper still refuses the complex reference even with
  singleton children.

## String switch and prohibited attribute

The [cta0044 schema](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/saxonData/CTA/cta0044.xsd)
selects between two restrictions of aType. The t branch permits r.
The f branch prohibits it. Each original instance supplies r and the
child corresponding to its switch. The assertion in the schema comment
is inactive.

The controls vary the wrapper, namespace settings, use of r, and dynamic
or static selection. The original relative XPath default abc fails the
[namespace check](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs)
even with only the base type. Removing the default, using ##targetNamespace
or moving to an absolute namespace admits the base-only schema in both
wrapper forms. With the original target and wrapper, both original
instances then pass because neither branch constrains r.

All 48 variants retaining restrictions after the namespace check still
refuse compilation. The sequence restriction reader expects a single
sequence inside the restriction. Explicit attributes follow that
sequence in both original derived types. Allowing r in the f branch
alone does not remove this obstacle.

## Supported comparison point

Five additional reductions per family remove the wrapper and reduce the
content to singleton strings. The switch case retains only the t branch
and removes the explicit derived attributes. A base with two attributes
still refuses. So does the numeric case with one unqualified integer.
Using one unqualified Boolean and keeping an equality comparison reaches
the [global alternative compiler](../../../src/Bosak.Schema/Assessment/NativeNestedSchema.cs)
but fails its selector grammar.

With a Boolean cast instead, both reduced schemas compile. True and 1
require a child, while false, 0 and absence allow empty content. Static
base and restricted types provide independent controls. These reductions
exercise the existing Boolean implementation and do not establish
either original comparison.

## Recommended sequence

Record the immutable specification revision and deviations before
implementation. Start with cta0002 on a direct message. Bind the qualified
integer and its enumeration to the optional-to-required decimal sequence
restriction. Check the static types before enabling the numeric selector.
Then test per-message selection, aggregate capacity, typed reads and
original XML under the repeated wrapper. Keep cta0044 separate. Resolve
the relative XPath default within its supported scope, then qualify
attribute inheritance and prohibition on each static branch before
enabling the two string tests and fallback.

## Reproduction

Set `$payload` to the [signed replay](../BETA12-PUBLICATION.json) directory
and `$library` to the exact 0.57.0-alpha.26.local Bosak.Schema.dll.
The replay verifies the frozen input, binary hashes and audit digest
before running the controls in a temporary directory.

```powershell
python -B docs/schema-rc-readiness/cta-pair-review/test_review.py
python -B docs/schema-rc-readiness/cta-pair-review/replay.py $payload $library
```
