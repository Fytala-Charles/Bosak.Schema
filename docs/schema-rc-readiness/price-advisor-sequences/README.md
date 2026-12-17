# Complete sequence delivery under advisor withdrawal

16 December 2026 | [Protocol](PROTOCOL.md) | [Consumer](Program.cs) | [Results](results.json)

**No partial sequence reached the caller in the 92 list cases.** The signed Core 1.86.0 assemblies returned the complete ordered sequence, refused the evaluation or observed cancellation. All 28 targeted interruptions during enumeration or private result assembly refused delivery. The [proposed delivery rule](../price-advisor-proposal/README.md) remains a draft.

## Results

The consumer compiled both `data($node)` and `fn:data($node)` against a custom public advisor. Each spelling ran on elements and attributes with first and warmed access. All 156 cases passed in each of two fresh processes. Their receipts matched byte for byte. Counts below cover one process and classify the initial measured evaluation, excluding warm-up and retries.

| Shape | Complete | Refused | Cancelled | Total |
|---|---:|---:|---:|---:|
| Integer scalar | 24 | 32 | 8 | 64 |
| Three-item sequence | 24 | 60 | 8 | 92 |

The eight shared scenarios cover normal delivery, membership absent at entry, denial at the last question, withdrawal after the penultimate or final positive answer, withdrawal between evaluations, late cancellation and loss of original assessment. For each shape, the 24 complete results comprise eight controls, eight withdrawals between evaluations and eight withdrawals after the final positive answer.

Every successful list evaluation returned exactly `[7, "member", 7]`, including the repeated integer, string type and correct end position. The consumer traversed each returned value outside the evaluation exception handler. A traversal failure would fail the run. The first successful measured result in each case remained readable after session disposal and drain. The monitored provider, container, facts and node counters did not change during traversal. This establishes readability for this fixture only. It grants no further authorization.

## Interruptions during a list read

| Withdrawal point | Cases | Public results | Same-operation refusals | Later-operation refusals |
|---|---:|---:|---:|---:|
| Second source item, cold access | 4 | 0 | 4 | 4 |
| After first private slot | 8 | 0 | 8 | 8 |
| After second private slot | 8 | 0 | 8 | 8 |
| After third private slot, before final validation completes | 8 | 0 | 8 | 8 |

The consumer triggered the source interruption in the second Current getter. It verified that the provider stopped after two items and disposed its enumerator once. Warm reads reused the materialized group. All 88 opened list enumerators were disposed once each. All 156 host admissions released exactly once after closure and drain.

The delivery positions are inferred from the pinned [result-fill loop](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L199-L204), [registered transport getter](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedScalarCache.cs#L254-L270) and [stored validation](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs#L185-L196). Each validation asks four container questions plus five per item, giving 19 for three items. After filling slot k, the remaining transport getters and final check perform (4 ? k) validations. The probe withdraws at the first remaining ownership question. Successful controls observed 217 questions on first access and 152 on repeat. The three targets were 161, 180 and 199 on first access and 96, 115 and 134 on repeat. These positions depend on that implementation. Recheck the mapping before applying it to another revision.

Withdrawal **after** the final positive answer is a separate schedule. All eight list evaluations in that window returned the complete value. All eight retries in the same Run and all eight in a later Run refused. The proposed rule allows refusal or complete delivery in that window. The probe does not establish behavior under arbitrary races, other sequence lengths or other provider implementations.

## Reproduce

From the public Schema root, provide Python 3.11 or later, .NET 10, a public Core clone containing the pinned revision and a populated beta.12 package cache.

```powershell
python -B docs/schema-rc-readiness/price-advisor-sequences/replay.py $core --cache $cache
```

The [runner](replay.py) builds the [standalone consumer](SequenceReview.csproj) with pinned public-interface test doubles. It checks all ten DLL hashes against the [signed receipt](../BETA12-PUBLICATION.json), runs twice and checks the full matrix. Add `--output fresh.json` for another receipt. No product assembly is rebuilt.
