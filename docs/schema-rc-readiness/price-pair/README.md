# Reading price and currency together

16 December 2026

Keep separate reads in beta.12. A fixed pair reduced session entries from two to one and retained both checked evaluations. It gave no consistent speedup on this workload. There is no case here for adding a public method or changing RC status.

## Matched comparison

Each fresh process warmed both routes on two documents each. Each timed batch assessed eight documents alternating EUR 12.50 and USD 3.75, read and verified both values, and disposed each owner. Four processes alternated which route ran first. Both routes used the same patched Schema build and the nine Core DLLs verified against the [signed replay](../BETA12-PUBLICATION.json). The count probe ran separately.

| Route | Session entries per document | Median batch time | Median thread allocations |
| --- | ---: | ---: | ---: |
| Separate reads | 2 | 1,301.49 ms | 5,291,260 bytes |
| Fixed pair | 1 | 1,310.19 ms | 5,272,924 bytes |

The pair was faster once in four comparisons. It saved 18,336 bytes per batch at the median (0.35%). Four local observations cannot establish a regression or a production latency budget. See the [raw batches and input hashes](results.json).

## Failure and lifetime checks

The [prototype](pair.patch) resolves one original element and one attribute by expanded name on the same document. Both pass through the existing scalar checks and separate Core evaluations within one snapshot. The tuple is returned only after both projections and cancellation checks succeed.

- All three invalid price fixtures yielded Invalid without an owner. Two concurrent owners retained distinct values. Detached results survived disposal. Reads after document or session disposal failed.
- Bad paths, missing or malformed names, a wrong namespace, prior cancellation and a one-atom budget were refused before session entry. Separate reads still worked with that budget.
- A diagnostic hook after the first projection confirmed that a nested read was refused and cancellation prevented delivery. The subsequent pair succeeded.
- With one cache slot the second field failed. No tuple escaped. The element remained readable and the attribute still failed. Callers cannot assume rollback of cache use.

These checks cover the [planned price experiment](BASIS.md). They do not qualify other schemas, prove all ownership properties or replace the engine suites. Preserve the existing issuer checks. Before further optimization, establish a representative two-field workload and an explicit time or allocation target.

## Offline replay

From the Schema repository root, use .NET 10, Python 3, Git, the populated beta.12 package cache and the pinned Core integrations/Schema/Example/PriceExample.cs file. Supply both paths as arguments.

```powershell
python -B docs/schema-rc-readiness/price-pair/replay.py $cache $priceSource
```

The [runner](replay.py) checks fixture hashes, extracts the pinned Schema revision into temporary directories, applies the patch, builds the [diagnostic project](PairReview.csproj) and executes the [checks](Program.cs). It prints fresh JSON without overwriting the recorded sample. Only the diagnostic build inserts hooks.
