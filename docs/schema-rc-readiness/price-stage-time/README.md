# Timing first and repeated price reads

16 December 2026 | [Protocol](PROTOCOL.md) | [First round](results.json) | [Reversed starting order](repeat.json)

**Shared validation and delivery took the most time.** On all 128 timed first accesses that portion took longer than reading the typed container. Within the first-access work, validating the atomic item accounted for roughly half the time spent reading the container. Cache installation took only a few microseconds. The [earlier call counts](../price-stages/README.md) correctly identified the largest first-access cost. They do not establish which checks could safely change.

## Median milliseconds per first access

Each round includes 64 timed first reads across the two native APIs and both fields. The table shows separate medians. Indented components are included in their parent, and medians need not add up.

| Interval | Round 1 | Round 2 |
|---|---:|---:|
| Complete control read | 80.11 | 91.08 |
| Complete timed read | 77.68 | 91.15 |
| Through lookup | 1.88 | 2.12 |
| Work unique to first access | 22.78 | 26.17 |
| ? Read typed container | 21.67 | 25.02 |
| ? Within container read, validate atomic item | 11.96 | 14.03 |
| ? Capture | 1.01 | 1.16 |
| ? Guard following capture | 0.055 | 0.060 |
| Stored validation through delivery and return | 53.07 | 62.33 |
| ? Cache installation | 0.0051 | 0.0054 |

The shared portion also took 53.33 and 61.54 ms on repeats. On first access the six intervals containing ValidateStored each had medians between 8.83 and 9.10 ms in round one and 10.10 and 10.41 ms in round two. These intervals include surrounding work. The first-access cost is concentrated in reading the container before capture.

## Control and uncertainty

The [consumer](Program.cs) timed the same public calls in both builds. A fresh process ran each build for each of four paired orders per round. Each process measured 32 accesses after warm-up. Every output matched EUR 12.50, and both invalid cases were refused. All 256 instrumented calls reconciled exactly in Stopwatch ticks. The control had no internal probes. Both builds used Runtime compiled from the same pinned source against the other nine verified DLLs. The original signed Runtime was replaced in both temporary copies.

The table reports the median of four paired percentage differences with the pair range in parentheses. Positive values mean the timed build took longer. Ratios of the pooled medians above need not match these paired statistics.

| Access | Round 1 change % | Round 2 change % |
|---|---:|---:|
| Scalar first | ?6.29 (?17.36 to ?2.75) | +6.11 (?8.46 to +27.15) |
| Node first | ?2.59 (?3.00 to +13.49) | ?1.84 (?5.70 to +5.67) |
| Scalar repeat | ?0.66 (?8.67 to +1.03) | +4.42 (?4.72 to +19.89) |
| Node repeat | ?2.50 (?3.13 to +11.35) | ?3.16 (?6.95 to +8.04) |

Scalar first reads crossed the proposed 5% tolerance in both directions. Reversing the starting order preserved the stage ranking while the complete control median rose from 80.11 to 91.08 ms. Process variation prevents a precise estimate of instrumentation overhead. No correction was subtracted. Use the measurements to prioritize investigation only. They do not qualify a performance change against the [local targets](../price-targets/README.md).

The next review should map the six shared validation calls to the intervening provider callbacks and lifetime checks. Keep every guard in place while checking what each protects. The [issuer review](../price-guard-experiment/issuer-review/README.md) already showed that removing checks can return stale data.

## Replay

From the public Schema checkout use Python 3.11 or later, .NET 10, a public Core clone containing the [pinned revision](../price-beta12/plan.json) and the populated package cache. Use new output paths.

```powershell
$study = "docs/schema-rc-readiness/price-stage-time"
python -B "$study/replay.py" $core --cache $cache --output fresh.json
python -B "$study/replay.py" $core --cache $cache --reverse --output reverse.json
python -B "$study/summarize.py" fresh.json
python -B "$study/summarize.py" reverse.json
```

The [runner](replay.py) checks the original ten DLL identities before [building both Runtime variants](build.py). The [calculator](summarize.py) verifies paired field orders, bypassed boundaries and tick reconciliation, then computes stage sums per read before aggregation. Timestamp resets and diagnostic field collection occur outside each timed interval. The raw receipts retain every boundary and both Runtime hashes.
