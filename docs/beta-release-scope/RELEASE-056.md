# Bosak.Schema 0.56.0 qualification and release gates

The target release line is **0.56.0**. The qualification input is the existing unpublished package `Bosak.Schema.0.56.0-alpha.0.114.nupkg`, built from the reviewed bounded chameleon candidate with signed Core 1.86.0. The final package version and prerelease designation are release decisions. [Package identity and original qualification](../chameleon-context/LOCAL-QUALIFICATION.json)

## Scope and compatibility

The proposed release carries the bounded native profile on [PR #128](https://github.com/Fytala-Charles/Bosak.Schema/pull/128). Its hosted checks passed on head `16dfa52b99137fbbc912adff9e4651303f79dcac`. That head adds only scope and corpus documentation to the qualified implementation at `e024c7441de6510bcc9625746b98559e6f1f6d97`. [Hosted check](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/46609124350)

- The published beta API inventory has zero removed reflected public types or member signatures. The retained invoice caller found one observed behavioral change. A namespaced decimal schema that previously returned Unsupported now compiles, and its original unqualified invoice assesses Invalid. [Compatibility review](COMPATIBILITY.md)
- The public invoice passed through both exact-package facades, with exact decimal values, equivalent output, capacity and cancellation recovery, and detached values surviving disposal. SKU and orders remain recorded Unsupported boundary probes. [Starter corpus](README.md)
- Fresh frozen replays reproduced prior records byte for byte. The pilot has 21 matches. The structural sample has 75 matches and 54 Unsupported. The datatype sample has 584 matches and 14 Unsupported. These are selected upstream samples. [Scope and samples](../SPECIFICATION_COVERAGE.md)

The fresh Release source suite passed **31,537** tests. The exact-package suite passed **29,299** overlapping public-consumer tests. The 54 release controls and six workload integrity controls passed. [Fresh qualification receipt](RELEASE-056-QUALIFICATION.json)

A fresh consumer restored the qualified package and nine signed Core dependencies from an isolated offline feed with an empty package cache. The build had zero warnings. Both invoice facades passed again with verified binary hashes. A separate retained-caller smoke test qualified the invoice root while keeping its children unqualified. The revised invoice assessed Valid and preserved exact decimal values 10 and 5. This rehearses installation of the qualified baseline. The final versioned release package still needs its own hosted preparation and registry verification. [Clean restore receipt](CLEAN-RESTORE.json)

## Approved scope

On 1 December 2026 the owner approved the bounded 0.56.0 profile and the public invoice as its initial consumer release gate. The approved namespace behavior admits a qualified decimal invoice root, preserves exact values and returns Invalid for the unqualified instance against the namespaced schema. SKU and orders remain recorded boundary probes. The beta designation remains open.

## Remaining release steps

1. Merge PR #128 after hosted checks pass on the exact reviewed head. Record the merged source revision.
2. Decide the prerelease designation and pin the approved package version, dependencies and release controller. The existing controller is pinned to the historical `0.5.0-beta.1` package version.
3. Prepare the versioned artifact and run the exact-package gate against it. Review its hash and obtain publication approval, then verify registry installation and the invoice workflow. [Publication precedent](../BETA1_RELEASE.md)

[Package preparation preflight](PACKAGE-PREFLIGHT.md)

## Merged beta candidate

[PR #137](https://github.com/Fytala-Charles/Bosak.Schema/pull/137) merged as `4bacf7d65bac49e2a1c0828f494bef459dc21266` after hosted verification. The planned version is `0.56.0-beta.1` with Core `1.86.0`. The current qualification targets 31,840 source tests and 29,509 package-consumer tests, with the historical retained compatibility lanes still gated. Invoice and SKU are positive catalog probes on this candidate. Orders remains a boundary probe. The earlier scope, package and compatibility receipts describe their original candidates.

The hosted controller pins the merged source and checks the exact package catalog, signed dependency payloads, and package contents. Qualification and review of the hosted artifact and its manifest precede publication.

## Published alpha upgrade qualification

The [first hosted preparation](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/46869335648) passed source, package consumer, and retained legacy tests. Its published-alpha binary swap failed 14 of 23 checks because the old Core 1.81.2 runtime lacks types required by the 0.56 package. The controller now rebuilds the same pinned consumer project against two clean package restores. It compares all 23 results and verifies the candidate upgrade uses the same package and signed Core 1.86.0 payloads as the main consumer suite.

The original alpha control asserts Core 1.81.2. The upgrade checkout changes exactly that assertion to Core 1.86.0. All other checks and the original source revision are preserved.

## Orders workflow in 0.56.0-beta.2

[PR #140](https://github.com/Fytala-Charles/Bosak.Schema/pull/140) merged as `a426e6331db1a1e830aaf3e2f2724518bacec90e` after hosted verification. The original orders catalog is admitted through both public facades. A mixed note may contain up to 15 children in an extended sole scalar sequence, with the remaining scalar slot reserved for the parent. The runtime reports an explicit capacity refusal above that bound. [Orders conformance evidence](../orders-mixed-occurrences/ADOPTION.md)

The beta.2 controller pins this source and gates 31,845 source and 29,514 package-consumer checks, including the original orders fixture. The retained legacy and alpha upgrade tests and signed Core 1.86.0 dependency checks still apply.

## Open-content and catalog conformance in the beta.3 candidate

[PR #156](https://github.com/Fytala-Charles/Bosak.Schema/pull/156) merged as `af9e89aa2cf88e8c805107128fa97c1d4059568f` after hosted verification. The local package restores as Bosak.Schema 0.56.0-beta.3, with the original open-content fixtures and recovered open205 catalog covered through both native facades.

The controller pins the merged source and expects 31,949 source and 29,616 package-consumer checks. The local package matches 756 frozen and beta-scope observations and 50 recovered-catalog observations. The package-only restore verified the exact Schema DLL and the signatures and payloads of all nine Core 1.86.0 dependencies. [Package summary](../schema-056-beta3/PACKAGE-SUMMARY.json) [Consumer identity](../schema-056-beta3/CONSUMER-IDENTITY.json) [Replay](../schema-056-beta3/REPLAY-SUMMARY.json)

The local package is unsigned. The source tag is local. Hosted preparation and manifest review precede publication.

The complete package-consumer suite passed all 29,616 tests against the local beta.3 artifact. The release controller passed 33 Python and 22 Node checks.

## Chameleon conformance in the beta.4 candidate

[PR #164](https://github.com/Fytala-Charles/Bosak.Schema/pull/164) merged at `45c0b1e351158b753a5369cf461a4ccfcc7bb814` after hosted verification. The local beta.4 package covers six new recovered upstream cases in wild011, wild012, ctE018 and ctE019 through both catalog facades.

The controller pins the merged source and gates 31,979 source and 29,626 package-consumer checks. The exact local package matches 756 frozen and beta-scope observations and 50 recovered-catalog observations. The package-only restore verified the Schema DLL and all nine signed Core 1.86.0 dependency payloads. [Consumer identity](../schema-056-beta4/CONSUMER-IDENTITY.json) [Replay](../schema-056-beta4/REPLAY-SUMMARY.json)

Nine of the eleven original recovered case IDs now match through both facades. The schE4 diagnostic exposes a location-free import refusal after making both namespaces absolute in a control. The original cases retain their namespace strings and conditions. [schE4 controls](../schema-056-beta4/SCH-E4-CONTROLS.json)

The exact package and source tag are local. Hosted preparation and manifest review precede publication.

The complete package-consumer suite passed all 29,626 tests against the local beta.4 package. The release controller passed 33 Python and 22 Node checks.

## Catalog composition in the beta.5 candidate

The controller pins the qualified merged source `fec4733ae24507553ab8e61090528ded9125b35e` and expects 32,099 source and 29,746 package-only consumer results. The native catalog accepts bounded unused location-free imports, literal relative wildcard namespaces, unused notation declarations, empty redefine, unresolved include, and unresolved relative import. The unchanged anyURI_a002 catalog assembles and reaches the unsupported notation public identifier. [Merged source CI](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47119630789) [Notation review](../unused-notation/ADOPTION.md)

A local preview of 0.56.0-beta.5 passed 2,353 internal tests, all 29,746 package-only tests, and 806 conformance observations against the reviewed candidate. Its package-only identity verified the exact Schema DLL and all nine signed Core 1.86.0 payloads. Hosted preparation applies the existing legacy and published-alpha compatibility gates and produces its own manifest for review. [Preview identity](../schema-056-beta5/PREVIEW-CONSUMER-IDENTITY.json) [Preview replay](../schema-056-beta5/PREVIEW-REPLAY.json)

## Published beta.5 baseline

NuGet accepted the exact hosted beta.5 artifact on 3 December 2026. A fresh registry download passed repository-signature verification and matched all reviewed package entries. The GitHub prerelease points to the same source tag. [Publication receipt](../schema-056-beta5/PUBLICATION.json) [NuGet](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.5) [GitHub prerelease](https://github.com/Fytala-Charles/Bosak.Schema/releases/tag/v0.56.0-beta.5)

## Conditional type assignment in the beta.6 candidate

The controller pins [qualified source c07077b6](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47335535423) and expects 32,246 source and 29,886 package-only results. Both native facades match five additional original upstream outcomes across typeAlternatives_005, typeAlternatives_004, and s3_12v11. The other 801 frozen observations match beta.5.

The local preview passed 2,360 internal tests and 29,886 package-only tests. Its 806 frozen observations match the reviewed CTA head, and all nine Core 1.86.0 dependency signatures and runtime payloads verify. Hosted preparation applies the existing legacy and published-alpha compatibility gates and produces its own manifest for review. [Preview identity](../schema-056-beta6/PREVIEW-CONSUMER-IDENTITY.json) [Preview replay](../schema-056-beta6/PREVIEW-REPLAY.json)

## Published beta.6 baseline

NuGet accepted the reviewed beta.6 package. A fresh registry download passed repository-signature verification and matched every reviewed package entry. [Publication receipt](../schema-056-beta6/PUBLICATION.json) [NuGet](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.6) [GitHub prerelease](https://github.com/Fytala-Charles/Bosak.Schema/releases/tag/v0.56.0-beta.6)

## Local beta.7 package readiness - 4 December 2026

The local beta.7 preview advances two conditional type assignment cases from Unsupported to Valid against the signed beta.6 baseline. The readiness dossier records the package identity and compatibility checks. [Local readiness](../schema-056-beta7-readiness/README.md)

## Hosted beta.7 preparation - 5 December 2026

Hosted beta.7 preparation passed 32,375 source tests, 30,010 package-consumer tests, 124 legacy cases per lane, and 23 published-alpha cases per lane. The downloaded package and test catalogs reproduced the sealed manifest. The publish job was skipped. [Hosted preparation receipt](../schema-056-beta7-readiness/HOSTED-PREPARATION.json)

## Published beta.7 package - 5 December 2026

NuGet published the reviewed beta.7 package following successful hosted qualification. The repository-signed registry download matches every reviewed package entry. [Publication receipt](../schema-056-beta7-readiness/PUBLICATION.json) [NuGet](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.7) [GitHub prerelease](https://github.com/Fytala-Charles/Bosak.Schema/releases/tag/v0.56.0-beta.7)
