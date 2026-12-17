# Proposed Core contract for withdrawal during original-node evaluation

16 December 2026 ? Draft for Core review ? [Protocol](PROTOCOL.md) ? [Executable cases](Program.cs) ? [Results](results.json)

**Recommendation** ? Apply the ownership decision to one `SchemaQueryOperation.Evaluate` call. Allow that call to finish if the advisor withdraws only container membership after its last successful ownership answer and the remaining checks pass. Require fresh authorization on the next evaluation, even within the same `Run`. This clarification requires no signature change. It preserves the [observed behavior](../price-advisor-contract/README.md) without making late delivery mandatory.

Scope is assessor-bound XPath `data($node)` and `fn:data($node)` on original elements and attributes. The original matrix covers single-cell `data($node)`. The [sequence extension](../price-advisor-sequences/README.md) adds both spellings and three-item lists. This draft has no effect on existing release gates or provider requirements until adopted.

## Proposed text for Core

For [ISchemaAssessmentAdvisor.OwnsTypedValue](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Schema/SchemaProviderContracts.cs#L369-L374) remarks

> Report whether this advisor currently recognizes the exact immutable container, input and original assessment, when present. Container membership can be withdrawn independently of assessment membership. A positive answer does not authorize later evaluations. Withdrawal must not mutate a value already issued. While membership remains withdrawn, subsequent ownership queries for that binding must return false.

For [SchemaQueryOperation.Evaluate](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaQuerySession.cs#L639-L657) original-node remarks

> Each evaluation must verify current membership of every typed container used for delivery, including on a cache hit. If an ownership check returns false, refuse the evaluation with the existing invalid-evidence error and publish no result or prefix. If the advisor withdraws only container membership after the final positive ownership answer for this delivery, the evaluation may return the already validated immutable result or refuse it. All remaining validation, cancellation and lifetime requirements continue to apply.
>
> A later evaluation must obtain fresh authorization even when it uses the same operation, snapshot or cached value. A completed cache insertion confers no authority. Withdrawal does not recall a previously returned value or authorize its later operational use.

The final answer here means the last successful `OwnsTypedValue` observation during the required delivery checks. This wording does not permit deleting checks, moving the authorization point earlier, or ignoring a later negative answer. It grants no grace period for invalid origin, changed evidence, cancellation or closure. Existing rules for those failures remain in force. It also makes no promise of instantaneous cancellation across arbitrary concurrent schedules.

## Does stronger protection require an API change?

| Desired behavior | Feasibility |
|---|---|
| Recheck on each evaluation and reject observed withdrawal | The current API is sufficient. Retain the [delivery checks](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/docs/foundation-node-atomization-policy/POLICY.md#L32-L52). |
| One provider keeps membership stable while its snapshot is admitted | A cooperating provider can coordinate its own advisor and host lifetime without a new Core signature. It can defer making withdrawal effective until admissions drain. This delays withdrawal and can hold membership across multiple operations. |
| Core guarantees that arbitrary advisors cannot withdraw membership between authorization and delivery | The existing Boolean queries cannot enforce that guarantee. Require a stronger provider agreement or an explicit capability shared by advisor and engine. Existing advisors cannot silently be assumed to provide it. |

The [host lease](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Schema/QueryOperationLifetime.cs#L20-L34) protects resources. The [input admission](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaQuerySession.cs#L465-L502) asks it about availability, without binding a typed container to the lease. [Run](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaQuerySession.cs#L348-L367) can invoke user code that already observes an Evaluate result. A check at Run exit would be too late to retract that observation. Another Boolean question also leaves a final answer followed by a delivery interval.

If stronger semantics are required, define a precise handoff point first. An optional provider capability could reserve the exact container, input and origin while the engine completes delivery. Withdrawal and reservation would need a single ordering decision. A withdrawal that wins must block delivery. A reservation that wins must defer effective withdrawal until release. A reentrant provider callback must never wait for the operation that invoked it. Do not execute provider callbacks under the registry lock. A guarantee extending through caller observation would require cooperation across that boundary, such as a caller-held lease. This is a design alternative only.

## Regression matrix

Each row ran four times per process across element and attribute, first and warmed access. All 32 cases passed in each of two fresh processes and an independent rebuild. The two retry columns use the same snapshot with membership still absent where withdrawn.

| Case | First Evaluate | Second Evaluate in same Run | Evaluate in next Run |
|---|---|---|---|
| No change | Value | Value | Value |
| Withdraw before evaluation | Refused | Refused | Refused |
| Withdraw before last answer | Refused | Refused | Refused |
| Withdraw after penultimate answer | Refused | Refused | Refused |
| Withdraw after last positive answer | Value observed, refusal also permitted | Refused | Refused |
| Withdraw between evaluations | Value | Refused | Refused |
| Cancel during the late callback | Cancelled | Skipped | Skipped |
| Deny original assessment during the late callback | Refused | Skipped | Skipped |

The late trigger runs in the next `OwnsAssessment` callback. The consumer calibrates from a control for each case family. Counts of 77 first and 54 warmed ownership questions describe this build only. A refusal checks the appropriate invalid-evidence exception. The host lease stayed admitted through the callback and subsequent Run where applicable. Session disposal and drain released it exactly once in all 32 cases. The original expectation of release at Run exit was corrected after the control demonstrated snapshot retention.

## Verification and adoption

From the public Schema root, supply the public Core clone containing 6a44484fca7c04e5835dcb6bb30a3abd691fc587 and the populated beta.12 cache. Use Python 3.11 or later and .NET 10.

```powershell
python -B docs/schema-rc-readiness/price-advisor-proposal/replay.py $core --cache $cache
```

The [runner](replay.py) builds a [standalone consumer](AdvisorProposal.csproj), extracts only test doubles from pinned Core fixtures, verifies ten DLL hashes against the [signed receipt](../BETA12-PUBLICATION.json), runs twice and checks the matrix. Use `--output fresh.json` for another receipt. The provider is custom. No Core or native Schema binaries were changed.

Before adoption, Core maintainers should decide whether the late outcome may be either value or refusal. If accepted, apply the remarks to Core and port the matrix to its public original-node tests. Carry over the sequence extension and recheck its interruption positions against the target revision. If a stricter guarantee is selected, qualify withdrawal races, cleanup, cancellation, reentrancy and compatibility with advisors lacking the capability before enabling it.
