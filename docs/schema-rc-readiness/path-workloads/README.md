# Default workload comparison for ADR-065

27 December 2026. Recorded before running the comparisons on
7686edb932ea93a39f1a6873d41f90f04e079918. This is diagnostic work.
It changes no schema semantics, public contracts or release limits.

Use the cancellation control and four-step candidate from the
[package review](../path-memory/README.md). Leave the option at
its default. Run the five [local workloads](../../BETA_QUALIFICATION.md)
on both packages. Use the existing process watchdog and observation
thresholds. Compare the public price example with the existing
[paired protocol](../recursive-capacity-review/README.md) in two
batches of four pairs. Keep the existing 15% elapsed time and 1%
allocation limits for each route and batch. Record failures as well
as successes. These local checks cannot establish production budgets.

## Results

All five workloads passed the proposed local limits on the
[control](control.json) and [candidate](candidate.json). Each package
ran three fresh processes and one warmed process per workload.
Warm p95 uses the nearest rank of 30 samples after five warmups.
The two packages ran sequentially, control first. The differences
below do not isolate the effect of the option.

| Workload | Control warm p95 ms | Candidate warm p95 ms | Candidate peak working set bytes |
| --- | ---: | ---: | ---: |
| Native small | 0.703 | 0.890 | 76,697,600 |
| Native maximum bytes | 17.326 | 9.926 | 77,041,664 |
| Legacy facets | 0.901 | 0.779 | 69,758,976 |
| Restricted XSLT | 5.329 | 3.953 | 78,655,488 |
| Refusal and recovery | 2.247 | 1.195 | 76,976,128 |

The maximum warm calling-thread allocation matched between packages
on each workload. The largest was 1,400,080 bytes. Process working
set includes startup. See [live memory](../path-memory/README.md)
for held documents and post-disposal observations.

Both batches of [price pairs](price.json) passed on both routes.
The figures compare medians for the public two-field price example,
with eight documents per timed batch.

| Route | Batch | Control ms | Candidate ms | Time change | Allocation change |
| --- | ---: | ---: | ---: | ---: | ---: |
| Scalar | 1 | 1155.62 | 1174.09 | +1.598% | -0.010% |
| Scalar | 2 | 1137.32 | 1152.85 | +1.365% | +0.044% |
| Node | 1 | 1166.17 | 1126.03 | -3.443% | +0.020% |
| Node | 2 | 1146.94 | 1140.57 | -0.555% | -0.054% |

The diagnostics used .NET 10.0.11 on Windows x64 with workstation GC.
The five workloads and price example exercise default behavior.
They do not measure fourth-index latency under production load.
RC promotion remains on hold. Production acceptance needs representative
input sizes and frequencies, deployment hardware, session concurrency,
duration, latency targets and a memory ceiling.

## Reproduction

Run `python -B docs/schema-rc-readiness/path-workloads/verify.py`
from the repository root to recompute the comparisons from the
embedded samples. Raw file hashes identify the original local files.
The offline check uses the embedded data. It rejected a changed
Schema hash, a missing correctness confirmation and a zero price
timing in temporary copies.

For a new measurement, use the retained packages and isolated consumer
outputs from the [control](../path-cancellation/README.md) and
[candidate](../four-step-paths/README.md) runs. Use a fresh output
directory, cached dependencies and a Core checkout containing the pinned
example. The local build supplies only the diagnostic client and its
configuration. The runner loads the verified package binaries in
temporary directories. It changes only the two receipt locations in
an in-memory copy of the historical price runner.

```powershell
python -B -m unittest discover -s tools -p test_schema_workloads.py
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet build tools/Bosak.Schema.Workloads -c Release -p:MinVerVersionOverride=0.57.0-alpha.114.local -p:NuGetAudit=false
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -u -B docs/schema-rc-readiness/path-workloads/compare.py ../.. obj/cancel113-feed/Bosak.Schema.0.57.0-alpha.113.local.nupkg obj/option114-feed/Bosak.Schema.0.57.0-alpha.114.local.nupkg obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release .workload-results/path349-repeat
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B docs/schema-rc-readiness/path-workloads/verify.py .workload-results/path349-repeat
```
