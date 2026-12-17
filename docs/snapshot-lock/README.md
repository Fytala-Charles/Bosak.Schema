# Snapshot lifetime lock experiment

17 December 2026 | [Isolated check](Program.cs) | [Paired runs](results.json) | [Tiered runs](tiered.json) | [Interruption outcomes](guards.json)

**Keep the current monitor.** Replacing the shared object with
System.Threading.Lock increased the median cost of QuerySnapshotLifetime.Check
in both JIT configurations. Public read results depended on the JIT setting.

## Isolated checks

| Tiered compilation | Monitor, ns | Typed lock, ns | Paired median change | Paired range |
| --- | ---: | ---: | ---: | ---: |
| Disabled | 12.251 | 13.270 | +9.11% | −0.49% to +20.23% |
| Enabled | 12.256 | 13.293 | +8.63% | −4.82% to +52.97% |

Each setting used six pairs of fresh processes, alternating which ran first.
Each process held a lease, warmed up with three batches, then measured
eleven batches of one million successful checks. All measured batches
allocated zero bytes on the calling thread. Columns show medians of process
medians. Percentage changes use the ratio within each pair before taking
the median. The single-threaded loop measures uncontended access.

## Public reads

Positive changes mean the typed lock took longer. Each column gives the
median paired change for four process pairs per case.

| Read | Tiering off | Tiering on |
| --- | ---: | ---: |
| Scalar root initial | +8.01% | +1.88% |
| Scalar root repeat | +6.43% | −2.04% |
| Scalar child initial | +8.20% | −2.98% |
| Scalar child repeat | +7.11% | −2.86% |
| Node root initial | +4.70% | +0.53% |
| Node root repeat | +3.37% | −2.15% |
| Node child initial | +3.87% | −5.47% |
| Node child repeat | +3.04% | −2.62% |

The [consumer](../ownership-scans/Program.cs) used two warmups and seven
fresh documents per input and process. All 896 timed reads returned the
expected integers. None observed a generation-zero collection. Every
case with a faster median under tiering also had a slower pair. Short
processes include JIT effects. Results on this .NET 10.0.11 x64 host
do not establish steady-state throughput or contention behavior.

## Ownership and cleanup

The baseline and candidate both rebuild Core from
`6a44484fca7c04e5835dcb6bb30a3abd691fc587`. Only the temporary candidate
changes [SyncRoot](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Xdm/QuerySnapshotLifetime.cs)
and [its alias](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Xdm/SchemaEvidenceKernel.cs)
to System.Threading.Lock. Keeping both references strongly typed ensures
both lock statements use the same synchronization mechanism. All critical
sections, callback sites and token checks remain in place. Both arms use
Schema `322348aba2eccf76d3c3a2c588e9e9ba8e30396f`.

Before timing, each process checked recursive entry, a close attempt from
another thread while holding the lock, rejection after close, deferred
drain and idle completion, exact-once cleanup and release failure propagation.
The close check uses a bounded wait and cannot prove all thread schedules.

A separate typed-lock rebuild repeated the [guard study](../native-guard-study/README.md).
The recorded outcomes and counters matched for eight clean controls,
432 ownership refusals, 48 cancellations and 48 synchronous document
disposals. All 528 fresh-document recoveries succeeded. These observations
cover the sampled boundaries. They do not prove thread-safety equivalence
for all schedules.

## Replay

Run from the Schema root with Python 3.10+ to verify the retained reports.

```powershell
python -B docs/snapshot-lock/compare.py
python -B docs/snapshot-lock/tiered.py
python -B docs/snapshot-lock/interruptions.py
```

For fresh runs use the pinned SDK and append
`--core $core --cache $cache --save obj/new-result.json` to each command,
choosing a distinct new path each time. Supply a public Core checkout with
the pinned revision and the beta.12 NuGet cache. The programs build only in
temporary directories. The existing [latency study](../native-read-latency/README.md)
and guard scripts supply the consumer, source pins and comparison controls.

No production change is proposed. Measure a representative sustained
workload against an explicit latency target before testing further lock changes.
