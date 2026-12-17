# Price integration assessment protocol

16 December 2026. Recorded before execution. Diagnostic only. No engine changes, normative adoption, new API commitment or conformance gate changes.

Use the [public Core example](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/integrations/Schema/Example/PriceExample.cs) and its [integration tests](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/integrations/Schema/Tests/OpenSchemaIntegrationTests.cs). The [plan](plan.json) SHA-256 over LF bytes is `e3e569fc67dd67a224adc1fab1163cd1f91f15d3bfa374bdc58a51455bd4b62a`. Verify the original Git blobs before building. Use the existing [signed beta.12 payloads](../BETA12-PUBLICATION.json).

The example resolves exactly one namespace and one schema hint. Its type extends built-in decimal with a required string attribute. No declaration recurses. Call the original Transform method, check both type flags, amount 12.50, total 15.00, unchanged caller XML and absent source annotation. Expect XTTE1510 for the three negative cases. Assess identical inputs through scalar and node sessions with the original schema under a closed URI. Forecast Valid with decimal and currency reads for the positive case, Invalid for the other three. Preserve any compile refusal as a separate outcome.

Use three fresh processes per route. Measure the first complete operation, then sequential batches of 1, 8 and 64 positive inputs, with and without a synthetic 16 KiB XML comment before the root. Expect unchanged values. Each example call includes compilation. Reuse native sessions after first compilation. Measure allocation and elapsed time independently of forced collections. For admitted native models, retain eight documents, expect the ninth to throw InvalidOperationException, release all and require re-admission. The eight-document ceiling is a diagnostic configuration. No workload service target or production concurrency claim follows from these examples.

## Follow-up measurement

The initial batch timings suggested a large gap between retaining documents and reading values. Before repeating the runs, add three separate eight-operation checks after the batches. Measure assessment with immediate disposal and no typed reads, then repeated price reads and repeated currency reads on one retained document. Keep the original inputs and outcome expectations. These checks isolate public operations without attributing cost to a specific implementation detail.
