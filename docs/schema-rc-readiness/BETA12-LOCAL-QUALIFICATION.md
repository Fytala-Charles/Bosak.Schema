# Bosak.Schema beta.12 local qualification

16 December 2026

[PR #202](https://github.com/Fytala-Charles/Bosak.Schema/pull/202) merged at `8430f069f86a9b903d3e5d9508267bdaaf3ce770` with tree `86031cab79bc8aef45e9b3f8a4d385febf19c1c5`. [Main CI](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/49779782897) passed. The [checkout correction](BETA12-CHECKOUT.md) preserves the frozen sample bytes.

The isolated unsigned build from the local annotated tag `v0.56.0-beta.12` produced archive SHA-256 `113c92e5614bb281a2e086038ba62f1059be23bc7d28982f7bce624bb968c945`. The [local receipt](BETA12-LOCAL-QUALIFICATION.json) records the package DLL, dependencies, API comparison and replay hashes. Hosted artifacts require their own verification.

- All 32,377 package-only tests passed. Their names match the public portion of the 34,803 source tests, which include 2,426 internal tests. These totals overlap.
- All nine Core 1.86.0 archive hashes match the verified baseline. Reflection against signed beta.11 retains 55 exported types and 663 member rows without differences.
- Both historical samples retain their beta.11 results of 79/79 and 747/748. The earlier notation discrepancy remains open.
- All 196 independent verdicts match the [audit](audit-97/README.md), including 131 unsupported cases. The additional frozen and assessment-year replays also match.

Keep the [measured compiler costs](audit-97/profile/README.md) under review. The next step is hosted preparation with publication disabled. NuGet publication requires a separate decision.
