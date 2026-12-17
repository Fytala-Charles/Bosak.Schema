# Why a typed price read is expensive

16 December 2026 | [Public price workload](../price-beta12/README.md) | [Protocol](PROTOCOL.md) | [Measurements and method counts](results.json)

**Repeated ownership and lifetime checks dominate this workload.** Reading either the amount or currency from a retained price reaches at least 2,113,028 monitor entries at three sites in the instrumented runtime. Both native sessions follow the same path. The signed runs recorded zero additional monitor contention events. The evidence supports investigating repeated work before changing locking or expanding schema coverage.

## Published binaries

The [probe](Program.cs) uses the frozen EUR 12.50 input and the ten [verified assemblies](../BETA12-PUBLICATION.json). Each action warms once before measurement. The table shows medians across three fresh single-caller processes on Windows with .NET 10.0.11. CPU includes all process threads, has coarse resolution and can exceed elapsed time. The allocation counter covers the calling thread only.

| Operation | Calls | Elapsed ms | Process CPU ms | Allocated bytes |
|---|---:|---:|---:|---:|
| Private monitor control | 1,000,000 | 25.159 | 31.250 | 0 |
| Scalar assessment and disposal | 1,000 | 33.822 | 31.250 | 29,592,000 |
| Scalar amount | 12 | 872.663 | 953.125 | 3,706,208 |
| Scalar currency | 12 | 725.226 | 656.250 | 2,703,168 |
| Node assessment and disposal | 1,000 | 32.565 | 31.250 | 29,592,000 |
| Node amount | 12 | 728.848 | 875.000 | 2,703,200 |
| Node currency | 12 | 706.604 | 687.500 | 2,709,376 |

All three processes returned the original decimal and currency. Twelve retained reads took roughly 707 to 873 ms across the four medians. A second build and replay produced higher medians of roughly 1,127 to 1,603 ms with identical counts and zero recorded contention. Machine load and runtime behavior can affect these times. The control establishes scale only.

### Sampled stacks

EventPipe sampled the original [price diagnostic](../price-beta12/Program.cs) separately for each native route. Both runs reproduced the saved case outcomes. Among sampled intervals marked CPU_TIME, 99.3% on each route included Monitor.Enter_Slowpath. QueryNodeFactsReader.CheckFacts appeared in 93.1% of scalar and 93.2% of node intervals. These inclusive frame proportions overlap. They measure sampled thread time and do not establish lock wait duration. Process-wide Monitor.LockContentionCount remained unchanged across every measured block in the separate probe.

## Method counts in a disposable build

[Counter instrumentation](count.py) inserts method-entry increments in a scratch copy of Core [6a44484f](https://github.com/Fytala-Charles/Bosak/tree/6a44484fca7c04e5835dcb6bb30a3abd691fc587). Only Bosak.XPath.Runtime is rebuilt. The single-caller diagnostic leaves all checks intact. Counts reset after warm-up. Two processes and an independent rebuild agreed for all four reads. No timing from this build enters the table above.

| Method | One retained read |
|---|---:|
| QueryTypedContainerReader.ValidateStored | 6 |
| QueryTypedContainerReader.CheckContainer | 54 |
| QueryTypedContainerReader.Check | 110 |
| QueryNodeFactsReader.CheckStored | 1,002 |
| QueryNodeFactsReader.CheckFacts | 3,023 |
| QueryNodeFactsReader.CheckBinding | 12,094 |
| QueryNodeFactsReader.CheckLive | 70,527 |
| Operation.RequireMember | 73,665 |
| SchemaOperationLeaseSet.Check | 224,157 |

Both [scalar](../../../src/Bosak.Schema/Assessment/NativeDecimalSessionCore.cs) and [node](../../../src/Bosak.Schema/Assessment/NativeNodeDataCore.cs) reads evaluate original node data. The [typed container reader](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs) asks its issuer about availability and ownership. The [guarded issuer](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs) calls CheckStored around provider observations. Each successful check revisits facts, bindings and liveness. The rows overlap, so adding them would double count work.

The lower bound uses three distinct lock sites only.

| Successful path | Monitor entries per read |
|---|---:|
| [CheckSource](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QuerySourceSession.cs#L353) calls [Lifetime.Check](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Xdm/QuerySnapshotLifetime.cs#L31) twice | 607,758 x 2 |
| [CheckEnvironment](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QuerySourceSession.cs#L114) enters the session gate | 448,760 |
| [CheckActive](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryProviderOperationScope.cs#L47) enters the provider gate | 448,752 |
| **Total** | **2,113,028** |

Assessment followed by immediate disposal reached nine entries at those sites. The counts measure successful paths for this one document. They cannot establish a safe optimization for other providers.

## Follow-up

The [stored container experiment](../price-guard-experiment/README.md) measured a candidate for this workload. The [issuer review](../price-guard-experiment/issuer-review/README.md) rejected that candidate. The original proposal follows.

## Original experiment proposal

In an isolated Core candidate, first map the callbacks and observations between successive proofs. Test whether a completed check can cover an adjacent precondition when no provider code or observation intervenes. Preserve cancellation, disposal, owner identity, changed facts and callback failure checks. Require the original refusal controls and signed price outcomes before comparing counts and timings. Keep RC promotion on hold. No product or gate changed here.

## Reproduce

From the Schema root, supply a public Core clone containing the pinned revision. Use Python 3.11 or later and .NET SDK 10.0.301.

```powershell
python -B docs/schema-rc-readiness/price-profile/replay.py /path/to/Bosak --output profile-run.json
```

[Replay](replay.py) checks the pinned price source and all ten DLLs, measures three fresh processes, builds the counter variant in temporary storage and checks two exact count inventories. The optional `--cache` accepts a populated NuGet cache. The optional output path must be new.

To inspect stacks independently, use dotnet-trace 10.0.745401 with the original PriceReview.dll from the price diagnostic build. Set `$binary` to that file and run from the Schema root in a fresh output location.

```powershell
$review = 'docs/schema-rc-readiness'
foreach ($lane in 'scalar','node') {
    dotnet-trace collect --profile dotnet-sampled-thread-time,dotnet-common --output "$lane.nettrace" --show-child-io -- dotnet $binary "$review/price-beta12/plan.json" $lane "$lane.json"
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
    dotnet-trace convert "$lane.nettrace" --format Speedscope
    if ($LASTEXITCODE) { exit $LASTEXITCODE }
    python -B "$review/price-profile/summarize.py" "$lane.speedscope.json"
}
```

Raw traces stay local. The receipt includes their SHA-256 digests and the [summary calculation](summarize.py) reports inclusive milliseconds. Fresh traces vary.
