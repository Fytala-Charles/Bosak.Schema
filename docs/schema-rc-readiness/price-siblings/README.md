# Do unrelated siblings increase the cost of reading a price?

16 December 2026 | [Protocol](PROTOCOL.md) | [Measurements and counters](results.json) | [Diagnostic](Program.cs)

**The number of ownership checks stayed constant from zero through twelve siblings.** Both native APIs did more work to assess larger inputs. Neither showed a consistent increase in time to reread the same price and currency. Keep the existing guards.

## Signed beta.12 results

The qualified order contains the [original price](../price-beta12/plan.json) first, followed by zero to twelve decimal elements. Only sibling count varies. The scalar session reads leaf zero and descendant attribute zero. The node session reads path [0] and its unqualified currency attribute. Every measured read verifies EUR 12.50. Both routes rejected missing currency and invalid sibling input without returning a document. At twelve siblings the extra invalid element also exceeds the occurrence bound.

Each cell is the median of four process averages in milliseconds per operation. Each process warmed each block once. The size order rotated across processes. Assessment includes disposal (500 documents per block). Full includes assessment, both first reads and disposal (three documents). Retained measures both reads on an already read owner (three pairs). Compilation is excluded. No process-wide monitor contention increments were observed in the timed blocks.

| Siblings | Scalar assessment | Node assessment | Scalar full | Node full | Scalar retained | Node retained |
|---:|---:|---:|---:|---:|---:|---:|
| 0 | 0.0122 | 0.0080 | 142.17 | 140.33 | 101.32 | 101.72 |
| 1 | 0.0178 | 0.0097 | 142.59 | 142.41 | 100.83 | 100.44 |
| 4 | 0.0245 | 0.0128 | 143.78 | 142.52 | 105.06 | 100.45 |
| 12 | 0.0361 | 0.0209 | 143.19 | 142.94 | 100.63 | 101.14 |

Median caller-thread allocations for assessment rose from 32,135 to 57,280 bytes on scalar and 32,169 to 56,141 bytes on node. Retained scalar allocations were about 449,611 bytes at both endpoints. Retained node allocations rose from 451,688 to 454,568 bytes. Flat call counts can coexist with extra work inside a call.

## Why first reads deserve a closer look

The [counter build](../price-profile/count.py) recorded identical counts in two fresh processes. All twelve method counts matched across sizes and routes within each phase. Selected counts per operation follow.

| Method | Assessment | Full | Retained |
|---|---:|---:|---:|
| QueryNodeFacts.CheckStored | 0 | 2,834 | 2,004 |
| QueryNodeFacts.CheckFacts | 0 | 8,536 | 6,046 |
| QuerySourceSession.RequireMember | 0 | 208,012 | 147,330 |
| SchemaOperationLeaseSet.Check | 0 | 632,942 | 448,314 |

Full operations made 2,490 more CheckFacts calls than retained reads. Assessment alone recorded zero. Next, isolate the first and second reads on the same live document, alternating which field is read first. That can distinguish work paid once per owner from work paid once per field. Reuse across owners would violate the scope of this test.

These observations apply to a fixed first-child path, one schema, one caller and .NET 10.0.11. They do not establish scaling for deeper paths, other positions or larger documents. The full and retained blocks perform different work. Their difference does not qualify as an optimization against the [two-field targets](../price-targets/README.md).

## Replay

From the Schema root, supply a public Core checkout containing the pinned revision and the populated package cache. Use Python 3.11 or later and .NET 10.

```powershell
python -B docs/schema-rc-readiness/price-siblings/replay.py $core --cache $cache
```

The [runner](replay.py) verifies the pinned example, plan and ten DLL identities. It builds the [probe](SiblingPrice.csproj) in temporary storage, measures the signed binaries and checks the separate instrumented Runtime against the recorded counts. Add `--output fresh.json` to retain a new sample. No instrumented timing enters the table.
