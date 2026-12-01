# Bosak.Schema beta support contract

**Draft for review · 1 December 2026.** Proposed baseline is unpublished development 0.56 at `e024c7441de6510bcc9625746b98559e6f1f6d97` with signed Bosak Core 1.86.0. The target release line is 0.56.0. The package version and prerelease designation remain release decisions. [Baseline qualification](../chameleon-context/LOCAL-QUALIFICATION.json)

| Area | Proposed beta contract |
|---|---|
| Consumer API | Both owned native assessment facades compile, assess, read typed values and export detached XML within their documented capabilities. The public API review covers compatibility with the published decimal beta and the selected Core dependency versions. |
| Datatypes and content | Supported scalar types, facets, finite content models, attributes, and selected identity and wildcard behavior follow the qualified profiles and their limits. The invoice corpus exercises finite decimal sequences and a structural assertion. |
| Assertions and type selection | The beta includes the qualified native assertion fragments. General XPath assertions and the separate local type-alternatives experiment remain outside this release scope. |
| Resolution | Use the documented closed catalog and qualified include/import profiles. Bounded chameleon scalar restrictions and version filtering are included. Unsupported composition remains an explicit outcome. |
| Outcomes and limits | Valid assessments expose owned results. Invalid input fails an admitted rule. Unsupported reports an input or configuration outside the supported profile. Capacity, cancellation and ownership follow the integration contract. General XSD 1.1 conformance and full PSVI and C45 acceptance remain separate milestones. |

[Coverage and exclusions](../SPECIFICATION_COVERAGE.md) · [Consumer integration](../INTEGRATION.md) · [Published beta contract](../BETA1_RELEASE.md)

## Initial consumer corpus

| Input | Both catalog facades on the exact candidate |
|---|---|
| Original invoice schema and XML | Valid, with equivalent exported XML |
| Invoice with one amount | Schema compiles and the instance is Invalid under its count assertion |
| Original SKU schema with a representative item | Unsupported at compile time |
| Original orders schema with a representative order | Unsupported at compile time |

Invoice is the supported workflow. SKU and orders serve as boundary probes using public authored fixtures. Their refusal is recorded and would become a release blocker if a selected consumer workflow requires native support for them. The request embeds the original schema text from the checked-in [invoice](../suffix-instance-type-refusal/invoice/invoice.xsd), [SKU](../../tests/TestData/Schemas/sku.xsd), and [orders](../../tests/TestData/Schemas/orders.xsd) fixtures. The original [invoice XML](../suffix-instance-type-refusal/invoice/invoice.xml) is preserved. The negative invoice, SKU item and order instance are authored controls. [Replay request](REQUEST.json) · [Eight facade outcomes](RESULTS.json)

The replay checked the package, Schema DLL and resolved signed Core DLL hashes against the 0.56 qualification record. It supplements the recorded invoice typed reads, cancellation, capacity recovery and lifetime checks. A representative consumer-owned corpus and acceptance of the measured compatibility change are still required before freezing the scope. [Published beta compatibility review](COMPATIBILITY.md)

## Release gate

Approve the scope, merge the reviewed baseline, and pin the release candidate and dependencies. Rerun the full source and exact-package suites, frozen upstream samples, both invoice facades and the selected consumer workflow. Record supported and unsupported inputs and explain any verdict change. Review the prepared artifact and hash before publication, then verify registry installation and the smoke workflow using the signed package. [Publication precedent](../BETA1_RELEASE.md)

[0.56.0 qualification and release gates](RELEASE-056.md)
