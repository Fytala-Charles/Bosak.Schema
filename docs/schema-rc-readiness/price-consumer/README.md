# Reading only the values a price consumer needs

16 December 2026 | [Protocol](PROTOCOL.md) | [Diagnostic](Program.cs) | [Measurements](results.json) | [Independent replay](repeat.json)

**Assess the entire document. Read each required field once.** For a consumer that only reports the price and total, skipping the currency read roughly halved native elapsed time. The schema still requires currency. A caller that returns currency, selects a tax rate by currency or checks currency policy must keep that read.

The [original price workload](../price-beta12/README.md) already reads the amount and currency once each through the native API. There is no duplicate native read to remove when both fields are needed. The XSLT stylesheet uses the same atomization expression three times. Binding that expression to one variable gave no consistent timing advantage.

## What changed in the diagnostic

- The full native projection reads the decimal and currency after successful assessment. The amount-only projection reads the decimal, uses it for the amount and total, and returns no currency. Neither keeps a document or value across calls. Both use a one-document session limit. The calculation uses .NET decimal for these two small inputs only.
- Each XSLT version imports the same schema with the original restricted in-memory resolver and keeps strict validation. The second version binds `data($assessed/*)` to one local variable for the atomic type test, amount and total. Both compile once before timing. The experiment counts source expressions, with no claim about how often the engine internally atomizes a node.
- The [signed beta.12 package](../BETA12-PUBLICATION.json), nine Core dependencies, public example and earlier issuer controls remain unchanged. No engine optimization or persistent cache is involved.

## Correctness

The original EUR 12.50 input yielded 15.00, the USD 3.75 control yielded 4.50, and repeating EUR yielded the original result. Both XSLT variants matched the public example's serialized output exactly, including declared and atomic types. Caller XML stayed unchanged and the input root remained unannotated.

All three negative cases (malformed decimal, missing currency and unexpected child) returned Invalid with no document through both native sessions, and XTTE1510 through both XSLT versions. Each native projection checked cancellation before assessment and immediately after reading the amount. Cancellation produced no result. Reads on disposed documents failed, and the next valid input succeeded. These checks cover operation-local consumption. They establish no new authority or lifetime contract.

## Measurements

The table shows median elapsed time per batch over four fresh processes on Windows with .NET 10.0.11. The last column is the median of the four paired percentage reductions. Each process alternated the two valid prices. Variant order reversed between processes. Timings include output checks and exclude compilation.

| Route and batch | Original ms | Changed ms | Paired reduction |
|---|---:|---:|---:|
| Scalar, 8 assessments | 1,230.15 | 582.84 | 51.7% |
| Node, 8 assessments | 1,237.14 | 642.85 | 47.6% |
| XSLT, 100 transforms | 76.54 | 71.64 | 4.6% |

Each native batch dropped from 16 public reads to eight. Managed allocations on the caller thread fell from about 5.28 MB to 2.76 MB. All eight pairs per native route favored the narrower projection across the two builds. The independent replay measured 50.4% and 48.8% median paired reductions respectively. This saving depends on reducing the requested output.

The second XSLT variant was faster in two pairs and slower in two on each build. Whichever stylesheet ran second was faster. Median caller-thread allocation was identical at 4,053,600 bytes per batch. Keep the existing stylesheet unless a local variable improves readability. These observations do not set production budgets or justify RC promotion.

## Reproduce

From the Schema root, supply a public Core clone containing the pinned revision in the [original plan](../price-beta12/plan.json). Use Python 3.11 or later and .NET SDK 10.0.301.

```powershell
python -B docs/schema-rc-readiness/price-consumer/replay.py /path/to/Bosak --output consumer-run.json
```

[Replay](replay.py) checks the source, frozen plan and ten DLL identities, builds in temporary storage and checks outputs, refusals and read counts across four new processes. Use `--cache` for a populated offline NuGet cache and omit `--output` to verify without recording a new file.
