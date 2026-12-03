# Unused location-free imports in closed catalogs

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Section 4.2.6 defines namespace imports and the optional schemaLocation hint. The native catalog accepts a location-free namespace declaration for a single supplied entry document composed only of such imports and bare global element declarations. The namespace string is retained as supplied after whitespace collapse, using the existing native relative namespace lexical check. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

This bounded form has no schema component references to resolve. Imports with locations keep their existing closed-catalog rules. General namespace-based catalog acquisition, location-free references to foreign components and mixed composition remain outside this slice.

## Remaining recovered case

The anyURI_a002 controls retain its original instance and Unicode namespace. Removing only its import exposes the absent include document. After removing the remaining composition directives and notation, the secondary root's literal relative wildcard namespace still refuses during compilation. A scalar-only control validates the original instance through both facades. Qualify literal relative wildcard namespaces separately before reviewing unresolved composition and cross-namespace import policy. [Diagnostic replay](NEXT-CASE-DIAGNOSTIC.json)

## Verification

All 31,983 Release tests passed (2,353 internal and 29,630 public). Four new tests cover both facades, the unchanged instance, equivalent XML export and the wrong-namespace control. The original missing-location case that references a foreign type retains its refusal. Exactly four of 806 observations changed, representing the single schE4 fixture in two catalog modes through both facades. [Replay summary](REPLAY-SUMMARY.json)
