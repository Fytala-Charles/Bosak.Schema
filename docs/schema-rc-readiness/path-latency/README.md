# Matched path latency for ADR-065

27 December 2026. Recorded before measurement at
08159603cf784ed2bcdb2a80a2a2bfeb5c0dfe3d. This diagnostic reuses
the [verified binaries](../path-memory/README.md) and existing
quantity model. No engine behavior or specification adoption changes.

Hold the quantity tree at 18 elements including the root, three bundles
and 14 integer leaves. At three steps, one bundle is an empty sibling
after the populated subtree. At four steps it wraps the leaves. Check
all 14 typed values and the exact XML export on every iteration.
Measure assessment, all reads, export and disposal in one warmed session.
Exclude session creation and input construction. Use a single live
document and no forced collections.

Compare the cancellation control, candidate default and enabled
three-step cases on identical XML, then the enabled four-step case.
Run each on both routes in four fresh processes per combination,
rotating configuration order and alternating route order. Each process
warms up five times and measures 30 iterations. Report pooled median
and nearest-rank p95 per combination. Keep all samples. The shape
change can affect assessment and export as well as lookup. These are
local observations with no production latency threshold.

## Results

The [raw observations](results.json) cover 32 processes on .NET
10.0.11 with workstation GC. Each row pools 120 measured documents.
Values are milliseconds per document. The read column includes
checking all 14 returned integers. The total includes assessment,
reads, export with XML comparison and disposal.

| Package | Steps | Route | Median total | p95 total | Median reads |
| --- | ---: | --- | ---: | ---: | ---: |
| Control | 3 | Scalar | 982.652 | 1066.066 | 982.412 |
| Control | 3 | Node | 995.604 | 1169.621 | 995.269 |
| Default | 3 | Scalar | 996.453 | 1163.538 | 996.155 |
| Default | 3 | Node | 982.537 | 1046.579 | 982.332 |
| Enabled | 3 | Scalar | 970.993 | 1029.621 | 970.690 |
| Enabled | 3 | Node | 964.234 | 1029.488 | 963.888 |
| Enabled | 4 | Scalar | 994.136 | 1087.739 | 993.860 |
| Enabled | 4 | Node | 994.391 | 1057.446 | 994.038 |

With four steps, the read phase took 99.97% of summed elapsed
time on each route. Three-step medians were also close to one second.
These measurements do not separate the effect of path depth from
the different bundle layout, runtime variation or the work of
individual reads. See the [native read review](../NATIVE-READ-REVIEW.md)
for earlier ownership and cancellation findings. Preserve those
checks. The [default workload limits](../path-workloads/README.md)
cover different operations and do not apply to this workload.

Before adopting this route for latency-sensitive traffic, measure
the required number of values per document, input mix and concurrent
sessions on deployment hardware against an agreed latency target.
Production acceptance remains open.

## Reproduction

Run `python -B docs/schema-rc-readiness/path-latency/measure.py` from
the repository root to verify the retained samples and recompute the
table. The last six output columns give the total median, total p95
and phase medians for assessment, reads, export and disposal.
The samples store stopwatch ticks in that phase order with each
process frequency. The verifier rejected changed depth, missing
samples, a zero frequency and the wrong tree in temporary copies.

For a new measurement, use the [retained package outputs](../path-memory/README.md#reproduction),
a .NET 10 SDK and a fresh output filename. The shared build helper
compiles the client against the control, then verifies each Schema
and Core binary before starting its process.

```powershell
python -u -B docs/schema-rc-readiness/path-latency/measure.py --control obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --candidate obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --save obj/path349-latency-repeat.json
```
