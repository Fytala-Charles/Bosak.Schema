# Release readiness after Core PR #512

17 December 2026

**Keep Schema on signed 0.56.0-beta.12 with Core 1.86.0.** The compatibility checks passed. The coverage and workload decisions below remain open. No version, dependency, production source or release workflow changed.

## What was verified

Schema [151d0844](https://github.com/Fytala-Charles/Bosak.Schema/commit/151d08447c8a34da9086beb9a655324dc4f27f4d) has the same source and tests as [the published tag](BETA12-PUBLICATION.md). The Release build used SDK 10.0.301.

| Check | Result |
| --- | --- |
| Source suite | 2,426 internal and 32,377 public tests passed, zero failed or skipped |
| Signed package consumers | 32,377 passed, zero failed or skipped. These repeat the public suite against the published binaries. |
| Tooling and release controls | 21 tool tests, 36 Python release tests and 22 Node tests passed |
| Package identity | Both NuGet archives matched the [beta.11](BETA11-PUBLICATION.json) and [beta.12](BETA12-PUBLICATION.json) SHA-256 receipts. All ten Bosak DLLs in the package test directory matched the beta.12 replay receipt. |
| API comparison | Reflection found identical exported type names, attributes, bases and interfaces and identical declared public member signatures and attributes across 55 types and 663 members. |
| Frozen samples | Verified the comparison tool and inputs against the publication receipt. All 13 fresh output hashes matched. The [audit verifier](audit-97/REPLAY.md) passed. |

## Advisor behavior

[Core PR #512](CORE-ADVISOR-OWNER-DECISION.md) changed remarks and tests only. All six hosted checks passed on merge commit 2d0fae83. The separate signed package replay used the original public advisor fixtures pinned to 6a44484f. Those fixtures did not change in the merge.

The [20 initial observations](price-advisor-contract/README.md) and [32 delivery controls](price-advisor-proposal/README.md) reproduced the withdrawal behavior. All [156 cases](price-advisor-sequences/README.md) passed in two processes, including 28 interruptions. No caller received a partial sequence. A later evaluation refused delivery while ownership remained withdrawn. These probes use a custom advisor. They do not establish native support for revocation or justify removing any authorization checks.

## Consumer replays

The [price workload](price-beta12/README.md) reproduced the four recorded outcomes on each path in three fresh processes per path. The [XSLT comparison](xslt-beta12/README.md) reproduced all ten cases in nine processes. Both native sessions still refused the recursive model. These checks verify outcomes and do not establish production performance budgets.

## Conditions for reconsidering an RC

- Classify the 131 unsupported instances in the [196-case audit](audit-97/README.md) against the intended scope. Preserve the [earlier notation discrepancy](../unused-notation/EARLIER-SAMPLE-DISPOSITION.md) separately.
- Decide whether the recursive choice accepted by the existing XSLT consumer must work in the native sessions. Keep the existing consumer path for workloads that need it.
- Agree on required price fields, document sizes, latency and memory limits before accepting a performance target. Keep the [rejected optimization](price-guard-experiment/issuer-review/README.md) out of production.
