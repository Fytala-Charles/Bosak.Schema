# Four-worker placement diagnostic

27 December 2026. Recorded before measuring on 4f6f427358176688d104441f3b17dccc755b1679.
This follows the [steady latency misses](../deployment-run/README.md).
No production or schema semantics change.

Compare the original affinity mask 15 (processors 0 through 3)
with mask 3075 (0, 1, 10 and 11). Windows reports classes 1, 1,
0 and 0 in the original set and class 1 for the comparison set.
Require four distinct physical cores per set. Keep four active
workers in both arms. Run three pairs in AB, BA, AB order using
the same package, seed 349, 120 seconds of warmup and 900 seconds
of measurement per process. Preserve the deadlines, safety stop,
correctness, cancellation and recovery checks.

Reuse the [provisional targets](../deployment-profile/README.md).
Report pooled p95 and p99 separately by placement and input.
Use per-request worker CPU time and processor numbers at the
boundaries to diagnose slow observations. Endpoints do not establish
residency between samples. Record worker CPU separately from elapsed
time. The shared host cannot establish dedicated deployment capacity.
Do not replace previous observations or relax targets.

## Results on 28 December 2026

Both placements met the provisional limits on this shared host.
At [four scheduled requests per second](../deployment-arrivals/README.md),
two workers missed both price limits including queue time. Four
workers met all provisional targets. Test four workers first at this
rate on dedicated hardware, with one active request per session.
The original four-worker run missed five limits on mask 15. That
placement now met all five and had higher throughput than mask 3075.
There is no basis here for requiring a single CPU class.

[Summary](summary.json) and [observations](observations/) cover three
steady intervals per placement. Latency pairs are pooled p95 / p99 in
milliseconds. Requests include the invalid inputs.

| Mask | Requests | Requests/s | Valid price | Three steps | Four steps | Peak MiB |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 15 | 27,095 | 10.027 | 153 / 173 | 1,038 / 1,088 | 1,040 / 1,091 | 84.45 |
| 3075 | 25,590 | 9.469 | 163 / 176 | 1,122 / 1,171 | 1,124 / 1,178 | 85.38 |
| Limit | | | 250 / 500 | 1,500 / 2,000 | 1,500 / 2,000 | 512 |

Four-step p95 ranged from 1,020 to 1,066 ms on mask 15 and
1,114 to 1,129 ms on mask 3075. Median worker CPU time for that
input was 875 and 906 ms respectively. The p95 of elapsed time
minus worker CPU time was 85 and 73 ms. The processor changed
between endpoints for 241 of 2,704 and 305 of 2,556 requests.

Each sample stores the input index, elapsed and thread CPU times
in 100 ns units, then the starting and ending processor numbers.
Windows reports thread kernel and user time in coarse increments.
The difference includes measurement error and can be negative.
It cannot isolate scheduling delay. Neither quantity input exceeded
1,500 ms here, and the original slower run lacks these CPU samples.
The cause of the earlier misses remains unresolved.

Repeat on dedicated hardware with the deployment arrival rate,
queue time, competing CPU load and clock frequencies recorded.
Keep the original limits and compare two and four workers before
raising concurrency. RC promotion remains on hold.

## Reproduction

Run from the repository root with Python 3.10 or later. Offline
verification checks both phases, reconstructs the histograms from
worker samples and compares the complete summary.

```powershell
python -B docs/schema-rc-readiness/deployment-placement/verify.py
python -B docs/schema-rc-readiness/deployment-placement/test_report.py
```

A fresh measurement requires the Windows topology above and the
[original package inputs](../deployment-run/README.md). Use a new
output directory each time. Append `--smoke` for two short checks
that cannot qualify as a full run.

```powershell
python -u -B docs/schema-rc-readiness/deployment-placement/run.py obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release .workload-results/placement350-repeat
python -B docs/schema-rc-readiness/deployment-placement/verify.py .workload-results/placement350-repeat
```
