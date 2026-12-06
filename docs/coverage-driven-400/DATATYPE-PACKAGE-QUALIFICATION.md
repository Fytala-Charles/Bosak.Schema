# Datatype and product package qualification

A fresh local unsigned `0.56.0-beta.8` archive was built from source commit `1f28f7b1`. The baseline is the official NuGet repository-signed `0.56.0-beta.7` archive, verified against its publication receipt. The candidate retains all 55 exported types, 663 declared public member signatures, and nine previously verified Core 1.86.0 dependency archives. [Package qualification receipt](DATATYPE-PACKAGE-QUALIFICATION.json) [Published beta.7 receipt](../schema-056-beta7-readiness/PUBLICATION.json)

All 30,392 package-only consumer tests passed. The archive retains all 30,010 published beta.7 cases and adds 382. It adds 130 cases over the previous local identity-constraint preview. One historical non-BMP digit display name is compared after surrogate-escape normalization. The consumer restored no project references and the loaded schema assembly matches the package entry.

The exact package assembly reproduces the source results on all 806 frozen observations. Against signed beta.7, 11 observations move from Unsupported to their expected assessment outcome. These are two root uniqueness cases, the nested reference case `idZ008.i`, seven NOTATION cases, and the product ID case. Both facades still match all 13 unchanged fixtures in the separately replayed identity-constraint set.

The pinned datatype cohort matches 597 of 598 expected outcomes. The remaining fixture, `anyURI_a002_1337.v`, still reports Unsupported at the notation public identifier. Its positive catalog label appears to conflict with the XML public identifier grammar cited by XSD 1.1 Structures. Retain the original label and outcome for upstream review. [Catalog review](../catalog-dependency-recovery/CURRENT-GAP-REVIEW.md)

The archive is a local preview. The next step is to review the candidate's release scope and prepare the beta.8 release notes and publication evidence.
