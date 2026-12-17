# Native read latency study

17 December 2026 | [Measurements](results.json) | [Diagnostic](profile.py) | [Clean allocation comparison](../ownership-scans/README.md)

A repeated integer read still runs 70,527 live-facts checks. Their direct
call chain explains 94.39% of operation checks and 92.84% of snapshot checks
on both first and repeated reads. These percentages count calls. Elapsed
time includes other work, and the measurements establish no speedup.

## Successful reads on one snapshot

| Checks per public read | Initial | Repeat |
| --- | ---: | ---: |
| Live facts | 99,577 | 70,527 |
| Snapshot membership | 104,006 | 73,665 |
| Operation | 316,470 | 224,156 |
| Lease set | 316,471 | 224,157 |
| Snapshot | 429,024 | 303,879 |
| Provider scope active | 633,564 | 448,752 |
| Compilation environment | 633,572 | 448,760 |
| Snapshot source | 858,048 | 607,758 |
| Derived lock entries at three sites | 2,983,232 | 2,113,028 |

Each [CheckLive](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs)
calls RequireMember once and Operation.Check twice directly.
[RequireMember](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QuerySourceSession.cs)
checks the operation and then the selected snapshot. Each of the three
operation checks also checks that snapshot through the
[lease set](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/SchemaOperationLeaseSet.cs).
Hence the multipliers of three and four for this one-snapshot workload.

The lock estimate adds one entry per [provider active check](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryProviderOperationScope.cs),
one per environment check and two [lifetime checks](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Xdm/QuerySnapshotLifetime.cs)
per source check. This counts successful lock statements at those sites.
The study did not measure blocking, contention or total process locks.

## Sampled intervals

Ranges show the four medians across the two offsets and two read phases
in nanoseconds. Each median covers 28 per-read sample means.

| Layer | First interval | Second interval | Third interval |
| --- | --- | --- | --- |
| Operation | Provider before 30.3–31.5 | Lease 109.3–118.2 | Provider after 28.5–30.7 |
| Lease | Session 32.2–32.4 | Session member 33.1–33.7 | Snapshot member 84.6–85.1 |
| Snapshot | Source before 48.3–49.4 | Association 15.5–16.0 | Source after 48.2–48.6 |

The snapshot member was the largest sampled lease interval. Both source
checks contributed similar time. The association interval was close to the
empty timestamp interval of 14.3–15.6 ns. Probe overhead is included.
The layers overlap and must be read separately.

## Scope and replay

Schema main `322348aba2eccf76d3c3a2c588e9e9ba8e30396f` supplies the original
Release build. The diagnostic uses the ownership benchmark consumer and
builds a temporary Runtime from Core `6a44484fca7c04e5835dcb6bb30a3abd691fc587`.
Other Bosak dependencies retain the signed beta.12 replay hashes. Temporary
edits add counters and timestamps while preserving the original checks.
No product code, specification behavior or publication state changes.

The run used .NET 10.0.11 with tiered compilation disabled. Twelve isolated
processes cover scalar and node reads, three timing layers and offsets 7 and
71 modulo 127. Each process checks positive and invalid inputs, then reads
the root and child in opposite orders across offsets. Two warmups precede
seven fresh documents per case. Each document contributes an initial and
a repeat read. All 336 reads returned the expected integers. The counts
were constant within each phase, including across both session types.

From the Schema root, use Python 3.10+ for offline verification. For a fresh
run supply the pinned Core checkout, the beta.12 NuGet cache and a new file.
The output hash below applies only to the retained run.

```powershell
python -B docs/native-read-latency/profile.py
python -B docs/native-read-latency/profile.py --core $core --cache $cache --save obj/latency.json
```

Retained LF SHA-256 is `34b060d54557e00bd8caa4463031c2acc7ff267e59dd48afe3a8aacbc494d92c`.

## Next experiment

Trace which typed-container guards repeatedly request live facts. Record
callback order, cancellation and ownership checks before considering any
consolidation. A provider can withdraw authority between callbacks. Keep
the preconditions and postconditions until equivalence is demonstrated
under revocation, disposal and concurrent close. The single-threaded study
does not establish that any individual check is redundant.
