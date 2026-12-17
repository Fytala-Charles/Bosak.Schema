# Core adoption decision on withdrawal during typed-value delivery

17 December 2026 | [Owner approved and merged](CORE-ADVISOR-OWNER-DECISION.md) | [Evidence and replay](price-advisor-sequences/README.md)

**Allow an in-progress evaluation to finish with its complete immutable result if the advisor withdraws only container membership after its last positive ownership answer and every remaining check succeeds.** Refusal is also valid in that window. Require fresh authorization on every subsequent evaluation, including another call within the same operation.

The owner selected the bounded rule. Core PR #512 supplies documentation and regression coverage. It requires no public signature change, new runtime behavior or removal of safeguards.

## Scope and baseline

This decision covers assessor-bound original element and attribute atomization in the XPath `bosak-original-node-data-v1` profile, using `data($node)` or `fn:data($node)`. It concerns the value returned by one `SchemaQueryOperation.Evaluate` call. It does not define revocation semantics for unrelated profiles, general expressions or values already in the caller's possession.

The evidence uses [Core 1.86.0 at 6a44484f](https://github.com/Fytala-Charles/Bosak/commit/6a44484fca7c04e5835dcb6bb30a3abd691fc587) and the [verified beta.12 dependency set](BETA12-PUBLICATION.json). Keep the [TA-17 adoption basis](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/docs/foundation-public-node-data/SPEC-BASIS.md) and [original-node policy](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/docs/foundation-node-atomization-policy/POLICY.md#L30-L52) unchanged. This is a provider contract decision. It adds no XPath or XDM semantics. No adoption, release approval or RC promotion is recorded here.

## Proposed public remarks

### [ISchemaAssessmentAdvisor.OwnsTypedValue](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Schema/SchemaProviderContracts.cs#L347-L378)

> Report whether this advisor currently recognizes the exact immutable typed-value container for the supplied input and original assessment, when present. Container membership may be withdrawn independently of assessment membership. Withdrawal must leave the issued contents unchanged. While membership remains withdrawn, subsequent ownership queries for that binding must return false. A positive answer grants no authority for a later evaluation.

### [SchemaQueryOperation.Evaluate](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaQuerySession.cs#L639-L657)

> For original-node atomization, verify current container membership on each evaluation, including cache hits. If a required ownership check returns false, reject invalid evidence with ArgumentException and return no value or sequence prefix.
>
> If only container membership is withdrawn after the final positive ownership answer required for this delivery, the evaluation may refuse or return the complete validated result. All remaining validation, cancellation and lifetime checks still apply. Preserve item order, duplicates and types. Never return a partial sequence.
>
> Reauthorize on every later evaluation, even within the same Run, snapshot or cache entry. Withdrawal does not recall a previously returned value or authorize its subsequent operational use.

The last positive answer means the final required `OwnsTypedValue` observation for this delivery. The rule does not authorize moving that observation earlier or ignoring a later negative answer. Preserve the existing exception paths for cancellation, closure, invalid origin and component evidence. The rule does not guarantee immediate cancellation at every possible instruction boundary.

## Compatibility and alternatives

| Choice | Compatibility and operational effect |
|---|---|
| **Adopt the bounded rule** | The tested signed binaries already meet it. Existing advisor signatures, exception types, cache keys, quotas and operation lifetimes stay intact. Provider authors must distinguish immutable contents from continuing authorization. Callers must tolerate refusal in the late window. |
| Require stable membership for the entire snapshot | A cooperating provider could defer withdrawal until its admissions drain. Making this mandatory would change the behavior expected of advisors that revoke individual containers. An open snapshot can span multiple operations. |
| Guarantee that withdrawal wins up to an agreed handoff | Requires coordination with the provider. A shared reservation or equivalent protocol must order withdrawal against handoff, avoid waiting on a reentrant callback, release on all exit paths and define fallback for existing advisors. The Boolean API cannot enforce this guarantee on arbitrary providers. |

The [host lease](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Schema/QueryOperationLifetime.cs#L20-L34) protects resources. The [input admission](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaQuerySession.cs#L465-L502) does not reserve a typed container. A check at [Run exit](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaQuerySession.cs#L348-L367) would occur after callback code can observe the result. Adding another Boolean check still leaves an interval after its answer. Keep all six [existing validations](price-validation/README.md). Cache installation commits a complete batch, while delivery remains subject to checks. Do not promise cache rollback following refusal.

The [custom public advisor](price-advisor-contract/README.md) demonstrated independent withdrawal on signed Core. The [native beta.12 review](price-final-validation/README.md#what-the-shipping-provider-checks) found no equivalent independent switch in the reviewed provider. This evidence does not establish a native Schema defect or a need for a package change.

## Required regression outcomes

Apply the following matrix to both spellings, both node kinds, and first and warmed access. Exercise the scalar and three-item sequence. The last row applies only to lists. Source interruption applies only on first access.

| Event | In-progress evaluation | Same Run and later Run |
|---|---|---|
| No withdrawal | Complete value | Complete value |
| Missing at entry, withdrawn before the last answer, or withdrawn after the penultimate positive answer | Refuse | Refuse while absent |
| Withdraw only after the last positive answer | Complete value or refusal | Refuse while absent |
| Withdraw between evaluations | First call already complete | Refuse while absent |
| Cancellation or loss of assessment ownership at the tested late callback | Cancel or refuse respectively | No retry on the interrupted operation |
| Withdrawal during second source item or after filling private slot 1, 2 or 3 before the next check | Refuse without exposing a prefix | Refuse while absent |

Require exact traversal of `[7, "member", 7]`, including end position, outside the evaluation exception handler. Recheck a retained successful result after disposal and drain. Require one disposal per opened enumerator and one host release after closure and drain. Recalibrate callback positions when the implementation changes. The counts are diagnostic details, never contractual thresholds.

### Evidence for the decision

- The [20-case public reproduction](price-advisor-contract/results.json) and [32-case lease study](price-advisor-proposal/results.json) are earlier overlapping studies. Do not add them to the expanded matrix.
- The [156-case receipt](price-advisor-sequences/results.json) contains 64 scalar and 92 list cases. The list cases returned 24 complete results, 60 refusals and 8 cancellations. All 28 targeted interruptions refused without public delivery.
- Across both shapes all 16 late membership-only withdrawals returned complete values. All 16 same-operation retries and all 16 later retries refused. Those observations support the proposed allowance. They do not require future implementations to return a value in that window.
- The [replay procedure](price-advisor-sequences/README.md#reproduce) checks the pinned DLLs and runs the matrix twice. The independent 17 December 2026 replay matched the saved receipt in full. The evidence covers controlled callbacks on one caller. Arbitrary races, other sequence lengths and other providers remain outside the sample.

## Review materials

The [Core review patch](core-advisor-patch/README.md) contains the proposed changes against the exact published source revision. Its verification record is separate from adoption.

## Disposition

The owner approved the bounded rule on 17 December 2026. [Core PR #512](https://github.com/Fytala-Charles/Bosak/pull/512) merged at [2d0fae83](https://github.com/Fytala-Charles/Bosak/commit/2d0fae83352a1d065ec01a63b2fac89df76d37f7). See the [decision and verification record](CORE-ADVISOR-OWNER-DECISION.md). The proposal and its test receipts remain the original review materials.
