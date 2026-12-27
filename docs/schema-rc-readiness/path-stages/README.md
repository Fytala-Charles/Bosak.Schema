# Stored-value validation timings

27 December 2026. Recorded before instrumentation at
b6a8aba089906b6758f4fb642e0cd0a3125bbdfa. No production code,
schema interpretation or public API changes. Use Core
6a44484fca7c04e5835dcb6bb30a3abd691fc587 and the six sites
from the [guard study](../../native-guard-study/README.md).
Keep every check in order. Insert site labels and stopwatch probes
only into a temporary Runtime built from that revision.

Repeat the [four-step client](../path-reads/README.md) on both routes
in both directions with the candidate Schema assembly. Time the
ValidateStored body separately at each site. Require all six sites in
order for each completed read, including warmups and recovery.
Exclude warmups, pre-cancellation and recovery from timing summaries.
Report first and immediate repeat observations separately. Use the
unmodified package measurements as context. Instrumentation and JIT
variation limit comparison across builds.

## Results

The [initial run](initial.json) checked the order and total inventory
of validations. The [repeat](results.json) also checked the count
before and after each successful read, outside the read timer. Both
runs used four fresh processes on .NET 10.0.11 with workstation GC.
Each run measured 56 documents, 1,568 reads and 9,408 timed validation
bodies after excluding warmups and recovery. Each row below describes
392 reads from the repeat.

| Route | Access | Median read ms | Median outside the six bodies ms | Share inside the six bodies |
| --- | --- | ---: | ---: | ---: |
| Scalar | First | 72.205 | 22.883 | 68.38% |
| Scalar | Repeat | 51.149 | 1.851 | 96.36% |
| Node | First | 69.938 | 22.205 | 68.31% |
| Node | Repeat | 49.716 | 1.806 | 96.36% |

Shares use summed ticks across reads. The remainder is calculated
per read before taking its median. Site medians in milliseconds follow.

| Validation site | Scalar first | Scalar repeat | Node first | Node repeat |
| --- | ---: | ---: | ---: | ---: |
| Selected group | 8.295 | 8.252 | 7.964 | 7.962 |
| Before installation | 8.255 | 8.216 | 8.001 | 7.983 |
| After installation | 8.182 | 8.273 | 8.009 | 7.971 |
| Count | 8.236 | 8.165 | 7.988 | 7.969 |
| Transport | 8.288 | 8.229 | 7.946 | 7.963 |
| Final check | 8.238 | 8.223 | 7.991 | 8.005 |

The initial shares ranged from 67.92% to 68.29% on first reads and
96.39% to 96.47% on repeats. The lower repeat time came mainly from
work outside these bodies. The timings do not identify which part of
that work changed. No single site dominated. The earlier guard study
showed that each of the 54 ownership inquiries can stop delivery.
Keep the six validations and all cancellation and lifetime checks.
These timings do not estimate removable work or set production limits.

## Reproduction

From the repository root, recompute both tables with
`python -B docs/schema-rc-readiness/path-stages/measure.py`.
After route and access, each line gives six site medians in execution
order, the median remainder, median read and aggregate percentage.
The verifier rejected reordered site labels, a changed Schema hash,
a missing timestamp, an impossible elapsed time and missing
cancellation evidence in temporary copies.

The [runner](measure.py) requires a Core checkout containing the pinned
commit, the [retained package folders](../path-memory/README.md#reproduction),
Python and a .NET 10 SDK. Use a fresh output filename. The runner
builds the instrumented Runtime and client in a temporary directory.
It verifies the other assemblies before each child launch.

```powershell
python -u -B docs/schema-rc-readiness/path-stages/measure.py --core ../.. --control obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --candidate obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --save obj/path349-stages-new.json
```

Each process stores elapsed stopwatch ticks in groups of six in
execution order. Two warmup documents precede 14 measured documents.
Each contains 14 first/repeat pairs and one successful recovery read.
The client checks the original cancellation token and XML export
on every document. All timing probes are confined to the diagnostic.
