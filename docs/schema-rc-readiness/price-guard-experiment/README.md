# Stored container validation experiment

16 December 2026 | [Basis and boundaries](ADOPTION.md) | [Candidate patch](candidate.patch) | [Boundary tests](StoredGuardReviewTests.cs) | [Results](results.json)

**Rejected after [issuer mutation testing](issuer-review/README.md).** The following measurements describe the original experiment. Eight later controls exposed changed refusal behavior. In four alternating pairs on one Windows machine, the median total for 48 retained reads fell from 3,370 to 1,935 ms, a 42.6% reduction. Every pair favored the candidate. A read still reaches over a million monitor entries at the three measured sites. No production source, published package or gate changed.

## What was shared

The [original profile](../price-profile/README.md) traced both native sessions to repeated container, node and ownership checks. At [Core 1.86.0](https://github.com/Fytala-Charles/Bosak/blob/6a44484fca7c04e5835dcb6bb30a3abd691fc587/src/Bosak.XPath.Runtime/Vm/QueryTypedContainer.cs), ValidateStored begins with a container check followed by another inside OwnType. Each ownership call also ends with a complete check. The next precondition can reuse that successful check across local immutable cell reads and loop movement.

| Boundary | Candidate behavior |
|---|---|
| Entry and governing type | OwnType performs the opening check, calls the authority and checks the container on success. |
| Declared and actual types | Each call keeps its authority check and full successful postcondition. Only local cell fields intervene. |
| End of cell | Retain the origin check, payload validation and full container check. The last check also covers return. |
| Empty array | Governing ownership still ends with a complete check. |
| Failed ownership or callback | Preserve the original immediate refusal or exception. No result or guard is cached across reads. |

For N stored cells the full container checks per validation fall from 4 + 5N to 2 + 3N. One-cell reads call ValidateStored six times. The authority still sees governing, declared and actual types in order. **The number of calls to the issuer's container and availability checks changes.** Testing side effects and revocation at those boundaries remains important before promotion.

## Results

The uninstrumented control and candidate were separate Release builds from the same pinned revision. For price measurements each replaced just the Runtime DLL in a private copy of the signed-package probe. The other nine Bosak DLLs matched the [published inventory](../BETA12-PUBLICATION.json). These are local comparisons. The signed package stays unchanged.

| Elapsed ms, 48 reads per process | Control | Candidate |
|---|---:|---:|
| Pair 1, control first | 3,664 | 2,224 |
| Pair 2, candidate first | 5,068 | 2,722 |
| Pair 3, control first | 3,076 | 1,517 |
| Pair 4, candidate first | 3,059 | 1,646 |

Each process warmed the operations and summed twelve price and twelve currency reads through each session. The table excludes assessment and the private monitor control. No process reported additional monitor contention during these blocks. The timing comparison ran after both test suites and both application replays finished. It measures this specific small document and does not predict production throughput.

| Per retained read, separate counter builds | Control | Candidate |
|---|---:|---:|
| ValidateStored | 6 | 6 |
| CheckContainer | 54 | 30 |
| CheckStored | 1,002 | 570 |
| CheckFacts | 3,023 | 1,727 |
| CheckLive | 70,527 | 40,287 |
| CheckSource | 607,758 | 347,214 |
| Monitor entries at three sites, lower bound | 2,113,028 | 1,207,172 |

Two processes per counter build agreed across both values and sessions. The control reproduced the original method inventory. The [three-site calculation](../price-profile/README.md) fell 42.9%. Assessment with immediate disposal stayed at nine entries. Nested counts overlap.

## Controls and limitations

Both Runtime suites passed the same 2,082 cases with zero skips. They include 2,038 original tests plus four success cases for 0, 1, 2 and 8 cells and 40 interruption cases. The interruptions cover cancellation, unavailable source or issuer, lost origin, input or container ownership, authority denial and callback exception at each of five authority calls across two cells. The [price workload](../price-beta12/README.md) reproduced every recorded XSLT, scalar and node outcome, including negative inputs, eight-document capacity and recovery.

The first scratch baseline inherited the parent Schema build policy. Separating the Core build settings exposed 51 missing-fixture failures. Both reported runs used identical isolated settings and the nine required files from the pinned QT3 revision. Two existing CS8619 warnings appeared in the clean test build. No tests were removed. The full solution, standalone conformance gates and retained callers were outside this isolated experiment.

The subsequent issuer review stopped qualification before wider testing. Production workload limits remain open.

## Verification and reproduction

Run the following with a public Core clone containing the pinned revision. The [verifier](verify.py) reconstructs the candidate in a temporary directory, checks its SHA-256, compares stored inventories and recalculates read totals. It does not rerun tests.

```powershell
python -B docs/schema-rc-readiness/price-guard-experiment/verify.py /path/to/Bosak
```

For fresh runs use two isolated copies of the pinned Core source with the QT3 submodule at `201a6e466940cdfc727f4babfedcde5332b9f578`. Copy StoredGuardReviewTests.cs to tests/Bosak.XPath.Runtime.Tests in both. Apply candidate.patch to only the candidate with LF checkout. Run `dotnet test tests/Bosak.XPath.Runtime.Tests -c Release` in each. Record the sorted test names, including duplicates, joined with LF and no final newline.

Build the [price harness](../price-beta12/PriceReview.csproj) and [profile probe](../price-profile/ProfilePrice.csproj) with PriceSource set to the pinned Core integrations/Schema/Example/PriceExample.cs. In disposable output copies substitute the corresponding Runtime build. Run PriceReview with the frozen price plan, each of scalar, node and xslt, and a fresh output JSON. Run ProfilePrice with the same plan, mode unmodified-probe and a fresh output JSON for each timing process. For counts use the [counter script](../price-profile/count.py) in a scratch copy, substituting the corresponding QueryTypedContainer.cs immediately after extraction and before inserting counters. Keep timing and counter builds separate.
