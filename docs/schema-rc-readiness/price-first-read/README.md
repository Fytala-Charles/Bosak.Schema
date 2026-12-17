# First access to amount and currency

16 December 2026 | [Protocol](PROTOCOL.md) | [Raw observations](results.json) | [Probe](Program.cs)

**Each field incurred its own first-read cost on the same document.** Reading the price twice did not warm the currency read. Reversing the fields gave the same result. Keep both checks when both outputs are required. If a caller needs the same value again within a calculation, reuse the returned value locally.

## Where the extra calls occurred

A means decimal amount and B means currency. Each row starts with a newly assessed owner. The entries count calls to QueryNodeFactsReader.CheckFacts during one field read. Each column represents the next call on that owner.

| Order | 1 | 2 | 3 | 4 |
|---|---:|---:|---:|---:|
| AABB | 4,268 | 3,023 | 4,268 | 3,023 |
| BBAA | 4,268 | 3,023 | 4,268 | 3,023 |
| ABAB | 4,268 | 4,268 | 3,023 | 3,023 |
| BABA | 4,268 | 4,268 | 3,023 | 3,023 |

At position two after A, reading B cost 1,245 more checks than rereading A. The same difference held after B. Each first read also made 77 CheckContainer calls versus 54 on repeat. ValidateStored stayed at six. All twelve method counts agreed across orders, fields and native APIs within each access class. Two counter processes returned identical records.

This accounts for all 2,490 additional CheckFacts calls in the [earlier comparison](../price-siblings/README.md). For every order and API the two first reads plus assessment reproduce all twelve full-operation totals. The two repeated reads reproduce the retained totals.

## Signed beta.12 timings

Medians per access across 16 observations per row and access class, from four fresh processes on .NET 10.0.11. Timings include checking the returned value. Assessment, disposal, warm-up and counter instrumentation are excluded. Bytes measure allocations on the calling thread.

| API and field | First ms | Repeat ms | First bytes | Repeat bytes |
|---|---:|---:|---:|---:|
| Scalar amount | 77.93 | 55.01 | 315,728 | 225,248 |
| Scalar currency | 77.69 | 54.33 | 315,744 | 225,264 |
| Node amount | 76.33 | 54.60 | 316,428 | 226,112 |
| Node currency | 74.10 | 54.66 | 317,068 | 226,712 |

The repeat was faster in all 64 same-owner, same-field comparisons. Every access returned the expected decimal 12.50 or EUR. Both APIs rejected a missing currency and a malformed sibling without an owner. The schema, first-child path and zero extra siblings were fixed. These measurements do not establish savings for a caller already reading each field once.

## Interpretation and next test

The pinned [atomization path](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L184-L192) looks up a group by container and origin in a [snapshot cache](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedScalarCache.cs#L130-L139). A miss reads and captures the value. Both paths validate stored data. The observed counts fit that implementation. The probe did not attribute elapsed time to individual internal stages.

Next, count checks separately during capture, validation and cache installation on the first read. Preserve the [issuer safeguards](../price-guard-experiment/issuer-review/README.md). No cross-owner reuse, API change or release decision follows from this measurement.

## Reproduce

From the public Schema checkout use Python 3.11 or later, .NET 10, a public Core clone containing the [pinned example](../price-beta12/plan.json) and a populated NuGet cache.

```powershell
python -B docs/schema-rc-readiness/price-first-read/replay.py $core --cache $cache
```

The [runner](replay.py) checks the original plan, example and ten signed DLL hashes, builds the [probe project](FirstPrice.csproj) in temporary storage and rotates order across four processes. The [counter build](../price-profile/count.py) replaces only the scratch Runtime. Replay requires the recorded counter rows and checks the earlier totals. Use `--output fresh.json` for a new receipt.
