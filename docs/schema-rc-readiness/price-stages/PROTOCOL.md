# Attribution of checks on the first read

16 December 2026. Recorded before instrumentation. Reuse the [first-read workload](../price-first-read/PROTOCOL.md), [pinned price fixture](../price-beta12/plan.json) and [original-node basis](../price-pair/BASIS.md). Diagnostic observation only. No adoption or semantic change.

Build the existing probe with the verified ten beta.12 and Core assemblies. In temporary storage only, rebuild Runtime from Core 6a44484fca7c04e5835dcb6bb30a3abd691fc587 with method counters and cumulative snapshots at the boundaries of lookup, reading the container, capturing, checking stored data, registration, installation and delivery. Keep all guards in place. Separate the single-atomic path within Read from Capture and the surrounding checks. Count calls, not elapsed time.

Require both counter processes to agree, every one of the twelve original counters to match the first-read receipt for each of the 32 calls, and all exclusive intervals to sum to their full per-call totals. Check every boundary is visited once where expected and never on a bypassed branch. Compare both native APIs, fields and four orders. Account for all 1,245 additional CheckFacts calls without assuming a cache miss causes every difference. Do not treat checks as removable on the strength of counts.
