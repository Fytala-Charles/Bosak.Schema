# Scheduled arrivals for typed reads

28 December 2026. Protocol recorded before measurement on 25f1d54c.
This diagnostic uses the same [typed workload](../deployment-run/README.md)
and [provisional limits](../deployment-profile/README.md). No schema
semantics or package changes.

Offer four requests per second, about 80% of the earlier two-worker
throughput of 4.99/s. This is a test assumption. Production traffic
and dedicated deployment hardware remain unspecified. Repeat the seed
349 mix every 100 requests in one global stream. Compare two and four
workers on mask 15 in three pairs ordered AB, BA, AB. Each process
warms for 120 seconds and measures 900 seconds with a fresh schedule.
Drain all arrivals in each phase. Preserve recovery, memory and
cancellation checks.

Use a logical FIFO with one slot every 250 ms, independent of service
completion. Time from scheduled arrival to dispatch includes worker
unavailability and Windows wake-up delay. Measure service through
disposal and end-to-end from schedule through disposal. Recovery after
an invalid input occupies its worker outside that request's latency.
Use pooled nearest ranks per input and compare end-to-end p95 and p99
with the original limits. Require 1,000 observations per scored input.
This deterministic stream omits network and upstream service delays.

## Findings

**Test four workers first on dedicated hardware for this arrival rate.**
Two workers missed both price limits in the pooled measurements.
Every one of the 2,302 valid price requests exceeding 250 ms arrived
while both workers were serving earlier requests. None took over
250 ms in service. Four workers met all provisional limits at this
rate. The [earlier four-worker misses](../deployment-run/README.md)
under continuous load remain unresolved. Keep RC promotion on hold.

[Summary](summary.json) and [observations](observations/) cover 10,800
steady arrivals per configuration including invalid inputs. Both
configurations completed every scheduled request. Values below are
milliseconds. Queue and service percentiles are separate distributions
and cannot be added to compute end-to-end percentiles.

| Workers | Input | Count | Queue p95 | Service p95 | End-to-end p95 / p99 | Limits p95 / p99 |
| ---: | --- | ---: | ---: | ---: | ---: | ---: |
| 2 | Valid price | 6,480 | 414.2 | 140.3 | 546 / 661 | 250 / 500 |
| 2 | Three steps | 2,700 | 306.5 | 969.7 | 1,256 / 1,466 | 1,500 / 2,000 |
| 2 | Four steps | 1,080 | 321.1 | 971.1 | 1,250 / 1,487 | 1,500 / 2,000 |
| 4 | Valid price | 6,480 | 14.5 | 132.5 | 144 / 159 | 250 / 500 |
| 4 | Three steps | 2,700 | 14.4 | 926.9 | 934 / 961 | 1,500 / 2,000 |
| 4 | Four steps | 1,080 | 14.5 | 921.2 | 930 / 964 | 1,500 / 2,000 |

Price p95 was 604, 532 and 533 ms with two workers and 144 ms in
each four-worker run. Peak working sets were 73.91 and 79.06 MiB
respectively against a 512 MiB limit. The first two-worker warmup
drained about 7.8 seconds past its scheduled window. Warmup samples
are retained separately. The shared host and repeating arrival order
limit generalization. Repeat with the intended traffic mix, bursts
and queue policy before selecting production concurrency.

## Reproduction

Each array position is a scheduled slot starting at zero. Entries hold
worker number, input index, dispatch and completion. Both timestamps
are in 100 ns units since phase start. The verifier checks FIFO order,
worker overlap, input sequence and latency histograms. It counts
workers occupied at each arrival using half-open service intervals.

Run offline from the repository root with Python 3.10 or later.

```powershell
python -B docs/schema-rc-readiness/deployment-arrivals/test_report.py
python -B docs/schema-rc-readiness/deployment-arrivals/verify.py
```

For a fresh measurement use the [original Windows package inputs](../deployment-run/README.md)
and an unused output directory. Append `--smoke` to the runner for
a short functional test excluded from scoring.

```powershell
python -u -B docs/schema-rc-readiness/deployment-arrivals/run.py obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release .workload-results/arrivals350-repeat
python -B docs/schema-rc-readiness/deployment-arrivals/verify.py .workload-results/arrivals350-repeat
```
