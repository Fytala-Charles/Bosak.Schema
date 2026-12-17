# Where the first read adds 1,245 fact checks

16 December 2026 | [Protocol](PROTOCOL.md) | [Stage counts](results.json) | [Detailed counts](detailed.json)

**Reading the typed container accounts for 1,188 extra CheckFacts calls per field.** Capturing the result adds 54 and the following guard adds three. Cache installation itself makes zero CheckFacts calls on either path. This explains the [first-read difference](../price-first-read/README.md) for both native APIs and both fields. The counts measure method entries. They cannot establish how much time a stage takes.

## Exclusive intervals

The [atomization path](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L184-L205) enters Read and Capture only when lookup misses. Values below count CheckFacts entries per public read. Each entry belongs to one interval.

| Interval | First | Repeat | Extra |
|---|---:|---:|---:|
| Start through lookup | 95 | 95 | 0 |
| Read governing type and verify ownership | 270 | 0 | 270 |
| Read list flag and single atomic item | 216 | 0 | 216 |
| Validate atomic item and construct its cell array | 648 | 0 | 648 |
| Finish container read | 54 | 0 | 54 |
| Capture | 54 | 0 | 54 |
| CheckStored after capture | 3 | 0 | 3 |
| Group construction | 0 | 0 | 0 |
| Stored validation and following guard | 489 | 489 | 0 |
| Registration through provider validation | 489 | 489 | 0 |
| Delivery object, cache installation and selection | 0 | 0 | 0 |
| Commit check and following guard | 489 | 489 | 0 |
| Count, transport and final checks | 1,461 | 1,461 | 0 |
| **Total** | **4,268** | **3,023** | **1,245** |

The 23 extra CheckContainer calls account for 23 ? 54 = 1,242 CheckFacts entries. One direct CheckStored after capture accounts for the remaining three. Both routes still invoke ValidateStored six times. The [installation interval](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedScalarCache.cs#L221-L227) includes one CheckEnvironment on each path. Zero CheckFacts entries do not imply zero work.

## Inside atomic validation

A second build subdivided the [648-entry interval](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs#L107-L123). Its counts sum to the original interval for all twelve methods.

- Entering the evidence read and returning the validated cell each account for 54.
- Reading the declared type, checking its ownership, reading the actual type, checking its ownership and reading the original assessment each account for 108.
- Comparing the origin and validating the payload added zero CheckFacts entries.

The [issuer review](../price-guard-experiment/issuer-review/README.md) found that provider callbacks can invalidate prior answers. Preserve the guards. The next useful test is to time these intervals on an isolated build with a matched uninstrumented control. Measure the overhead of timing itself before attributing any speedup potential to a stage. The [local targets](../price-targets/README.md) remain proposals.

## Verification and replay

Both builds used the same [field orders and probe](../price-first-read/Program.cs) with a single caller. Each ran twice in fresh processes. Within each build the two raw counter outputs matched byte for byte. All 32 calls matched the earlier twelve method totals individually. Every first access produced the same breakdown, as did every repeat. The receipts store one breakdown per access class and map all calls to those classes. This covers the two scalar values in the price example only.

From the public Schema checkout use Python 3.11 or later, .NET 10, a public Core clone containing the [pinned revision](../price-beta12/plan.json) and a populated NuGet cache.

```powershell
python -B docs/schema-rc-readiness/price-stages/replay.py $core --cache $cache
```

The [runner](replay.py) checks ten DLL identities before [instrumentation](count.py) replaces Runtime in a temporary copy. It verifies boundary visits, interval sums, the [earlier receipt](../price-first-read/results.json), the original stage totals and the detailed breakdown. Add `--output fresh.json` to save a new detailed receipt. No new signed timing run or product changes were made.
