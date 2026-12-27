# Two-member lease check experiment

27 December 2026. Recorded before the experiment on Schema
f4e547dcf3fcc6951a70052e207948c6a9721c45 and Core
6a44484fca7c04e5835dcb6bb30a3abd691fc587. No production changes,
schema semantics or new specification adoption.

[PrepareOperation](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QuerySourceSession.cs)
creates one session member and one member per snapshot. In a
temporary copy of [SchemaOperationLeaseSet](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/SchemaOperationLeaseSet.cs)
try direct calls to members zero and one when there are exactly
two members. Retain the loop otherwise. Preserve both volatile reads,
cancellation, the session check, every callback and the monitor.

Use the [four-step client](../path-reads/README.md) with two warmup
documents and 14 measured documents per process. Compare clean
rebuilds of the same pinned Runtime. Run four pairs per route with
tiered compilation on and four with it off. Alternate execution
order and balance the forward and reverse leaf orders. Report paired
percentage changes in median per-document first and repeat totals.
Require correct results, cancellation identity, recovery and XML.
Only consider further engineering if the direction is consistent
across both routes, both access patterns and both JIT settings.
These are local screening criteria. No production budget is assumed.

## Decision

**Keep the existing loop.** In the [first run](results.json) every
median favored direct calls. The [repeat](repeat.json) reversed the
process order within each pair. Four of eight medians then favored
the existing loop. The experiment did not establish a consistent
improvement. Execution order, JIT behavior and host variation could
all affect these small differences. The results cannot distinguish
their contributions.

Each cell shows the median percentage change across four pairs.
Negative values mean direct calls took less time. For each process,
sum the 14 read times per document for the access pattern, then
take the median over 14 measured documents. Compare each direct
median with its paired loop median before summarizing the ratios.

| Tiering | Route | Access | First run | Reversed order |
| --- | --- | --- | ---: | ---: |
| On | Scalar | First | -1.68% | -0.50% |
| On | Scalar | Repeat | -1.00% | -0.62% |
| On | Node | First | -2.02% | +2.09% |
| On | Node | Repeat | -2.03% | +1.36% |
| Off | Scalar | First | -0.48% | +1.73% |
| Off | Scalar | Repeat | -1.10% | +2.09% |
| Off | Node | First | -1.51% | -2.02% |
| Off | Node | Repeat | -1.09% | -1.57% |

## Controls and scope

Both runs together covered 64 processes, 896 measured documents
and 25,088 timed integer reads on .NET 10.0.11. Every process
checked the token of a pre-cancelled read, a subsequent successful
read and XML export for each document. The single-threaded diagnostic
also ran 22 controls per process on synthetic lease sets with zero
through three members. It checked the closed and cancelled cases,
successful callback order and short-circuiting on a session or member
exception. These 1,408 checks do not establish equivalence under
concurrent disposal or revocation.

Only the temporary Runtime differs between arms. The client uses
the verified Schema candidate and four child indexes. No changes
to production ownership, cancellation or release policy follow.
The [six validation sites](../path-stages/README.md) remain intact.

## Reproduction

Run `python -B docs/schema-rc-readiness/path-lease-loop/compare.py`
from the repository root to verify both retained reports. Each line
gives tiering, route, access, median change, minimum and maximum
percentage change. Temporary negative tests rejected wrong order,
a missing callback control, a zero timing, absent cancellation and
identical runtime identities.

Fresh runs require a Core checkout containing the pinned revision,
the [original package outputs](../path-memory/README.md#reproduction),
Python 3.10+ and the .NET 10 SDK. Choose fresh output filenames.

```powershell
python -u -B docs/schema-rc-readiness/path-lease-loop/compare.py --core ../.. --control obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --candidate obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --save obj/path349-lease-loop-new.json
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -u -B docs/schema-rc-readiness/path-lease-loop/compare.py --core ../.. --control obj/cancel113-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --candidate obj/option114-consumer/bin/Bosak.Schema.PublicConsumer.Tests/release --save obj/path349-lease-loop-reversed.json --swap
```
