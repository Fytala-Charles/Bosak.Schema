# Sibling count and the cost of checked price reads

16 December 2026. Local diagnostic only. Retain the [original-node basis](../price-pair/BASIS.md) and [pinned price example](../price-beta12/plan.json). Use published Schema 0.56.0-beta.12 and Core 1.86.0. No new specification adoption or changes to validation, ownership or lifetime semantics.

Wrap the existing price in a qualified sequence, always first. Append 0, 1, 4 or 12 unrelated simple siblings under the same schema. Keep the amount, currency, target depth, path and attribute index constant. Require exact EUR 12.50 on both native routes. Reject a malformed sibling and an absent currency without an owner. Check assessment and disposal separately from reading a retained owner. Compare first and warmed reads. Keep one owner at a time.

Use four fresh signed processes with counterbalanced size order. Report per-document medians and caller-thread allocations. In two separate counter processes use the [existing instrumentation](../price-profile/count.py) at the pinned Core revision. Compare all twelve entry counts by route and phase. A flat count does not rule out more work inside a method. Do not mix instrumented timings with signed measurements or interpret workload differences as improvements against the [two-field targets](../price-targets/README.md).
