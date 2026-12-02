# Source-local schema default attributes in closed catalogs

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 3.4.2.4 defines default attribute uses from the declaring schema. Sections 3.4.4.2 and 4.2.6 govern complex content validity and cross-namespace references. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This slice admits a default on a catalog entry schema that imports the referenced foreign attribute group directly and has no same-namespace includes. Imported named empty types retain the closed attribute set of their declaring document. Defaults on library documents, same-namespace source composition with defaults, and broader imported complex types remain outside this slice.

The four original catalog observations now match across both native facades. The positive instance exposes the original decimal and date values on the local aType owner and exports equivalent XML. The negative instance supplies the same attributes on the imported bType and returns Invalid. The catalog replay includes 24 diagnostic observations. [Catalog replay](OPEN205-CATALOG-REPLAY.json)

The next step is integration review of the open-content and catalog pull-request stack, then native catalog and package qualification on the merged source before deciding on a new 0.56 prerelease.

## Verification

All 31,949 Release tests passed (2,333 internal and 29,616 public). The unchanged open205 pair reaches Valid and Invalid through both native catalog facades, with original typed data and equivalent XML on the positive path. All 756 single-document and beta-scope replay observations matched the preceding baseline. [Replay summary](REPLAY-SUMMARY.json)
