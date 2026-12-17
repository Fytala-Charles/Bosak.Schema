# Issuer mutation and return review

16 December 2026 | [Protocol](PROTOCOL.md) | [112 controls](IssuerBoundaryTests.cs) | [Observed differences](issuer-results.json)

**Reject the stored-container patch. Keep the original Core behavior.** Three controls reached a successful return after container ownership was revoked. Five others called the type authority once more before refusing. These are isolated internal reader tests using a deliberately mutable issuer. They do not show that the published Schema provider produces these transitions.

## Why the first review missed the regression

The first 44 controls interrupted type authority calls. The new tests interrupt the issuer inside CheckContainer itself. On [Core 1.86.0](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs), CheckContainer surrounds OwnsContainer with two calls to Check. The trailing Check calls OwnsInput. In the failing cases that callback removes the container after OwnsContainer returned true. The issuer still owns the input, so the trailing Check succeeds.

A second complete check in unchanged Core detects the removal. The [candidate](../candidate.patch) shared the earlier result across a local transition. Although the transition itself has no callback, the earlier result was already stale. A successful return here means ValidateStored returned to the operation callback. No application-level document delivery is inferred.

| Mutation timing | Unchanged Core | Stored-container patch | Private gates only |
|---|---:|---:|---:|
| Before container ownership answer | 56/56 | 56/56 | 56/56 |
| Following input ownership callback | 56/56 | 48/56 | 56/56 |

The matrix covers eight positions, two timings and seven interruptions. Cancellation, source revocation, issuer unavailability, origin loss, authority change and callback exceptions retained the expected behavior. Container loss in the following input callback accounts for all eight differences. The return cases cover empty, single and two-cell values. The extra authority calls occurred at entry, between governing and declared types, between declared and actual types in each cell, and at the transition to the second cell.

The previously recorded 42.6% timing improvement cannot justify a change in refusal behavior. Retain the original receipt as historical evidence. Wider qualification of this patch stops here.

## Separate private gate comparison

The [alternative](private-gates.patch) starts at unchanged Core and replaces two private object gates with System.Threading.Lock. It leaves all lock blocks, callbacks and the shared snapshot lifetime unchanged. See the [experiment basis](LOCK-BASIS.md) and [results](gate-results.json).

The unchanged control passed 2,082 Runtime cases and 112 additional issuer checks in separate runs. The alternative passed the identical 2,194 names in one run. All three price routes retained their original outcomes. The two existing CS8619 test warnings remain.

| Pair | First process | Original ms | Private gates ms |
|---|---|---:|---:|
| 1 | Original | 3,096 | 2,845 |
| 2 | Private gates | 2,757 | 2,706 |
| 3 | Original | 2,814 | 2,604 |
| 4 | Private gates | 2,542 | 2,491 |
| 5 | Original | 2,777 | 2,988 |
| 6 | Private gates | 2,562 | 2,629 |

Each process measured the [same 48 retained reads](../../price-profile/README.md) with an uninstrumented local Runtime build and the other nine verified package DLLs. The median paired reduction was 1.95%. Two pairs were slower. The [predeclared consistency criterion](LOCK-BASIS.md) was unmet, so this alternative also stops. Neither experiment proceeded to full solution or conformance qualification.

## Reproduction

Use three independent scratch copies of the [pinned Core revision](https://github.com/Fytala-Charles/Bosak/tree/6a44484fca7c04e5835dcb6bb30a3abd691fc587) with its pinned QT3 fixtures. Put the [original boundary tests](../StoredGuardReviewTests.cs) and [issuer tests](IssuerBoundaryTests.cs) in tests/Bosak.XPath.Runtime.Tests in all three. Leave the first source untouched. Apply only candidate.patch to the second. In the third scratch copy, normalize QuerySourceSession.cs and QueryProviderOperationScope.cs from CRLF to LF before applying private-gates.patch. Use LF patch files and git -c core.autocrlf=false apply --no-index from the scratch root. Keep each TRX separately.

```powershell
dotnet test tests/Bosak.XPath.Runtime.Tests -c Release --filter FullyQualifiedName~IssuerBoundaryTests --logger "trx;LogFileName=issuer.trx"
```

The deliberately rejected candidate should fail exactly eight cases. From the Schema root, run the verifier with all three TRX paths in order. With no arguments it checks the saved differences and timing calculations only.

```powershell
python -B docs/schema-rc-readiness/price-guard-experiment/issuer-review/verify.py control.trx candidate.trx gates.trx
```

## Next decision

Keep the issuer tests as regression controls. The [consumer comparison](../../price-consumer/README.md) tested selective reads without changing the engine. Preserve every provider-facing check until an alternative has demonstrated equivalent refusal behavior. RC promotion remains on hold.
