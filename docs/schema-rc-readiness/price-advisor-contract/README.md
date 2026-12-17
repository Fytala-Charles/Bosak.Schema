# Advisor ownership during delivery

16 December 2026 | [Protocol](PROTOCOL.md) | [Standalone consumer](Program.cs) | [Observed cases](results.json)

**Core recognizes independent withdrawal of container ownership. The reviewed contract does not define the outcome of an in-progress read when withdrawal occurs after its last ownership answer.** A custom public advisor reproduced that window using unmodified signed Core 1.86.0 assemblies. All four affected calls returned the original integer and all four retries refused.

Keep the six checks. Record a Core contract clarification covering in-progress delivery before selecting a runtime correction. There is no evidence here of a corresponding native Schema beta.12 defect.

## Contract evidence at Core 6a44484f

| Evidence | What it establishes |
|---|---|
| [Public advisor contract](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Schema/SchemaProviderContracts.cs#L347-L378) | OwnsTypedValue verifies issuance of an immutable container for an input and optional assessment. OwnsAssessment, OwnsNodeFacts and availability are separate questions. The interface gives no duration for a positive answer. |
| [Stored container design](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/docs/foundation-typed-scalar-cache/DESIGN.md#L7-L11) | Contents must remain immutable or version guarded while membership is valid. Warm use revalidates ownership. Cache installation commits the batch, and later delivery can still fail. |
| [Original-node policy](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/docs/foundation-node-atomization-policy/POLICY.md#L32-L52) | Delivery requires a final check of original facts and installed evidence. Revoking a container prevents later authorization. The policy defines an installation point without defining an atomic delivery point across provider callbacks. |
| [Advisor tests](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/tests/Bosak.XPath.Runtime.Tests/SchemaAdvisorAdapterTests.cs#L169-L174) and [original-node test AD34](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/tests/Bosak.XPath.Runtime.Tests/PublicOriginalDataTests.cs#L194-L197) | The tests remove typed membership separately from origin membership, including after extraction. A live assessment alone cannot justify reusing an earlier positive answer. |

## Public API reproduction

The [earlier study](../price-final-validation/README.md) injected a private issuer wrapper. This probe uses only the public assessor, advisor, input, snapshot and query APIs. It evaluates `data($node)` with a custom one-cell advisor. The advisor removes the typed container from its registration set during its own callback. Input, facts, authority, original assessment, payload and availability remain unchanged. No assembly is rebuilt except the diagnostic consumer.

For each element and attribute, the probe calibrates the last OwnsTypedValue call on a fresh and a warmed owner. The counts were 77 and 54 respectively. Each row represents four cases. For the two after-answer cases, withdrawal happens inside the next OwnsAssessment callback. The same snapshot is retried without restoring membership.

| Withdrawal point | Initial values returned | Retry values returned |
|---|---:|---:|
| None | 4/4 | 4/4 |
| Before evaluation | 0/4 | 0/4 |
| Inside the last OwnsTypedValue before it answers | 0/4 | 0/4 |
| After the penultimate positive answer | 0/4 | 0/4 |
| After the final positive answer | 4/4 | 0/4 |

Every refusal was an ArgumentException reporting an unissued typed container. The final callback changed membership before the public method returned. The original, unchanged value was delivered. A subsequent call observed withdrawal. Two fresh processes and an independent rebuild agreed on all 20 cases. These counts describe the pinned implementation only.

The [API binding](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaAdvisorBinding.cs#L85-L100) delegates assessment and typed ownership separately. Core's [final checks](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L199-L204) still call the advisor after the last typed membership answer. The [native provider review](../price-final-validation/README.md#what-the-shipping-provider-checks) found that the shipping Schema advisor ties typed ownership to readonly references and live assessment issuance. This custom advisor intentionally maintains a separate mutable registration set.

## Recommended contract decision

Specify whether an in-progress read may finish using its final successful ownership observation if subsequent checks still pass. Require the next authorization to reject withdrawn membership. Document the permitted withdrawal window for provider authors and retain this case as a regression test once the intended outcome is approved.

If instead any withdrawal before public return must suppress delivery, evaluate a provider-held operation lease or synchronized invalidation protocol covering the whole delivery interval. Another identical callback cycle merely moves the last observation. No stronger guarantee, runtime change or release approval follows from this review.

## Replay

From the Schema root, use Python 3.11 or later, .NET 10, a public Core clone containing the pinned revision and a populated beta.12 package cache.

```powershell
python -B docs/schema-rc-readiness/price-advisor-contract/replay.py $core --cache $cache
```

The [runner](replay.py) extracts public interface test doubles from [PublicOriginalNilledTests](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/tests/Bosak.XPath.Runtime.Tests/PublicOriginalNilledTests.cs#L42-L160) and [QueryTypedContainerTests](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/tests/Bosak.XPath.Runtime.Tests/QueryTypedContainerTests.cs#L60-L130) into temporary storage. It uses the public context construction from [PublicOriginalDataTests](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/tests/Bosak.XPath.Runtime.Tests/PublicOriginalDataTests.cs#L41-L58). It builds the [consumer project](AdvisorReview.csproj), verifies all ten DLL hashes against the [signed replay](../BETA12-PUBLICATION.json), runs twice and checks the recorded observations. Add `--output fresh.json` for another receipt. Reproduction checks do not approve the late result as required behavior.
