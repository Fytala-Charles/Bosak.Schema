# Native node workload qualification

27 December 2026 | [Summary](summary.json) | [Observations](observations/) | [Protocol](../deployment-profile/README.md)

**The provisional four-worker latency target failed.** The initial
recommendation was to start deployment testing with two workers.
At two workers the mixed typed workload delivered 4.99 requests per
second and met every steady latency target. Four workers raised
throughput to 7.47 requests per second, but price p95 and both
quantity percentiles exceeded their limits. Keep RC promotion on hold.

The [four-worker placement repeat](../deployment-placement/README.md)
met the provisional limits on both CPU sets across 52,685 steady
requests. The earlier slowdown remains unexplained.

At [four scheduled requests per second](../deployment-arrivals/README.md),
two workers missed both price limits including queue time. Four
workers met all provisional targets. Test four workers first at this
rate on dedicated hardware, with one active request per session.

## Steady typed workload

Values are milliseconds per request. Percentiles pool observations at
each worker count. Each quantity request assesses the document, reads
14 checked integers, verifies the XML export and disposes the document.
A valid price request assesses the document, checks the amount and
currency, then disposes it. Invalid requests contribute to throughput
and have separate latency histograms.

| Workers | Runs | Requests | Requests/s | Price p95 / p99 | Three steps p95 / p99 | Four steps p95 / p99 |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 5 | 11,227 | 2.49 | 160 / 202 | 1,105 / 1,359 | 1,076 / 1,265 |
| 2 | 3 | 13,477 | 4.99 | 156 / 208 | 1,078 / 1,438 | 1,074 / 1,347 |
| 4 | 3 | 20,180 | 7.47 | **329** / 399 | **2,237 / 2,716** | **2,172 / 2,672** |
| Limits | | | | 250 / 500 | 1,500 / 2,000 | 1,500 / 2,000 |

All three four-worker repetitions exceeded the fourth-index p95
limit individually, at 2,470, 1,999 and 1,951 ms. The three-step
case also missed its pooled targets. These observations cannot isolate
path depth, scheduling or shared-host load as a cause.

A [separate comparison](observations/shared/) at two workers removed
the fourth-index requests. In default, enabled, enabled, default order,
each run had two minutes of warmup and 15 minutes of measurement.
Pooled three-step p95 / p99 was 1,028 / 1,148 ms by default and
946 / 978 ms when enabled. Both met the targets. Treat the difference
as descriptive.

## Validation only

Each level had three repetitions. The table shows the largest p95
and p99 across the six individual classes, including expected invalid
responses. All classes met the 10 / 25 ms provisional limits. Inputs
were in-memory strings, with schema construction outside the timed
region. Throughput includes an untimed valid recovery assessment after
each invalid request, which takes time but adds no request to the count.

| Workers | Requests/s | Worst p95 ms | Worst p99 ms | Peak working set MiB |
| ---: | ---: | ---: | ---: | ---: |
| 1 | 97,415 | 0.021 | 0.034 | 82.14 |
| 2 | 165,764 | 0.024 | 0.069 | 82.90 |
| 4 | 260,700 | 0.025 | 0.238 | 85.24 |

The separate [byte-boundary control](byte-check.json) passed the
existing smoke limits. The 64 KiB decimal workload recorded 8.29 ms
warm p95. The [fixture check](../deployment-profile/README.md)
also reproduced all 48 native outcomes across both APIs and settings.
Capacity refusals do not enter the latency results.

## Cold start, burst and soak

Ten fresh processes gave median startup to client readiness of
76.0 ms, combined price and quantity session creation of 188.4 ms,
and first typed price request of 279.3 ms. Startup uses parent polling
at approximately two milliseconds. Session creation includes JIT work.

The eight-worker, five-minute burst completed 2,712 requests at
8.98 requests/s. Four-step p95 reached 3,076 ms. The same process
then completed 70,455 requests at 9.78 requests/s over two hours
using four active workers. Four-step soak p95 / p99 was 1,074 / 1,280 ms.
The favorable soak result does not override the earlier steady misses.

- The burst and soak process peaked at 101.70 MiB working set, below
  the 512 MiB limit. Maximum sampled managed memory was 35.58 MiB.
- First and last 15-minute median working sets were 80.617 and
  93.031 MiB. Growth was 12.414 MiB against a 32 MiB limit.
- No worker crashed or exceeded the request deadline. All 114 primary
  and 16 comparison cancellation probes preserved token identity and
  allowed reuse. No forced collections were requested.

## Test conditions and interpretation

The local run used the [reviewed package](../four-step-paths/package-replay.json)
with source and tests matching merged main
`a1554345d824dc3dd28ae31ec062cbe3162a7338`. The client ran on Windows
10.0.26300, .NET 10.0.11, workstation GC, SDK 10.0.301 and an Intel
Core Ultra 9 285HX. The shared host has 24 logical processors and about
95 GiB RAM. Process affinity mask 15 selected the first four logical
processors. The runner set DOTNET_PROCESSOR_COUNT to four and checked
the process peak against the 1 GiB safety stop. No 8 GiB VM boundary
was imposed. The load client has no child processes.

One dedicated worker owns one session per schema. Each has at most
one request in flight. There is no external queue, network time or
open-loop arrival schedule. The closed-loop results include scheduling
delays within each request and cannot predict queue growth under a
fixed arrival rate. The scalar API, Saxon and Altova were outside the
sustained run. Production traffic and hardware remain unqualified.

The seed-349 input cycle used 60 valid prices, five invalid prices,
25 three-step and ten four-step documents. Worker offsets staggered
the cycle. Each steady repetition ran 120 seconds of warmup and
900 seconds of measurement, draining in-flight work. The runner added
two single-worker typed repetitions to reach 1,000 four-step samples.
Typed latency targets apply to valid requests. The summary leaves p99
empty for classes with fewer than 1,000 observations. Histograms use
upper bounds of one microsecond through 25 ms and one millisecond
thereafter. The last bin saturates at 10,025 ms. A request over
30 seconds fails the run. The report retains each phase maximum.

## Reproduction

Run from the Schema root. A verified report can still contain missed
targets. Check `localPass` and the per-level `misses` in the summary.

```powershell
python -B docs/schema-rc-readiness/deployment-run/verify.py
python -B docs/schema-rc-readiness/deployment-run/test_report.py
```

For fresh measurements on Windows, use the [retained package folders](../path-memory/README.md#reproduction),
Python 3.10+ and .NET 10. Choose new output names. Run the two commands
sequentially and allow several hours. Append `--smoke` to the first
command for a short functional check only. Pass its full-run output
directory to verify.py with the shared comparison in a shared subfolder.

```powershell
python -u -B docs/schema-rc-readiness/deployment-run/run.py obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release .workload-results/native350-repeat
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -u -B docs/schema-rc-readiness/deployment-run/shared.py obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release .workload-results/native350-repeat/shared
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/deployment-run/verify.py .workload-results/native350-repeat
```

Recheck on dedicated deployment hardware with representative arrivals
and CPU placement before raising concurrency or proposing a release.
Keep the agreed latency limits fixed for that comparison.
