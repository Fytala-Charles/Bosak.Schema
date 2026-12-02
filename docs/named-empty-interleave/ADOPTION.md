# Implicit lax interleave on a named empty complex type

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 3.4.2 and 3.4.2.3.3 define the omitted interleave mode and its mapping over empty explicit content. Section 3.4.4.3 defines wildcard matching for interleave. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits a named element-only complex type containing only implicit lax open content. The existing bounded wildcard assessment handles matching text-only leaves and preserves named-type identity. Explicit modes on named owners, derived types, nonempty named content and schema-level attribute defaults remain outside this slice.

## Next frozen case

The next unresolved case in the open-content cohort is open205. The recovered dependency closure contains the foreign attribute group and complex type. The earlier catalog diagnostic stopped at the schema-level defaultAttributes attribute. The current catalog replay still reports Unsupported at compilation through both facades, both for the untouched catalog and with only the root default removed. Isolate imported complex-type resolution before implementing foreign default-group application. [Recovery findings](../catalog-dependency-recovery/FINDINGS.md) [Diagnostic replay](NEXT-CASE-DIAGNOSTIC.json)

## Verification

All 31,917 Release tests passed (2,333 internal and 29,584 public). The unchanged s3_4_1v03 case preserves the wildcard child path and XML export through both facades. Both reject a significant-text control. Local and global uses preserve the canonical named owner and original untyped wildcard evidence. Exactly one of 756 frozen and beta-scope replay observations changed. [Replay summary](REPLAY-SUMMARY.json)
