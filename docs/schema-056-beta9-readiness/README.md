# Beta.9 local candidate qualification

The local Bosak.Schema 0.56.0-beta.9 archive was built from exact source commit e8924938 on docs/schema-beta8-publication, using an explicit MinVer override for qualification. The comparison uses the exact repository-signed beta.8 registry archive. The candidate public surface retains 55 exported types and 663 declared public members with identical signatures. All nine signed Core 1.86.0 dependency archives match beta.8.

| Frozen replay | Published beta.8 | Local beta.9 candidate |
| --- | ---: | ---: |
| Root-only matches | 727 | 737 |
| Matches with retained catalogs | 737 | 747 |
| Unsupported with retained catalogs | 11 | 1 |

The same 748 cases were replayed against each package DLL. The replay used the same 28 two-facade catalog observations per version. There were no mismatches or harness errors. The ten gains cover wild080, four type-only patterned roots, two fixed anyType instances with a named mixed override, two self-selecting identity-constraint cases, and fixed-value application on the empty mixed root. The remaining refusal is anyURI_a002_1337.v under the earlier notation expectation review. [Package conformance comparison](CONFORMANCE.json) [Earlier notation review](../catalog-dependency-recovery/CURRENT-GAP-REVIEW.md)

The next delivery step is to review the candidate source for main and prepare the release controller pins against the accepted source commit. The controller's preparation-only run can then qualify the hosted archive before any publication decision. [Beta.8 delivery record](../schema-056-beta8-readiness/README.md)

A fresh package-only NuGet restore loaded the exact candidate archive and passed all **30,442** consumer tests. Published beta.8 passed 30,392. The TRX comparison found 30,392 shared test names, 50 candidate-only names and 0 beta.8-only names. The candidate is a local unsigned qualification archive. [Qualification receipt](QUALIFICATION.json)

## Hosted preparation verified

Source PR #177 and controller PR #178 merged into main. The reviewed annotated source tag v0.56.0-beta.9 resolves to e8924938, and the controller ran from c13d6ab1. GitHub run 47822269505 completed on its first attempt with publication disabled. The hosted qualification includes 32,818 source tests, 30,442 package-only consumer tests, the 124-case retained binary comparison and the 23-case published-alpha comparison. [Source PR](https://github.com/Fytala-Charles/Bosak.Schema/pull/177) [Controller PR](https://github.com/Fytala-Charles/Bosak.Schema/pull/178) [Hosted run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47822269505)

Independent verification reproduced the sealed manifest from its artifact and receipts. The hosted archive has its own archive and DLL hashes. The exact hosted DLL reproduces all 748 frozen outcomes and 28 retained-catalog observations from the local candidate. Its 55 exported types, 663 declared public members and all nine signed Core dependency archives match the reviewed identities. [Hosted preparation receipt](HOSTED-PREPARATION.json)

The manifest SHA-256 for any separately approved publication is `5b06ca257059d8e3829b6c399d111380e6f1d6c4a8ddc47941b7a5b68f6cec82`, from preparation run 47822269505.

## Published beta.9 package

NuGet accepted the sealed archive in publication run 47826327124, using approved preparation run 47822269505 and its exact manifest digest. The official registry archive verifies with the NuGet repository signature. Every sealed entry matches byte for byte. [NuGet package](https://www.nuget.org/packages/Bosak.Schema/0.56.0-beta.9) [Publication run](https://github.com/Fytala-Charles/Bosak.Schema/actions/runs/47826327124) [GitHub prerelease](https://github.com/Fytala-Charles/Bosak.Schema/releases/tag/v0.56.0-beta.9) [Publication receipt](PUBLICATION.json)

## Published package consumer verification

A fresh NuGet.org-only restore passed all 30,442 package-only consumer tests. The test names match the hosted qualification after normalizing one supplementary Unicode character's display escape. The loaded Schema DLL matches the seal, and all nine signed Core dependency archives match the reviewed identities. [Registry consumer receipt](REGISTRY-CONSUMER.json)
