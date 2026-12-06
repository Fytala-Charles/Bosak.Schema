# Schema 0.56.0-beta.7 local readiness

The local preview packages source commit `91940af1` under the candidate version `0.56.0-beta.7`. The comparison baseline is the repository-signed `0.56.0-beta.6` archive whose SHA-256 matches the publication receipt. The preview is unsigned and local. [Published baseline](../schema-056-beta6/PUBLICATION.json)

The frozen package replay makes two admissions in 806 observations. The unchanged upstream `cta0042.v01` and `typeAlternatives_006_2` fixtures now validate through both public facades, with equivalent exported XML. The other 804 observations match the signed baseline. [Frozen replay](SIGNED-BASELINE-REPLAY.json) [Original fixtures through both facades](ORIGINAL-CTA-FACADES.json)

The package reflection comparison preserves all 55 exported types and 663 declared public member rows. The package-only restore loads the preview Schema DLL and the same nine signed Core 1.86.0 payloads recorded for beta.6. [Qualification receipt](QUALIFICATION.json)

All 30,010 package-only consumer tests passed, including 124 additions since beta.6. A separate clean restore ran all 29,886 tests from the beta.6 source-era consumer catalog against the preview. Catalog comparison normalized the two TRX renderings of one unchanged non-BMP digit test name. [Catalog counts and TRX hashes](QUALIFICATION.json)

## Scope for the release controller

Prepare a beta.7 controller change with the accepted source commit, version, measured suite counts and reviewed package identity. The hosted preparation must produce fresh source and package catalogs, rerun the legacy and published-alpha compatibility lanes, and seal the exact preparation artifact before publication is considered.

The controller draft pins `91940af1` and expects 2,365 internal and 30,010 consumer cases. The source branch must land on main with the qualified pin in its history, and the reviewed `v0.56.0-beta.7` tag must reference that pin. The controller runs preparation from main with publication disabled. If the source lands through a squash merge, update the source pin and verify the resulting tree before dispatch. [Source PR](https://github.com/Fytala-Charles/Bosak.Schema/pull/172)

Local controller checks passed 33 Python and 22 Node tests. The legacy compatibility lane passed 124 cases in both layouts with only the Schema DLL replaced. The published-alpha lane passed 23 cases on both restores. The upgrade uses the controller's existing isolated change to the expected Core version, and its package and dependency payloads match the beta.7 package-only run. [Local compatibility receipt](CONTROLLER-LOCAL-CHECKS.json)

## Hosted beta.7 preparation - 5 December 2026

Hosted preparation run 47484932981 passed all source, package consumer, legacy, and published-alpha gates. Independent verification reproduced the sealed manifest from the downloaded package and test evidence. The hosted DLL matched the local preview across all 806 frozen observations and four original-fixture facade checks. The workflow skipped publication. [Hosted run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47484932981) [Preparation receipt](HOSTED-PREPARATION.json)

## Published beta.7 package - 5 December 2026

NuGet accepted the sealed beta.7 package in publication run 47487628221. A fresh registry download passed repository-signature verification, and every reviewed package entry matched. [NuGet](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.7) [Publication run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47487628221) [Publication receipt](PUBLICATION.json)
