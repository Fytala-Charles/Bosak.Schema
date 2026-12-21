# Recursive subtree assertion review

21 December 2026. Diagnostic only. The [ordered suffix candidate](../ordered-attribute-suffixes/README.md)
at 5a5836eb997a3e602ef17aa4d8633335e3c8abf9 and draft PR 263 at
957123611c1bb4ed46895656d0f2dc6b2fd589a8 have identical trees.
The comparison uses the qualified 0.57.0-alpha.55.local package.
No adoption change, new engine behavior or audit reclassification follows.

## Catalog and interpretation

The [IBM test group](../../expanded-conformance/cohort2/upstream/ibmMeta/assertion.testSet#L910-L926)
expects a valid schema and an invalid instance for d4_3_15ii32.
The [schema](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/D4_3_15/d4_3_15ii32.xsd)
and [instance](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/instance_invalid/D4_3_15/d4_3_15ii32.xml)
have comments describing a valid test. Preserve the accepted catalog expectation.

The asserted ele2 element has one attr1 inside its subtree. The whole
document contains two. The verifier checks both counts independently.
A relative path `.//@attr1` would select one attribute. The actual
assertion uses `count(//@attr1) eq 1`.

[XSD 1.1 Structures sections 3.13.1 and 3.13.4.1](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/#cAssertions)
make the asserted element the parentless root and require an error-free
true result. Under [XPath 2.0 section 3.2](https://www.w3.org/TR/2010/REC-xpath20-20101214/#id-path-expressions),
leading `//` on this element raises XPDY0050 because the root must be a
document node. The catalog verdict follows from this error. The test
group's empty-sequence explanation does not distinguish an error from
an empty selection. Counting from the whole document would also reject
this input for the wrong reason.

## Observations

The [replay](verify.py) checks both public sessions and compares their
compile outcomes with the [diagnostic trace](review.json). Each shape
was tried with the absolute expression, the relative expression and
the assertion removed. Only the original recursive absolute variant
keeps the catalog schema byte-for-byte.

| Shape | Absolute | Relative | Assertion removed |
| --- | --- | --- | --- |
| Recursive, four unbounded particles | Occurrence refusal | Occurrence refusal | Occurrence refusal |
| Recursive, four maxima set to one | Recursion refusal | Recursion refusal | Recursion refusal |
| Finite element with one child and optional attribute | Grammar refusal | Grammar refusal | Two valid, wrong child invalid |

These 15 observations across nine schemas isolate compilation limits.
Neither session evaluated the original assertion. The audit stays at
162 matches and 34 unsupported cases. No prior receipt was modified.

## Next implementation boundary

First isolate the finite grammar. Include a relative-path control with
one matching attribute and an absolute-path control comparing against
zero. An error must fail even when an empty sequence would satisfy the
comparison. Separately qualify recursive type binding with explicit
depth, node and occurrence limits, including a valid branch without
ele2 and repeated owners with independent assertion contexts. Preserve
Unsupported for capacity exhaustion. Recheck the original only after
both pieces work together.

## Reproduction

Use the [ordered suffix qualification](../ordered-attribute-suffixes/README.md#reproduction)
to restore the local package and build the test hosts. Set `$payload`
to the signed beta.12 replay directory. From the Schema repository run

```powershell
python -B docs/schema-rc-readiness/recursive-subtree-review/verify.py $payload
```
