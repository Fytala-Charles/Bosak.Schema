# Compound uniqueness follow-up

The pinned W3C test set contains 13 cases. The two qualified single-field unique cases and the three compound unique cases all use the same prefixed direct child selector. The other eight cases use key or keyref with descendant selectors. None supplies `xpathDefaultNamespace`, so expanding selector namespace syntax would leave all eleven cases outside the qualified profile. [Pinned W3C test metadata](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmMeta/xpathDefaultNSonKeyKeyRefUnique.testSet)

The three compound originals and their controls were replayed through both native facades using the verified integer uniqueness build at `5fd6b3ab`. The requests retain the exact upstream schema and instance text and the receipt records the file and assembly hashes. [Probe requests](COMPOUND-PROBE-REQUEST.json) [24 observations](COMPOUND-PROBE-RESULTS.json)

| Original case | First compile refusal | Isolated result |
| --- | --- | --- |
| `s3_11_2v02i` | Attributes on a named integer simple-content extension | Both removing unique and bounding the sequence leave the attribute refusal. |
| `s3_11_2ii02i` | Extended occurrence of a named simple-content particle | With a finite maximum and no constraint, both facades validate the otherwise unchanged duplicate instance. Restoring unique exposes the compound constraint gap. |
| `s3_11_2ii03i` | Attributes on a named integer simple-content extension | Both removing unique and bounding the sequence leave the attribute refusal. |

## Next implementation contract

1. Qualify named integer simple-content extension with the two optional local attributes used by the originals, one built-in integer and one built-in string. Verify independent typed reads and original declaration identity through a finite occurrence control.
2. Qualify bounded processing of the original sole unbounded named simple-content particle. Account for the root and every selected child and attribute under the existing document budgets.
3. Qualify ordered two-field tuples for the admitted child selector, first with two attribute fields and then with one attribute and the integer self value. Compare typed values and omit a tuple when a field is absent. Use the original positive and duplicate cases together with lexical aliases and distinct tuples.

This preflight changes no engine behavior. Each implementation slice needs its own adoption record against the immutable specification revision. [XSD 1.1 Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
