# Typed reads on matched recursive documents

27 December 2026. Protocol recorded before measurement on
3a57e1602dc8385cf3bfe1a878615d3752b93ae1. Reuse the
[matched inputs](../path-latency/README.md) and verified candidate
with the option enabled. No public API, schema, ownership, cancellation
or engine changes. No production acceptance threshold is assumed.

Run four processes per route and depth with two warmup documents and
14 measured documents per process. Rotate the first leaf across all
14 positions and reverse direction on alternate rounds. Measure each
first typed read and its immediate repeat on the same assessed document.
Check the returned value each time. Separately time 100 full passes
of IsNilled on the same node paths after reading. Verify exact export,
caller cancellation identity and successful reuse outside timing.

Compare medians of first and repeated passes, individual first calls
and node nil checks. The first and repeated pass totals each sum 14
interleaved timings. They exclude assessment, export and disposal.
The nil operation shares traversal but has different semantics. Do
not subtract it to estimate exact evaluation cost or assume that a
repeated read skips ownership checks.

## Observations

The [samples](results.json) cover 224 measured documents in 16
processes on .NET 10.0.11 with workstation GC. Each row includes 56
documents and 784 individual reads per pass. The last column is
the median of per-document averages over 1,400 nil checks.

| Route | Steps | First 14 ms | Repeat 14 ms | First single ms | Repeat single ms | Nil check microseconds |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Scalar | 3 | 1009.882 | 715.990 | 72.011 | 50.913 | n/a |
| Node | 3 | 994.884 | 701.634 | 71.208 | 50.224 | 2.049 |
| Scalar | 4 | 1013.018 | 716.771 | 71.802 | 50.828 | n/a |
| Node | 4 | 1003.832 | 709.484 | 71.543 | 50.780 | 2.256 |

The median repeat total was about 29% lower than the first total in
every process. It still took about 0.71 seconds to reread 14 values.
All 224 measured documents preserved the pre-cancelled token, allowed
a subsequent read and exported the expected XML. These checks cover
pre-cancellation. See the [separate traversal tests](../path-cancellation/README.md)
for cancellation during selection.

## Interpretation

[Node reads](../../../src/Bosak.Schema/Assessment/NativeNodeDataCore.cs)
resolve the path and check facts. IsNilled returns the nil flag there.
Typed node reads continue through the query runner, as do
[scalar reads](../../../src/Bosak.Schema/Assessment/NativeDecimalSessionCore.cs)
that select facts directly by index. The latter also cost about
71 to 72 ms per initial read. This makes path traversal alone an
unlikely explanation for the observed delay.

The [earlier lease trace](../../native-read-latency/README.md) counted
many live-facts checks even on repeated reads. These timings do not
assign a cost to individual checks. Preserve the [ownership and
cancellation safeguards](../NATIVE-READ-REVIEW.md). See the managed thread samples below.

When a caller only needs the same already-read integer twice, it
can reuse the [detached value](../../../src/Bosak.Schema/Assessment/NativeScalarValue.cs)
within that calculation. Reuse cannot establish current ownership or
perform a fresh cancellation check. Use a new read when the contract
requires fresh evaluation.

## Reproduction

Run `python -B docs/schema-rc-readiness/path-reads/measure.py` from the
repository root to verify the retained data and reproduce the table.
After the document count, the output reports the five metric columns
above in order. Scalar rows use zero for the inapplicable nil check.
The verifier rejected missing cancellation, changed read order,
zero read times and a scalar nil timing in temporary copies.

To remeasure, use the [original package outputs](../path-memory/README.md#reproduction),
a .NET 10 SDK and a fresh output filename. The client compiles against
the control and runs against the hash-verified candidate.

```powershell
python -u -B docs/schema-rc-readiness/path-reads/measure.py --control obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --candidate obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --save obj/path349-reads-repeat.json
```

## Managed thread samples and contention

Using the four-step client from 0765996d, collect one
[managed thread profile](stacks.json) per route with dotnet-trace
10.0.745401. The denominator is sampled thread time with the
diagnostic Read helper on the stack, including warmup and recovery.
Each frame counts at most once per interval. Rows overlap.

| Frame | Scalar | Node |
| --- | ---: | ---: |
| QuerySourceSession.Run | 99.98% | 99.90% |
| QueryNodeFactsReader.Atomize | 99.84% | 99.70% |
| QueryTypedContainerReader.ValidateStored | 80.20% | 80.02% |
| Monitor.Enter_Slowpath | 99.67% | 99.58% |

These are inclusive sampled intervals. JIT inlining and sampling
locations affect the visible frames. They cannot establish exclusive
CPU cost, time blocked or savings from removing a check.

In [four separate unprofiled runs](counters.json), the process-wide
Monitor.LockContentionCount remained zero across each 14-document
measurement. Both directions and both routes were exercised. These
single-session runs show no recorded monitor contention. They do
not predict behavior with concurrent callers. Preserve the existing
monitor. For further investigation, compare the cost of individual
validation stages on a representative workload while retaining the
same refusal, revocation and cancellation behavior.

### Reproduce the profiles

Use the original package folders and a fresh output directory.
Keep raw traces local because they can include machine paths.
The summary stores hashes of the exported Speedscope files. A
synthetic nested-frame check verified that recursive appearances
count once and that an unfinished stack is rejected.

```powershell
dotnet tool install dotnet-trace --tool-path obj/path349-tools --version 10.0.745401
python -u -B docs/schema-rc-readiness/path-reads/sample.py obj/path349-tools/dotnet-trace.exe obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/path349-thread-repeat
python -B docs/schema-rc-readiness/path-reads/stacks.py obj/path349-thread-repeat obj/path349-stacks-repeat.json
python -u -B docs/schema-rc-readiness/path-reads/contention.py obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release obj/path349-counters-repeat.json
```
