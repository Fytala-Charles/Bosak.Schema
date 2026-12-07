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
