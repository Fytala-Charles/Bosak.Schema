# Inherited integer alternatives on repeated complex owners

Both native catalog facades were exercised using Schema commit `088a9f31030e6529b952ffc807418e9a9f064dc6` and the original W3C `s3_12v11` fixture pinned to `7bc3365c652a322f3d762021b3879eb92dae7e30`. Both assemble the original and refuse it at the root-only CTA owner check. The original XML and schema bytes remain frozen. [Original schema](https://github.com/w3c/xsdtests/blob/7bc3365c652a322f3d762021b3879eb92dae7e30/ibmData/valid/S3_12/s3_12v11.xsd) [Replay input](PROBE-REQUEST.json) [40 observations](PROBE-RESULTS.json)

| Boundary | Measured result |
|---|---|
| Selector owner | Removing inheritance or setting a finite maximum still reaches the owner refusal while the two alternatives remain. The comparisons have yet to run through a native selector. |
| Inheritable integer | Removing the alternatives reaches an unsupported schema attribute. Removing inheritance as well lets ordinary integer-attribute assessment proceed. |
| Complex repetition | With alternatives and inheritance removed, an unbounded Meeting still returns Unsupported. Finite maxima of 2 and 16 compile and assess up to the exact declared maximum. One extra Meeting is Invalid. A finite maximum of 17 reaches the same extended-occurrence refusal as the unbounded form. |
| Leaf type | In finite controls, fixed string, fixed integer, and text-only anyType each assess independently. Fixed integer rejects nonnumeric text, while anyType accepts it even when end-time is 11. The original positive instance alone cannot prove dynamic selection because the finite anyType control also accepts it. |

## Staged implementation

1. Qualify an extended occurrence on the sole supported complex sequence particle. Compute the admission ceiling from the existing node, scalar, depth, and attribute budgets. Preserve the declared maximum and distinguish an exceeded finite schema bound from a valid unbounded instance beyond the native capacity. Verify original particle identity and separate attributes across repetitions.
2. On the finite two-Meeting control first, qualify the immediate-parent inheritable integer attribute and two ordered tests against the exact integer threshold. Use the already assessed parent value and preserve independent Meeting contexts. Qualify values below, at, and above 10, absence, and malformed input. Test branch order separately before admitting broader type tables.
3. Qualify string and integer selection over the existing text-only anyType fallback. Add a nonnumeric leaf above 10 that must fail and an absent-discriminator control that must retain fallback behavior. Verify original declaration, governing and atomic type identity, physical XML export, and absence of inherited attributes in child output. Re-run the unchanged original and frozen replay after the contracts are combined.

Use XSD 1.1 Structures (5 April 2012, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`), sections 3.9 for particles, 3.3.4.1 and 3.3.5.6 for type selection and inheritance, and 3.12.2?3.12.4 for type alternatives and evaluation. Record the exact adopted subset before implementation. This preflight changes no engine behavior. [XSD Structures](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)
