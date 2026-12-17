# Performance targets for a two-field price consumer

16 December 2026 | [Frozen protocol](PROTOCOL.md) | [Calculated limits](targets.json) | [Fresh control](control.json)

Use the [public price example](../price-beta12/README.md) as a repeatable local proxy for a caller that must report currency alongside the amount and total. No production traffic distribution or service deadline was supplied. These proposed thresholds guide experiments only. RC promotion stays paused.

## What counts as an improvement

Preserve both fields, the calculated total, input validation, cancellation, ownership and disposal. Compare each native API with its own unchanged baseline. Either of the following is worth investigating further.

- Reduce median elapsed time by at least **15%** while increasing caller-thread allocations by at most **1%**.
- Reduce median caller-thread allocations by at least **5%** while increasing elapsed time by at most **5%**.

The time threshold exceeds the largest observed deviation from the historical median, about 12%. The allocation threshold saves roughly 32 KiB per document. These are engineering choices. A single control cannot establish a false-positive rate. Use the paired repeat criteria in the protocol for future comparisons.

## Eight documents per batch

Each process alternated EUR 12.50 and USD 3.75. The [consumer](../price-consumer/Program.cs) checked totals of 15.00 and 4.50 respectively. Each batch included eight assessments, 16 reads, output checks and document disposal. The reference pools four processes each from the [first build](../price-consumer/results.json) and [repeat](../price-consumer/repeat.json). The unchanged control used four new processes and verified all ten signed DLL identities on .NET 10.0.11.

| Native API | Reference median ms | Control median ms | Change | Reference bytes | Control bytes |
|---|---:|---:|---:|---:|---:|
| Scalar | 1,257.99 | 1,225.70 | ?2.57% | 5,285,416 | 5,285,448 |
| Node | 1,237.73 | 1,245.09 | +0.59% | 5,278,644 | 5,279,028 |

Neither control met either improvement threshold. For orientation, the time targets on this machine are approximately 1,069 ms for scalar and 1,052 ms for node per batch. The allocation targets are 5,021,145 and 5,014,711 bytes respectively. Compare future builds side by side. These timings exclude compilation and give no per-request tail latency or process memory bound.

The [single-operation prototype](../price-pair/README.md) showed little benefit. Keep separate reads. The [earlier profile](../price-profile/README.md) identified repeated ownership checks. Next, vary the number of unrelated sibling elements while reading the same two fields to test whether that cost grows with document size. Preserve all checks.

## Reproduce

From the Schema root, run the [calculator](targets.py) with Python 3.11 or later to check the recorded control. To collect a fresh control, supply a public Core clone containing the pinned example and a populated NuGet cache as described in the [consumer replay](../price-consumer/README.md). Choose an unused output path.

```powershell
python -B docs/schema-rc-readiness/price-targets/targets.py
python -B docs/schema-rc-readiness/price-consumer/replay.py $core --cache $cache --output fresh-control.json
python -B docs/schema-rc-readiness/price-targets/targets.py fresh-control.json
```

The calculator exits unsuccessfully if the unchanged build meets a target or the workload checks differ. Investigate before relying on those measurements.
