# Importing a quantity schema and validating a strict copy

16 December 2026 | [Signed beta.12](../BETA12-PUBLICATION.md) | [Protocol](PROTOCOL.md) | [Frozen cases](plan.json) | [Observed results](results.json)

**Keep RC promotion on hold.** Both native sessions agreed across all ten cases, including all three invalid quantities. The existing XSLT consumer accepted a recursive model that neither native session could compile. Consumers relying on that model would lose coverage if switched to native validation.

## What ran

The [diagnostic](Program.cs) uses a root schema with a required local include. The included file defines the positive integer type used by the root element. Each native session receives an in-memory catalog with absolute example URIs. The XSLT compiler receives identical UTF-8 bytes from an isolated directory and an explicit per-file byte limit. The stylesheet imports the root and copies the input element with strict validation. Successful copies must equal the input XML tree.

[SchemaAwareXslt](../../../src/Bosak.Schema/SchemaAwareXslt.cs) configures the Core compiler and a restricted resolver. Core uses XmlSchemaSet for this operation. The native sessions assess the same instances separately. The experiment leaves engine routing and conformance gates unchanged.

| Input or boundary | Native scalar and node sessions | Restricted XSLT |
|---|---|---|
| Quantity 17 | Valid | Unchanged copy |
| Text bad, zero below the facet, or 2147483648 above the integer range | Invalid at assessment in each case | XTTE1510 at transformation in each case |
| Malformed dependency | Invalid at compilation | Resolver denied the file, then XTSE0220 |
| Duplicate named type | Unsupported at compilation, DeclarationShape | XTSE0220 after approval of the dependency |
| Missing dependency | Unsupported at compilation, ValueType | Resolver denied the file, then XTSE0220 |
| Nested recursive choice | Unsupported at compilation, DeclarationShape | Unchanged copy |
| 189-byte dependency with a 189-byte limit | Valid | Approved and copied |
| Same dependency with a 188-byte limit | Valid using the same in-memory catalog | Denied at acquisition, then XTSE0220 |

The XSLT diagnostic for malformed, missing and oversized dependencies reported the same undeclared type. Inspect resolver receipts and input identity before assigning a cause. The file limit only applies on the XSLT path.

## Two differences from the forecast

- The plan predicted Invalid for duplicate declarations. The [native compiler](../../../src/Bosak.Schema/Assessment/NativeDecimalSchema.cs) classifies duplicate named types as an unsupported declaration shape. This run establishes the behavior. A decision about changing that classification requires a separate contract and specification review.
- With one open document allowed, both sessions threw `InvalidOperationException` on a second assessment. The plan predicted Unsupported. The exception agrees with the documented [scalar](../../../src/Bosak.Schema/Assessment/NativeSchemaSession.cs) and [node](../../../src/Bosak.Schema/Assessment/NativeSchemaNodeDataSession.cs) contracts. After disposal both accepted another valid document. The first scalar diagnostic stopped at the caught exception. The completed diagnostic captures it at the capacity check so recovery also runs.

The recorded `match` fields compare observations with the original forecast. Replay checks the observed outcomes, including the two differences.

## Resource observations

Medians from three fresh Windows processes per route on .NET 10. Times exclude process startup and forced collections. Allocations cover the measured operation across managed threads. The first compile includes first-use costs. XSLT reuse includes transformation and serialization of an already parsed source. Native reuse includes parsing, assessment and disposal. The operations differ in scope.

| Route | First compile, ms | Compile allocation, bytes | 100 reuses, ms | Reuse allocation, bytes |
|---|---:|---:|---:|---:|
| Scalar | 160.024 | 2,681,688 | 2.108 | 2,714,608 |
| Node | 149.225 | 2,681,440 | 2.183 | 2,714,608 |
| Restricted XSLT | 130.041 | 539,336 | 56.426 | 9,150,640 |

Holding one native document increased median live managed memory by about 2 KiB in each session. The disposal measurement keeps the disposed wrapper reachable. Re-admission demonstrates capacity recovery. The small memory delta cannot establish complete reclamation or a production budget.

## Reproduce

From the repository root with .NET SDK 10.0.301 and Python 3.11 or later, run the following in PowerShell. Use a fresh output directory. The project is a standalone diagnostic outside the solution.

```powershell
$review = 'docs/schema-rc-readiness/xslt-beta12'
$out = 'obj/xslt-beta12'
dotnet build "$review/CompareXslt.csproj" -c Release --artifacts-path $out
if ($LASTEXITCODE) { exit $LASTEXITCODE }
python -B "$review/replay.py" "$out/bin/CompareXslt/release/CompareXslt.dll"
```

[Replay](replay.py) checks the frozen plan and ten DLL hashes against the publication receipt, then compares results and diagnostics across nine processes with a 120-second timeout each. Timing and allocation values vary. An optional second argument writes a new observation file exclusively for inspection.

## Next review

The [public price example](../price-beta12/README.md) exercises one existing stylesheet and its catalog. It needs no recursive content. Establish whether recursive content is required and whether the caller can distinguish compilation refusal, instance invalidity and capacity exhaustion. Measure the required document sizes and concurrency before setting limits. Keep the existing XSLT path available while that decision is open.
