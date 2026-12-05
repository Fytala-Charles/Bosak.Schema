# Schema 0.56.0-beta.7 local readiness

The local preview packages source commit `91940af1` under the candidate version `0.56.0-beta.7`. The comparison baseline is the repository-signed `0.56.0-beta.6` archive whose SHA-256 matches the publication receipt. The preview is unsigned and local. [Published baseline](../schema-056-beta6/PUBLICATION.json)

The frozen package replay makes two admissions in 806 observations. The unchanged upstream `cta0042.v01` and `typeAlternatives_006_2` fixtures now validate through both public facades, with equivalent exported XML. The other 804 observations match the signed baseline. [Frozen replay](SIGNED-BASELINE-REPLAY.json) [Original fixtures through both facades](ORIGINAL-CTA-FACADES.json)

The package reflection comparison preserves all 55 exported types and 663 declared public member rows. The package-only restore loads the preview Schema DLL and the same nine signed Core 1.86.0 payloads recorded for beta.6. [Qualification receipt](QUALIFICATION.json)

All 30,010 package-only consumer tests passed, including 124 additions since beta.6. A separate clean restore ran all 29,886 tests from the beta.6 source-era consumer catalog against the preview. Catalog comparison normalized the two TRX renderings of one unchanged non-BMP digit test name. [Catalog counts and TRX hashes](QUALIFICATION.json)

## Scope for the release controller

Prepare a beta.7 controller change with the accepted source commit, version, measured suite counts and reviewed package identity. The hosted preparation must produce fresh source and package catalogs, rerun the legacy and published-alpha compatibility lanes, and seal the exact preparation artifact before publication is considered.
