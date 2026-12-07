# Beta.8 release preparation

The local candidate qualifies source commit `1f28f7b1`. Its complete source and archive identities are recorded in the accompanying evidence. Remote main was at `c94003c7` during review, and the qualified source commit was on `docs/schema-beta7-identity-next`. The remote beta.8 tag was absent and the official NuGet package index did not list beta.8. [Release notes draft](RELEASE-NOTES.md) [Preparation evidence](PREPARATION.json) [Local package qualification](../coverage-driven-400/DATATYPE-PACKAGE-QUALIFICATION.md)

Source PR #175 merged into main at c9c57fc3. The merge retains the exact qualified source commit and changes only qualification documentation relative to that commit. Hosted build, tests, documentation and workload checks passed. The branch includes the beta.7 publication records already proposed in PR #174. [Source PR](https://github.com/Fytala-Charles/Bosak.Schema/pull/175) [Hosted source build](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47639949653)

The existing release controller runs from main and binds the accepted source commit and version in both the workflow and verifier. A scratch copy with the proposed beta.8 pins passed 33 Python and 22 Node controls. The scratch check also updated the fixed source total in the manifest test from 32,375 to 32,760. The beta.8 controller pin changes are prepared locally. The controller on main still targets beta.7.

1. Review and land the qualified source on main. If the merge changes the source commit identity, verify the resulting source tree and use the accepted commit in the controller and source tag.
2. Review the beta.8 changes to the controller’s source and version pins and expected test counts. The preparation run requires the reviewed tag to resolve to the accepted source commit.
3. Dispatch the reviewed controller with publication disabled. Capture the first-attempt hosted run, sealed manifest, prepared archive and test receipts. Rerun the frozen conformance inputs against the exact hosted package and verify public API and dependency identity.
4. Review the hosted run ID and manifest hash before any publication dispatch. After publication, verify the repository signature and archive entries from the registry before recording the GitHub release and package links.

The draft contains local evidence. Hosted preparation and publication receipts are pending.

## Hosted preparation verified

Run 47647990333 completed on its first attempt with publication disabled. Independent verification reproduced the sealed manifest and checked the exact archive against the tagged source and all qualification receipts. The hosted DLL reproduces the local candidate across 806 frozen and 26 focused identity-constraint observations. All 55 exported types, 663 declared public member signatures and nine signed Core dependency archives match beta.7. [Hosted run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47647990333) [Verification receipt](HOSTED-PREPARATION.json)

The reviewed manifest SHA-256 is `2f7f99218f859f1c4d755e5767bc52e4d13c3543eba2847cf75097015f8d32be`. Publication used this run ID and manifest hash.

## Published beta.8 package

NuGet accepted the sealed archive in publication run 47649903920. The public registry archive verifies with the NuGet repository signature and every sealed entry matches byte for byte. The GitHub release is public and marked as a prerelease on the reviewed tag. [NuGet](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.8) [GitHub prerelease](https://github.com/Fytala-Charles/Bosak.Schema/releases/tag/v0.56.0-beta.8) [Publication run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47649903920) [Publication receipt](PUBLICATION.json)

## Published package consumer verification

A clean restore using only NuGet.org downloaded the published repository-signed beta.8 archive. All 30,392 package-only consumer tests passed and the test names match the qualified local catalog. The consumer loaded the reviewed Schema assembly, and all nine Core 1.86.0 dependency archives matched the hosted qualification. [Registry consumer receipt](REGISTRY-CONSUMER.json)
