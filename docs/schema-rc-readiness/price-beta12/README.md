# Price validation and typed reads on signed beta.12

16 December 2026 | [Protocol](PROTOCOL.md) | [Frozen inputs](plan.json) | [Results](results.json) | [Release receipt](../BETA12-PUBLICATION.json)

**Prioritize the cost of native typed reads for this workload.** The price stylesheet needs no recursive content. Both native sessions accepted its schema and agreed with the XSLT consumer on the four input documents. The recursive choice in the [earlier comparison](../xslt-beta12/README.md) remains a separate coverage gap.

## Application and catalog

The [public Core example](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/integrations/Schema/Example/PriceExample.cs) imports only `price.xsd` for `urn:bosak:example:prices`. Its resolver supplies the embedded schema and rejects other requests. The global price element uses a named complex type with decimal content and a required string currency. The schema contains no other imports, includes, recursive types or recursive element references.

The [diagnostic](Program.cs) calls the original Transform method, which compiles the stylesheet each time. It reads the same embedded schema constant for the native closed catalog. The two native sessions independently assess the XML and read the amount and currency. They do not execute the stylesheet. This is a public application example with four [integration inputs](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/integrations/Schema/Tests/OpenSchemaIntegrationTests.cs). Production document distributions and service targets remain unknown.

| Input | Existing XSLT consumer | Scalar and node sessions |
|---|---|---|
| EUR 12.50 | Both type flags true, amount 12.50, total 15.00 | Valid, decimal 12.50 and currency EUR |
| Malformed decimal | XTTE1510 | Invalid |
| Currency omitted | XTTE1510 | Invalid |
| Unexpected child | XTTE1510 | Invalid |

The caller's serialized XML stayed unchanged and the input root remained unannotated. The XSLT error code is the observed result for each expected invalid instance. All payloads matched the signed Schema DLL and nine Core 1.86.0 DLLs.

## Measured costs

Medians from three fresh Windows processes per route with .NET 10. First use includes compilation, validation and value checks. Each batch processes sequential copies of the original 68-byte price or adds an XML comment with 16,384 ASCII characters before the root. The comment increases parse and retention costs without adding schema components. The XSLT path includes caller checks, arithmetic and serialization. Native batches reuse the session, assess each document, read both values and dispose the document. These operations have different scopes.

| Route | First use, ms | 64 prices, ms | 64 padded, ms | Managed allocation for 64 original prices, bytes |
|---|---:|---:|---:|---:|
| Original XSLT example | 390.523 | 83.098 | 102.036 | 29,868,064 |
| Native scalar | 399.566 | 9,319.300 | 9,525.598 | 42,210,184 |
| Native node | 398.740 | 9,633.889 | 9,746.096 | 42,278,096 |

### Isolating the native operations

| Eight operations, elapsed ms | Scalar | Node |
|---|---:|---:|
| Assess and immediately dispose, no reads | 0.376 | 0.361 |
| Read price from one retained document | 450.683 | 453.075 |
| Read currency from the same document | 442.684 | 449.808 |

Both read checks remain expensive even with the document held open. The follow-up measures whole public operations and cannot identify the internal cause. The [follow-up profile](../price-profile/README.md) measures CPU and locates repeated monitor entry in nested checks. Preserve exact decimal values, input ownership and invalid-instance behavior.

### Capacity and memory

Both sessions held eight documents under the configured eight-document limit. A ninth assessment raised the documented InvalidOperationException for snapshot capacity. After disposal both accepted a fresh document. For both routes, the median increase in live managed bytes while holding eight documents was 28,288 for original prices and 289,920 for padded prices. Forced collections bracket each measurement outside the timer. These deltas include harness overhead and exclude unmanaged memory. They cannot establish a safe production concurrency limit.

The [consumer comparison](../price-consumer/README.md) shows when the separate currency read can be omitted. Keep the RC decision open. Confirm a target batch latency, representative document sizes and simultaneous ownership requirements with a consumer before setting resource budgets. No engine behavior, dependency pin or conformance gate changed.

## Reproduce

From the Schema root, supply a local public Core repository containing the pinned revision. The script reads committed blobs without switching branches. It checks the input hashes, builds the diagnostic in a temporary directory, verifies all ten package and DLL hashes, and compares outcomes and measurement stages across nine fresh processes. Individual timings may vary. Each process has a 120-second watchdog.

```powershell
python -B docs/schema-rc-readiness/price-beta12/replay.py /path/to/Bosak --output price-run.json
```

Use Python 3.11 or later and .NET SDK 10.0.301. An optional `--cache` points to an existing NuGet cache for offline replay. Omit `--output` to verify without saving a new file.
