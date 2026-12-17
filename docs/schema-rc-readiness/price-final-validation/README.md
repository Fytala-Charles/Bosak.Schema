# Ownership loss after the last container answer

16 December 2026 | [Protocol](PROTOCOL.md) | [Case results](results.json) | [Consumer](Program.cs)

**All eight late site 6 cases returned the expected value while the diagnostic wrapper reported ownership revoked.** Immediate denial at the same site stopped all eight reads. The remaining checks did not detect the simulated container-only change. The native beta.12 implementation reviewed below has no independent container revocation mechanism on this path.

## Observations

Each scenario covers the scalar and node APIs, amount and currency, and first and repeated reads. The public result was checked for decimal 12.50 or EUR. The wrapper changes its ownership answer only. The underlying payload remains intact.

| Scenario | Transport retrieved internally | Returned to caller |
|---|---:|---:|
| Unmodified signed baseline | Unobserved | 8/8 |
| Forwarding wrapper | 8/8 | 8/8 |
| Late loss at transport (site 5) | 8/8 | 0/8 |
| Immediate denial at final check (site 6) | 8/8 | 0/8 |
| Late loss at final check (site 6) | 8/8 | 8/8 |

The [unchanged injector](../price-revocation/inject.py) accepted the ninth container question at site 6. During the next input ownership callback it marked the wrapper revoked. Input and origin remained valid. No further container question reached the wrapper before atomization returned. The [consumer](Program.cs) sampled the flag before reset. In contrast, the immediate and site 5 controls produced `ArgumentException` with the message `Unissued typed container.` All 24 fresh-document recovery checks succeeded after reset.

The two diagnostic processes produced byte-identical receipts. A separate rebuild reproduced every row. Counts describe distinct scenarios once. The result extends the [earlier transition study](../price-revocation/README.md), which stopped at injections during sites 4 and 5.

## What the shipping provider checks

- Core [checks the container between two broader checks](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs#L97-L108). After the [final registered check](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L200-L204), [CheckStored](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryNodeFacts.cs#L104-L133) revisits node facts and component ownership. It does not ask the wrapper for container ownership again.
- The [Core API binding](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Api/Schema/SchemaAdvisorBinding.cs#L85-L100) compares input identities and delegates typed ownership to the advisor. Its input comparison has no revocation hook. The diagnostic adds that behavior outside the guarded issuer.
- The [native advisor](https://github.com/Fytala-Charles/Bosak.Schema/blob/8430f069f86a9b903d3e5d9508267bdaaf3ce770/src/Bosak.Schema/Assessment/NativeSchemaProvider.cs#L261-L274) checks a private issued value, its exact input, its original assessment and continued assessment ownership. The [value](https://github.com/Fytala-Charles/Bosak.Schema/blob/8430f069f86a9b903d3e5d9508267bdaaf3ce770/src/Bosak.Schema/Assessment/NativeSchemaProvider.cs#L411-L425) retains readonly references. [Input closure](https://github.com/Fytala-Charles/Bosak.Schema/blob/8430f069f86a9b903d3e5d9508267bdaaf3ce770/src/Bosak.Schema/Assessment/NativeSchemaInput.cs#L173-L215) affects both assessment and facts ownership. The injected flag has no equivalent in these predicates.

This is evidence about the simulated issuer. It does not establish a stale return from the signed native provider, prove safety under all concurrent changes or settle the contract for other advisors. Keep the existing guards. Before considering a Core change, review whether [advisor issuance](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Core/Schema/SchemaProviderContracts.cs#L369-L374) must remain stable for the assessment lifetime or may change independently. Another identical callback sequence would still have a last ownership answer.

## Replay

From the public Schema checkout use Python 3.11 or later, .NET 10, a public Core clone containing the [pinned revision](../price-beta12/plan.json) and a populated NuGet cache.

```powershell
python -B docs/schema-rc-readiness/price-final-validation/replay.py $core --cache $cache
```

The [runner](replay.py) verifies the original ten DLLs and injector hash, runs the signed [project](FinalPrice.csproj), rebuilds Runtime in temporary storage and checks all observed rows against the receipt. Use `--output fresh.json` for another receipt. Reproduction checks describe observed behavior without approving it as a conformance requirement.
