# Bosak.Schema 0.56.0-beta.8 release notes

Bosak.Schema 0.56.0-beta.8 expands the bounded XSD 1.1 validation profile in three areas.

- Identity constraints support additional root uniqueness, key and reference patterns. The bounded nested reference profile enforces reference scope when an ancestor declares the target key.
- NOTATION restrictions support declared-name enumerations, derived enumerations, lexical patterns and the deprecated length facets within the admitted profiles.
- Product catalogs can validate the bounded repeated choice and the admitted abstract extension chain while retaining inherited declarations and enforcing document-wide ID uniqueness.

The local preview passed 32,760 source tests and 30,392 package-only consumer tests. All 30,010 beta.7 consumer cases are retained. The public API and Core 1.86.0 dependency archives match beta.7. The 806-observation replay gained 11 expected outcomes. In the 598-case datatype cohort, 597 match. The remaining fixture has a positive upstream label and a notation public identifier outside XML’s permitted repertoire. [Qualification](../coverage-driven-400/DATATYPE-PACKAGE-QUALIFICATION.md) [Fixture review](../catalog-dependency-recovery/CURRENT-GAP-REVIEW.md)

This prerelease covers the documented bounded profile. Other XSD 1.1 constructs may return Unsupported.
