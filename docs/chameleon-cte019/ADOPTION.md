# Chameleon global attribute references in simple-content derivation

Adopted from the immutable 5 April 2012 XSD 1.1 Structures Recommendation, SHA-256 `5ffb773f81fb81cfc9ac54dfb871c333cefb12fbdffe4caeb28170054b21fc6a`. Sections 4.2.3 and F.1 describe chameleon inclusion. Sections 3.2.2, 3.4.2.2 and 3.4.2.4 describe global attributes and simple-content derivation with explicit and inherited attribute uses. [W3C Recommendation](https://www.w3.org/TR/2012/REC-xmlschema11-1-20120405/)

The native slice projects named global attributes with built-in types and bare local references to them in a named simple-content extension or restriction. References must resolve within the same chameleon document. The compiler retains its bounded text restriction requirements. Foreign libraries, value constraints, mixed child shapes and facet-bearing restrictions remain outside this slice.

## Recovered-catalog status

Nine of the eleven original recovered case IDs now meet their expected outcomes through both facades. The two remaining cases, schE4 and anyURI_a002, stop at the current namespace policy. Their inputs also involve a location-free import or unresolved locations and redefine. Review those contracts separately. The next release checkpoint is integration and package qualification of the chameleon stack.

## Verification

All 31,979 Release tests passed (2,353 internal and 29,626 public). Four new tests cover both facades, the unchanged ctE019 instance, both qualified values, original source coordinates and rejection of an invalid inherited ID. Exactly two of 806 replay observations changed. Both ctE019 observations now validate and preserve equivalent XML. [Replay summary](REPLAY-SUMMARY.json)
