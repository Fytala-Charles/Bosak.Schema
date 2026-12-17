# Review of the six stored validations

16 December 2026. Recorded before the trace. Follow the [original-node basis](../price-pair/BASIS.md), [price fixture](../price-beta12/plan.json) and pinned Core 6a44484fca7c04e5835dcb6bb30a3abd691fc587. Review only. No change to ownership, callback order, cache behavior or specification adoption.

Trace the successful single-cell path in both native APIs with the [existing probe](../price-first-read/Program.cs). In a temporary Runtime build, sample counters at entry and successful exit of each ValidateStored. Label the six call sites from their callers. Observe cache membership checks and guarded issuer calls. Record the order of ownership questions following the last container question within each validation. Distinguish wrapper calls from underlying provider calls.

Require two runs to agree and all twelve original counters to match the first-read receipt on all 32 accesses. Compare intervals inside validations and in the gaps. Verify the [issuer mutation evidence](../price-guard-experiment/issuer-review/README.md) separately. Successful traces establish ordering only. They cannot establish necessity, equivalent failure behavior or safe removal.
