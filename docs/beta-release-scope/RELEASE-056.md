# Bosak.Schema 0.56.0 qualification and release gates

The target release line is **0.56.0**. The qualification input is the existing unpublished package `Bosak.Schema.0.56.0-alpha.0.114.nupkg`, built from the reviewed bounded chameleon candidate with signed Core 1.86.0. The final package version and prerelease designation are release decisions. [Package identity and original qualification](../chameleon-context/LOCAL-QUALIFICATION.json)

## Scope and compatibility

The proposed release carries the bounded native profile on [PR #128](https://github.com/Fytala-Charles/Bosak.Schema/pull/128). Its hosted checks passed on head `16dfa52b99137fbbc912adff9e4651303f79dcac`. That head adds only scope and corpus documentation to the qualified implementation at `e024c7441de6510bcc9625746b98559e6f1f6d97`. [Hosted check](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/46609124350)

- The published beta API inventory has zero removed reflected public types or member signatures. The retained invoice caller found one observed behavioral change. A namespaced decimal schema that previously returned Unsupported now compiles, and its original unqualified invoice assesses Invalid. [Compatibility review](COMPATIBILITY.md)
- The public invoice passed through both exact-package facades, with exact decimal values, equivalent output, capacity and cancellation recovery, and detached values surviving disposal. SKU and orders remain recorded Unsupported boundary probes. [Starter corpus](README.md)
- Fresh frozen replays reproduced prior records byte for byte. The pilot has 21 matches. The structural sample has 75 matches and 54 Unsupported. The datatype sample has 584 matches and 14 Unsupported. These are selected upstream samples. [Scope and samples](../SPECIFICATION_COVERAGE.md)

The fresh Release source suite passed **31,537** tests. The exact-package suite passed **29,299** overlapping public-consumer tests. The 54 release controls and six workload integrity controls passed. [Fresh qualification receipt](RELEASE-056-QUALIFICATION.json)

A fresh consumer restored the qualified package and nine signed Core dependencies from an isolated offline feed with an empty package cache. The build had zero warnings. Both invoice facades passed again with verified binary hashes. A separate retained-caller smoke test qualified the invoice root while keeping its children unqualified. The revised invoice assessed Valid and preserved exact decimal values 10 and 5. This rehearses installation of the qualified baseline. The final versioned release package still needs its own hosted preparation and registry verification. [Clean restore receipt](CLEAN-RESTORE.json)

## Decisions before release

1. Confirm whether the public invoice is sufficient as the consumer release gate or supply a consumer-owned corpus. A new corpus needs exact schema and instance inputs, expected outcomes and permission to use them in the qualification evidence.
2. Review and accept the observed namespace behavior. Review and merge the bounded candidate through PR #128.
3. Decide the prerelease designation from the agreed consumer and compatibility results. Pin the merged source, approved package version, dependencies and release controller. The existing controller is pinned to the historical `0.5.0-beta.1` package version.
4. Prepare the versioned artifact and run the exact-package gate against it. Review the artifact hash before publication, then verify registry installation and the smoke workflow. [Publication precedent](../BETA1_RELEASE.md)
