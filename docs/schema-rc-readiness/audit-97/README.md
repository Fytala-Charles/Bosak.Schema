# Bosak.Schema release readiness review

16 December 2026 | [Reviewed commit](https://github.com/Fytala-Charles/Bosak.Schema/commit/8d4c4fe1eefa467d1b8e6e78696bee7fa1dc8348) | [Published beta.11](../BETA11-HOSTED-PREPARATION.md#registry-publication)

**Pause new features and prepare a reviewed beta. Hold RC and stable promotion.** The branch retained every published match in this sample and passed local integration tests against signed Core 1.86.0. Before an RC, define the supported workloads, investigate the higher memory use and run hosted qualification on the final revision. The independent sample leaves substantial uncertainty about wider schema support.

## Independent comparison

Selection preceded execution. The [protocol](PROTOCOL.md) and [input hashes](FREEZE.json) fix 196 original instances from 178 groups at [W3C xsdtests revision 7bc3365](https://github.com/w3c/xsdtests/tree/7bc3365c652a322f3d762021b3879eb92dae7e30). Nineteen of 20 categories supplied eligible cases. No unused override group met the filters. Groups and payload blobs from ten prior samples were excluded. The tests use valid schemas, local catalogs, bounded inputs and a fixed 1 January 2026 UTC context. They do not measure invalid-schema rejection, external resource handling or general conformance.

| Outcome | Signed beta.11 | Local .97 | Reviewed rebuild |
|---|---:|---:|---:|
| Expected valid, accepted | 38 | 41 | 41 |
| Expected invalid, rejected | 23 | 24 | 24 |
| Unsupported | 135 | 131 | 131 |
| Wrong verdict or execution error | 0 | 0 | 0 |
| Session disagreements | 0 | 0 | 0 |

All 61 earlier matches remained. The four gains are d4_3_15v14, d4_3_15v19 and both open003 instances. [Individual decisions](CASES.json) count each instance once. Both candidate builds produced identical public replay bytes. The sample deliberately spans many combinations of features and cannot supply an overall support percentage.

| Assigned category | Instances | Beta.11 matches | Rebuild matches |
|---|---:|---:|---:|
| assert | 11 | 3 | 5 |
| assertion | 8 | 4 | 4 |
| alternative | 11 | 0 | 0 |
| openContent | 3 | 0 | 2 |
| keyref | 12 | 3 | 3 |
| unique | 10 | 1 | 1 |
| key | 10 | 0 | 0 |
| override | 0 | 0 | 0 |
| redefine | 10 | 0 | 0 |
| include | 11 | 3 | 3 |
| import | 12 | 0 | 0 |
| anyAttribute | 11 | 7 | 7 |
| any | 14 | 0 | 0 |
| extension | 11 | 1 | 1 |
| restriction | 11 | 10 | 10 |
| list | 10 | 10 | 10 |
| union | 10 | 9 | 9 |
| choice | 11 | 1 | 1 |
| all | 10 | 6 | 6 |
| sequence | 10 | 3 | 3 |

The [diagnostic replay](REFUSALS.json) agrees with both public sessions. Of 131 refusals, 50 occurred during catalog assembly and 81 during schema compilation after assembly. Of the 131 instances, 81 expected valid and 50 expected invalid. The largest first messages involved unsupported schema attributes and identity paths requiring a prefixed child (17 each). The first message cannot establish every missing feature. Before extending the engine, check which of these cases occur in the intended XSLT import and validation workloads.

## Revision and integration checks

The [branch inventory](BRANCH.json) covers the 88 commits from `89ada698` on main to `8d4c4fe1`. Every one of the 72 production changes includes tests and documentation. The net change touches 40 source files (+6,468 / -300), 58 test files (+8,902 / -0), 615 documentation files, the roadmap and Git attributes. No workflow or build-tool changes occurred in that range. The published baseline is a different revision, `212d8a06`.

This review checked the history, aggregate changes, selected code paths and runtime evidence. A line-by-line review of all 88 commits remains open. Start with `NativeNestedSchema.cs` (2,969 added lines), where type resolution, occurrence budgets and nested attribute selection interact. Then review catalog composition, strict suffix handling and identity fields. In the newest path, registration must include the derived attribute, the element declaration must remain the original one, and blocked selection must fail. The focused declaration and public-session tests passed in the full run.

The [previous .97 archive](../FOLLOWUP97-QUALIFICATION.json) carries parent revision `9046768d` in its assembly metadata. A [fresh local build](REBUILD.json) from committed sources reports `8d4c4fe1`. Both archives have the same development version and different hashes. Keep them isolated. Use a new version and a clean, approved source revision for hosted preparation.

- The Release build had zero warnings and errors. All 2,426 internal and 32,376 public tests passed. The isolated package replay passed the same 32,376 public tests. Test names and multiplicities matched the previous .97 run.
- The [original API comparison](API.json) and [rebuild comparison](REBUILD-API.json) retained 55 exported types and 663 reflected members. This check covers the measured signatures. Consumer behavior still needs separate review.
- The public comparison used [identical runner and dependency files](BINARIES.json) except for the Schema DLL. The isolated package restore verified nine Core 1.86.0 archives against prior hashes. The local package and the test output used the rebuilt assembly.
- A [repeat of the earlier reviews](RECHECK.json) retained the 151 frozen matches. In the separate 41-case review, 30 match in 2026 and 29 in 1970 and 2001. The earlier dates retain the known assert_034 mismatch. Eleven are unsupported at all three dates. Keep these reviews separate from the independent sample.

## Resource observations

The [local measurements](TIMING.json) use only the 61 shared matches in 58 groups. Each process runs both session types, including startup, catalog compilation, assessment and result serialization. We alternated order, discarded round zero and took medians over five processes per build. Windows peak working set was sampled while each process was alive at approximately 20 ms intervals. Each output was checked against the shared results.

| Work in one process | Beta.11 elapsed | Rebuild elapsed | Beta.11 peak | Rebuild peak |
|---|---:|---:|---:|---:|
| One pass | 630 ms | 781 ms | 69.7 MiB | 84.4 MiB |
| Twenty copies | 2,082 ms | 2,168 ms | 83.0 MiB | 102.1 MiB |

Median peak working set increased by 21% and 23%. Elapsed differences were 24% and 4%. These short, single-machine observations include process and harness overhead. They do not establish a leak, steady-state throughput or a performance guarantee. Profile compilation separately from repeated validation and retained node data. Repeat on representative documents and agree resource budgets before signing off.

## Release decision

1. Keep schema feature expansion paused. Review the concentrated compiler changes and confirm the behavior of Invalid versus Unsupported on consumer workloads, including invalid schemas and capacity limits.
2. Run the existing hosted build, compatibility, signing and clean-consumer checks against the final reviewed revision. Recheck the two published frozen cohorts and document any lost match. No publication or merge occurred during this audit.
3. Use a limited schema-aware XSLT assessment to select the next interoperability fixes. Preserve the existing basic XSLT gate. Defer wider XmlDb migration until a consumer requirement justifies it.

[Replay instructions](REPLAY.md) describe the evidence and local verification commands.
