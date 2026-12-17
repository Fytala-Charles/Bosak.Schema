# Native read performance review

17 December 2026 | Schema main [322348ab](https://github.com/Fytala-Charles/Bosak.Schema/commit/322348aba2eccf76d3c3a2c588e9e9ba8e30396f)

**Keep the ownership scans merged in [PR #206](https://github.com/Fytala-Charles/Bosak.Schema/pull/206).
Retain the existing monitor, the six stored-value validations and separate
field reads.** The measurements do not support another production change.

| Question | Evidence | Decision |
| --- | --- | --- |
| Where does repeated validation occur? | [Lease trace](../native-read-latency/README.md) traced 94.39% of operation checks to live facts on the measured single-snapshot reads. | Treat this as a call count. It does not estimate removable time. |
| Can adjacent validations be combined? | [Guard study](../native-guard-study/README.md) found that each of 54 inquiry positions could refuse ownership. All 528 interruptions stopped delivery. | Preserve callback order and cancellation checks. |
| Would a typed lock help? | [Lock comparison](../snapshot-lock/README.md) found a higher median isolated check cost in both JIT configurations. | Keep the current monitor. |
| What does the consumer experience? | [Sustained workload](../sustained-price/README.md) measured about seven native prices per second. The two field reads took at least 99.8% of native time. | Retain the existing XSLT route for this example. The workloads perform different operations. |
| Should the API expose a pair read? | [Pair prototype](../price-pair/README.md) saved about 15% in calling-thread allocation with less than 1% median paired time change. | Keep separate reads. A shared operation cannot by itself promise simultaneous ownership. |

The pair prototype and the [approved withdrawal rule](CORE-ADVISOR-OWNER-DECISION.md)
address different guarantees. An evaluation can complete following its last
positive ownership answer. All eight retries in the prototype refused while
withdrawal persisted. No caller received a partial pair.

The studies use local diagnostics and bounded examples. Their individual
reports describe input revisions, measurements and offline checks. The
experiments do not define a production latency budget, memory ceiling or
concurrency requirement. Reopen optimization work when a consumer specifies
required fields, document distribution and service limits.

The [release readiness review](POST-512-READINESS.md) remains in force.
This closes the performance investigation for the sampled workload.
The independent coverage audit and recursive-choice scope remain open.
