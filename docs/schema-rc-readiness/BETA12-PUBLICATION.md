# Bosak.Schema beta.12 publication and RC review

16 December 2026

**Use [signed beta.12](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.12) as the comparison baseline. Hold RC and stable promotion.** The package passed release checks. The independent sample leaves 131 instances unassessed, and the intended native XSLT workload still needs explicit coverage and resource limits.

## Published package

[Preparation 49840466992](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/49840466992) built [tagged source 8430f069](https://github.com/Fytala-Charles/Bosak.Schema/commit/8430f069f86a9b903d3e5d9508267bdaaf3ce770) with [controller 151d0844](https://github.com/Fytala-Charles/Bosak.Schema/commit/151d08447c8a34da9086beb9a655324dc4f27f4d). The CLI and MSBuild both selected SDK 10.0.301. Reconstructing the manifest from the downloaded artifacts reproduced the logged SHA-256.

[Publication 49850390717](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/49850390717) used that manifest and package without rebuilding. The NuGet repository signature verified. The signed archive adds only the signature to the ten reviewed entries, all byte-identical. The [publication receipt](BETA12-PUBLICATION.json) records the archive contents, dependencies, test inventory evidence and replay hashes.

| Object | SHA-256 |
|---|---|
| Reviewed manifest | `671930468231c52f23c0bede7c59e4c747230495f00baeaf672b44a3bdea74ee` |
| Prepared package | `0b595cb91ffd63e1402db45a5b9e80f476e104ea55400614690fc5e0a8e28a80` |
| Signed NuGet package | `3e8c3e42d6a5c37987fe997a383eb6e28ca1907b17290096fb763716c98c0fae` |

All 34,803 source tests passed, including 32,377 public tests. A fresh NuGet.org restore passed those same 32,377 tests with an identical inventory. All nine signed Core 1.86.0 dependencies matched the baseline. The legacy and published-alpha comparisons retained 124 and 23 cases per lane respectively.

The [SDK controls](PREPARATION-SDK.md) supersede the first preparation for release purposes. The hosted DLL and local normalized-path build differ in 72 bytes across the COFF timestamp, module ID, CodeView timestamp and GUID, and PDB checksum. All other bytes match. Cross-host binary reproducibility remains open. The package excludes the hosted PDB.

## Signed replay

The [audit consumer](audit-97/REPLAY.md) ran with the DLLs restored from NuGet. All 13 output hashes matched the [local qualification](BETA12-LOCAL-QUALIFICATION.json), including the repeated date contexts. Both native sessions agreed on each of the following samples. Each instance counts once per sample.

| Frozen sample | Correct valid | Correct invalid | Unsupported | Wrong verdicts |
|---|---:|---:|---:|---:|
| Gap-focused, 79 | 50 | 29 | 0 | 0 |
| Earlier, 748 | 470 | 277 | 1 | 0 |
| Independent, 196 | 41 | 24 | 131 | 0 |

The earlier sample retains the [notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) for `anyURI_a002_1337.v`. The [independent review](audit-97/README.md) used valid schemas and a closed catalog on 1 January 2026 UTC. Its 131 refusals include 81 expected-valid and 50 expected-invalid instances. These samples cannot establish general conformance or invalid-schema rejection.

## Workload review

The [first comparison](xslt-beta12/README.md) completed the synthetic workload below. The [public price example](price-beta12/README.md) independently confirmed typed values and exposed a need to profile native reads. The [typed-read profile](price-profile/README.md) identifies repeated checks. Production workloads and resource limits remain open.

## Original review plan

Keep feature expansion paused. Use a small native XSLT import and validation workload to determine which refusals affect intended users. Keep the existing XSLT gate unchanged. Record the actual engine path so results from XmlSchemaSet stay distinguishable from native execution.

1. Select an imported schema with a local dependency. Freeze the catalog, valid and invalid instances, an invalid schema, an unsupported construct and a capacity-limit case. Record expected outcomes before execution.
2. Compare both native sessions and the consumer path. Preserve diagnostic phase and distinguish instance invalidity from schema errors, unsupported features and exhausted limits.
3. Extend the [compiler memory review](audit-97/profile/README.md) with cold compilation, repeated validation, retained nodes and disposal on representative documents. Agree limits for the supported workload before deciding on RC scope.
